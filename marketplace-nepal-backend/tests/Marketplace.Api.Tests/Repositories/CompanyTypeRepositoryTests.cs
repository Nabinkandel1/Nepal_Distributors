using System.Linq;
using Marketpalce.Repository.Repositories.StaticValueReop;
using Microsoft.Data.Sqlite;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Repositories
{
    public class CompanyTypeRepositoryTests
    {
        private SqliteConnection _connection = null!;

        [SetUp]
        public void Setup()
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            using var command = _connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE static_value_cataglog (
                    Catalog_id INTEGER PRIMARY KEY,
                    Catalog_Name TEXT,
                    Catalog_Type TEXT,
                    Catalog_Description TEXT
                );

                CREATE TABLE static_value (
                    static_id INTEGER PRIMARY KEY,
                    Catalog_id INTEGER,
                    static_value TEXT,
                    static_data TEXT,
                    display_order INTEGER
                );

                INSERT INTO static_value_cataglog (Catalog_id, Catalog_Name, Catalog_Type, Catalog_Description)
                VALUES
                    (1, 'CompanyType', 'Type', 'Company types'),
                    (2, 'OtherCatalog', 'Type', 'Ignored catalog');

                INSERT INTO static_value (static_id, Catalog_id, static_value, static_data, display_order)
                VALUES
                    (1, 1, 'Startup', 'Early stage', 2),
                    (2, 1, 'Enterprise', 'Large business', 1),
                    (3, 1, 'Corporate', 'Very large', 3),
                    (4, 2, 'Ignored', 'Should not appear', 0);
            ";

            command.ExecuteNonQuery();
        }

        [TearDown]
        public void TearDown()
        {
            _connection.Dispose();
        }

        [Test]
        public async Task GetCompanyTypesAsync_ReturnsOnlyCompanyTypeCatalogItems_OrderedByDisplayOrder()
        {
            var repository = new CompanyTypeRepository(_connection);

            var result = await repository.GetCompanyTypesAsync();

            Assert.That(result, Has.Count.EqualTo(3));
            Assert.That(result.Select(x => x.StaticValueKey), Is.EqualTo(new[] { "Enterprise", "Startup", "Corporate" }));
            Assert.That(result.All(x => x.StaticData != null), Is.True);
        }

        [Test]
        public async Task GetCompanyTypesAsync_ReturnsEmptyList_WhenCatalogDoesNotExist()
        {
            using var connection = new SqliteConnection("Data Source=:memory:");
            connection.Open();

            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
                    CREATE TABLE static_value_cataglog (
                        Catalog_id INTEGER PRIMARY KEY,
                        Catalog_Name TEXT,
                        Catalog_Type TEXT,
                        Catalog_Description TEXT
                    );

                    CREATE TABLE static_value (
                        static_id INTEGER PRIMARY KEY,
                        Catalog_id INTEGER,
                        static_value TEXT,
                        static_data TEXT,
                        display_order INTEGER
                    );
                ";
                command.ExecuteNonQuery();
            }

            var repository = new CompanyTypeRepository(connection);
            var result = await repository.GetCompanyTypesAsync();

            Assert.That(result, Is.Empty);
        }
    }
}
