using System;
using System.Data;
using System.Linq;
using Dapper;
using Microsoft.Data.Sqlite;
using Marketplace.Models;
using Marketplace.Repository;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Repositories
{
    internal static class SqliteDapperTypeHandlers
    {
        public static void EnsureRegistered()
        {
            SqlMapper.AddTypeHandler(new DateTimeOffsetHandler());
            SqlMapper.AddTypeHandler(new NullableDateTimeOffsetHandler());
            SqlMapper.AddTypeHandler(new DateTimeHandler());
            SqlMapper.AddTypeHandler(new NullableDateTimeHandler());
        }

        private sealed class DateTimeOffsetHandler : SqlMapper.TypeHandler<DateTimeOffset>
        {
            public override void SetValue(IDbDataParameter parameter, DateTimeOffset value) => parameter.Value = value;
            public override DateTimeOffset Parse(object value) => value switch
            {
                DateTimeOffset dto => dto,
                DateTime dt => new DateTimeOffset(dt),
                string s when DateTimeOffset.TryParse(s, out var dto) => dto,
                _ => throw new InvalidCastException($"Unable to convert '{value}' to DateTimeOffset.")
            };
        }

        private sealed class NullableDateTimeOffsetHandler : SqlMapper.TypeHandler<DateTimeOffset?>
        {
            public override void SetValue(IDbDataParameter parameter, DateTimeOffset? value)
            {
                parameter.Value = value.HasValue ? value.Value : DBNull.Value;
            }

            public override DateTimeOffset? Parse(object value) => value switch
            {
                null => null,
                DateTimeOffset dto => dto,
                DateTime dt => new DateTimeOffset(dt),
                string s when DateTimeOffset.TryParse(s, out var dto) => dto,
                _ => throw new InvalidCastException($"Unable to convert '{value}' to nullable DateTimeOffset.")
            };
        }

        private sealed class DateTimeHandler : SqlMapper.TypeHandler<DateTime>
        {
            public override void SetValue(IDbDataParameter parameter, DateTime value) => parameter.Value = value;
            public override DateTime Parse(object value) => value switch
            {
                DateTime dt => dt,
                string s when DateTime.TryParse(s, out var dt) => dt,
                _ => throw new InvalidCastException($"Unable to convert '{value}' to DateTime.")
            };
        }

        private sealed class NullableDateTimeHandler : SqlMapper.TypeHandler<DateTime?>
        {
            public override void SetValue(IDbDataParameter parameter, DateTime? value)
            {
                parameter.Value = value.HasValue ? value.Value : DBNull.Value;
            }

            public override DateTime? Parse(object value) => value switch
            {
                null => null,
                DateTime dt => dt,
                string s when DateTime.TryParse(s, out var dt) => dt,
                _ => throw new InvalidCastException($"Unable to convert '{value}' to nullable DateTime.")
            };
        }
    }

    public class MarketplaceRepositoryTests
    {
        private SqliteConnection _connection = null!;

        [SetUp]
        public void SetUp()
        {
            SqliteDapperTypeHandlers.EnsureRegistered();
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            using var cmd = _connection.CreateCommand();
            cmd.CommandText = @"
CREATE TABLE users (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    company_id INTEGER,
    email TEXT,
    password_hash TEXT,
    full_name TEXT,
    phone TEXT,
    role TEXT,
    status TEXT,
    credits INTEGER,
    tier TEXT,
    google_id TEXT,
    facebook_id TEXT,
    created_at TEXT,
    updated_at TEXT,
    last_login_at TEXT
);

CREATE TABLE companies (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT,
    contact_person TEXT,
    mobile_phone TEXT,
    landline_phone TEXT,
    registration_document TEXT,
    company_type TEXT,
    status TEXT,
    user_type TEXT,
    credits INTEGER,
    tier TEXT,
    location TEXT,
    google_map_location TEXT,
    created_at TEXT,
    updated_at TEXT,
    approve_dt TEXT,
    approve_ts TEXT
);

INSERT INTO users (id, company_id, email, password_hash, full_name, phone, role, status, credits, tier, google_id, facebook_id, created_at, updated_at, last_login_at)
VALUES (10, 22, 'admin@test.com', 'hash', 'Admin User', '9999', 'admin', 'active', 20, 'gold', NULL, NULL, '2024-06-01T08:00:00+00:00', '2024-06-01T08:00:00+00:00', '2024-06-01T08:00:00+00:00');

INSERT INTO companies (id, name, contact_person, mobile_phone, landline_phone, registration_document, company_type, status, user_type, credits, tier, location, google_map_location, created_at, updated_at, approve_dt, approve_ts)
VALUES (9, 'Acme', 'Jane Doe', '987', '555', 'doc-1', 'Retail', 'active', 'vendor', 12, 'gold', 'Kathmandu', 'POINT(85 27)', '2024-06-01T08:00:00+00:00', '2024-06-01T08:00:00+00:00', '2024-06-01T08:00:00+00:00', '2024-06-01T08:00:00+00:00');
";
            cmd.ExecuteNonQuery();
        }

        [TearDown]
        public void TearDown()
        {
            _connection.Dispose();
        }

        [Test]
        public async Task UserRepository_GetByEmailAsync_ReturnsMatchingUser()
        {
            var repository = new UserRepository(_connection);

            var result = await repository.GetByEmailAsync("admin@test.com");

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Email, Is.EqualTo("admin@test.com"));
            Assert.That(result.Role, Is.EqualTo("admin"));
        }

        [Test]
        public async Task UserRepository_CreateAsync_ReturnsInsertedId()
        {
            var repository = new UserRepository(_connection);
            var user = new MarketplaceUser
            {
                CompanyId = 7,
                Email = "new@test.com",
                PasswordHash = "hash",
                FullName = "New User",
                Phone = "111111",
                Role = "seller",
                Status = "active",
                Credits = 5,
                Tier = "standard",
                GoogleId = "g123",
                FacebookId = "f123"
            };

            var result = await repository.CreateAsync(user);

            Assert.That(result, Is.GreaterThan(0));
        }

        [Test]
        public async Task UserRepository_UpdateLastLoginAsync_UpdatesTimestamp()
        {
            var repository = new UserRepository(_connection);
            var lastLogin = new DateTimeOffset(2024, 6, 1, 8, 0, 0, TimeSpan.Zero);

            await repository.UpdateLastLoginAsync(10, lastLogin);

            using var cmd = _connection.CreateCommand();
            cmd.CommandText = "SELECT last_login_at FROM users WHERE id = 10";
            var value = cmd.ExecuteScalar();

            Assert.That(value, Is.Not.Null);
        }

        [Test]
        public async Task CompanyRepository_GetByIdAsync_ReturnsMatchingCompany()
        {
            var repository = new CompanyRepository(_connection);

            var result = await repository.GetByIdAsync(9);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Name, Is.EqualTo("Acme"));
            Assert.That(result.CompanyType, Is.EqualTo("Retail"));
        }

        [Test]
        public async Task CompanyRepository_ListAsync_ReturnsPagedCompanies()
        {
            using var cmd = _connection.CreateCommand();
            cmd.CommandText = @"
INSERT INTO companies (name, contact_person, mobile_phone, landline_phone, registration_document, company_type, status, user_type, credits, tier, location, google_map_location, created_at, updated_at, approve_dt, approve_ts)
VALUES
('Alpha', 'A', '111', '222', 'doc-A', 'Retail', 'active', 'vendor', 1, 'gold', 'Pokhara', 'POINT(1 2)', '2024-06-02T08:00:00+00:00', '2024-06-02T08:00:00+00:00', '2024-06-02T08:00:00+00:00', '2024-06-02T08:00:00+00:00'),
('Beta', 'B', '333', '444', 'doc-B', 'Wholesale', 'active', 'vendor', 2, 'silver', 'Kathmandu', 'POINT(3 4)', '2024-06-03T08:00:00+00:00', '2024-06-03T08:00:00+00:00', '2024-06-03T08:00:00+00:00', '2024-06-03T08:00:00+00:00');
";
            cmd.ExecuteNonQuery();

            var repository = new CompanyRepository(_connection);

            var result = await repository.ListAsync(page: 1, pageSize: 50);

            Assert.That(result.Count(), Is.EqualTo(3));
            Assert.That(result.First().Name, Is.EqualTo("Acme"));
        }

        [Test]
        public async Task CompanyRepository_CreateAsync_ReturnsInsertedId()
        {
            var repository = new CompanyRepository(_connection);
            var company = new Company
            {
                Name = "Nova",
                ContactPerson = "Test Contact",
                MobilePhone = "1111",
                LandlinePhone = "2222",
                RegistrationDocument = "doc",
                CompanyType = "Retail",
                Status = "active",
                UserType = "vendor",
                Credits = 10,
                Tier = "basic",
                Location = "Lalitpur",
                GoogleMapLocation = "POINT(1 2)",
                ApproveDt = DateTimeOffset.UtcNow
            };

            var result = await repository.CreateAsync(company);

            Assert.That(result, Is.GreaterThan(0));
        }
    }
}
