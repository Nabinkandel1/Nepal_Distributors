using System;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using Marketplace.Models;

namespace Marketplace.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly IDbConnection _db;
        public UserRepository(IDbConnection db) => _db = db;

        private static bool IsSqlite(IDbConnection db) => db.GetType().FullName?.Contains("Sqlite") == true;

        public async Task<MarketplaceUser?> GetByEmailAsync(string email)
        {
            var sql = IsSqlite(_db) ? @"SELECT id AS Id,
    company_id AS CompanyId,
    email AS Email,
    password_hash AS PasswordHash,
    full_name AS FullName,
    phone AS Phone,
    role AS Role,
    status AS Status,
    credits AS Credits,
    tier AS Tier,
    google_id AS GoogleId,
    facebook_id AS FacebookId,
    created_at AS CreatedAt,
    updated_at AS UpdatedAt,
    last_login_at AS LastLoginAt
FROM users WHERE LOWER(email) = LOWER(@Email) LIMIT 1;" : @"SELECT TOP (1)
    id AS Id,
    company_id AS CompanyId,
    email AS Email,
    password_hash AS PasswordHash,
    full_name AS FullName,
    phone AS Phone,
    role AS Role,
    status AS Status,
    credits AS Credits,
    tier AS Tier,
    google_id AS GoogleId,
    facebook_id AS FacebookId,
    created_at AS CreatedAt,
    updated_at AS UpdatedAt,
    last_login_at AS LastLoginAt
FROM dbo.users WHERE LOWER(email) = LOWER(@Email);";
            return await _db.QueryFirstOrDefaultAsync<MarketplaceUser>(sql, new { Email = email });
        }

        public async Task<MarketplaceUser?> GetByGoogleIdAsync(string googleId)
        {
            if (string.IsNullOrEmpty(googleId)) return null;

            var sql = IsSqlite(_db) ? @"SELECT id AS Id,
    company_id AS CompanyId,
    email AS Email,
    password_hash AS PasswordHash,
    full_name AS FullName,
    phone AS Phone,
    role AS Role,
    status AS Status,
    credits AS Credits,
    tier AS Tier,
    google_id AS GoogleId,
    facebook_id AS FacebookId,
    created_at AS CreatedAt,
    updated_at AS UpdatedAt,
    last_login_at AS LastLoginAt
FROM users WHERE google_id = @GoogleId LIMIT 1;" : @"SELECT TOP (1)
    id AS Id,
    company_id AS CompanyId,
    email AS Email,
    password_hash AS PasswordHash,
    full_name AS FullName,
    phone AS Phone,
    role AS Role,
    status AS Status,
    credits AS Credits,
    tier AS Tier,
    google_id AS GoogleId,
    facebook_id AS FacebookId,
    created_at AS CreatedAt,
    updated_at AS UpdatedAt,
    last_login_at AS LastLoginAt
FROM dbo.users WHERE google_id = @GoogleId;";
            return await _db.QueryFirstOrDefaultAsync<MarketplaceUser>(sql, new { GoogleId = googleId });
        }

        public async Task<MarketplaceUser?> GetByFacebookIdAsync(string facebookId)
        {
            if (string.IsNullOrEmpty(facebookId)) return null;

            var sql = IsSqlite(_db) ? @"SELECT id AS Id,
    company_id AS CompanyId,
    email AS Email,
    password_hash AS PasswordHash,
    full_name AS FullName,
    phone AS Phone,
    role AS Role,
    status AS Status,
    credits AS Credits,
    tier AS Tier,
    google_id AS GoogleId,
    facebook_id AS FacebookId,
    created_at AS CreatedAt,
    updated_at AS UpdatedAt,
    last_login_at AS LastLoginAt
FROM users WHERE facebook_id = @FacebookId LIMIT 1;" : @"SELECT TOP (1)
    id AS Id,
    company_id AS CompanyId,
    email AS Email,
    password_hash AS PasswordHash,
    full_name AS FullName,
    phone AS Phone,
    role AS Role,
    status AS Status,
    credits AS Credits,
    tier AS Tier,
    google_id AS GoogleId,
    facebook_id AS FacebookId,
    created_at AS CreatedAt,
    updated_at AS UpdatedAt,
    last_login_at AS LastLoginAt
FROM dbo.users WHERE facebook_id = @FacebookId;";
            return await _db.QueryFirstOrDefaultAsync<MarketplaceUser>(sql, new { FacebookId = facebookId });
        }

        public async Task<long> CreateAsync(MarketplaceUser user, IDbTransaction? transaction = null)
        {
            try
            {
                if (IsSqlite(_db))
                {
                    const string sql = @"
INSERT INTO users (company_id, email, password_hash, full_name, phone, role, status, credits, tier, google_id, facebook_id, created_at, updated_at)
VALUES (@CompanyId, @Email, @PasswordHash, @FullName, @Phone, @Role, @Status, @Credits, @Tier, @GoogleId, @FacebookId, strftime('%Y-%m-%dT%H:%M:%fZ', 'now'), strftime('%Y-%m-%dT%H:%M:%fZ', 'now'));
SELECT last_insert_rowid();";

                    return await _db.QuerySingleAsync<long>(sql, new
                    {
                        user.CompanyId,
                        user.Email,
                        user.PasswordHash,
                        user.FullName,
                        user.Phone,
                        user.Role,
                        user.Status,
                        user.Credits,
                        user.Tier,
                        user.GoogleId,
                        user.FacebookId
                    }, transaction: transaction);
                }

                const string sqlServer = @"
INSERT INTO dbo.users (company_id, email, password_hash, full_name, phone, role, status, credits, tier, google_id, facebook_id, created_at, updated_at)
OUTPUT INSERTED.id
VALUES (@CompanyId, @Email, @PasswordHash, @FullName, @Phone, @Role, @Status, @Credits, @Tier, @GoogleId, @FacebookId, SYSUTCDATETIME(), SYSUTCDATETIME());";

                return await _db.QuerySingleAsync<long>(sqlServer, new
                {
                    user.CompanyId,
                    user.Email,
                    user.PasswordHash,
                    user.FullName,
                    user.Phone,
                    user.Role,
                    user.Status,
                    user.Credits,
                    user.Tier,
                    user.GoogleId,
                    user.FacebookId
                }, transaction: transaction);
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public async Task UpdateLastLoginAsync(long id, DateTimeOffset lastLoginAt)
        {
            var sql = IsSqlite(_db) ? "UPDATE users SET last_login_at = @LastLoginAt, updated_at = strftime('%Y-%m-%dT%H:%M:%fZ', 'now') WHERE id = @Id" : "UPDATE dbo.users SET last_login_at = @LastLoginAt, updated_at = SYSUTCDATETIME() WHERE id = @Id";
            await _db.ExecuteAsync(sql, new { Id = id, LastLoginAt = lastLoginAt });
        }

        public async Task UpdatePasswordHashAsync(long id, string passwordHash)
        {
            var sql = IsSqlite(_db) ? "UPDATE users SET password_hash = @PasswordHash, updated_at = strftime('%Y-%m-%dT%H:%M:%fZ', 'now') WHERE id = @Id" : "UPDATE dbo.users SET password_hash = @PasswordHash, updated_at = SYSUTCDATETIME() WHERE id = @Id";
            await _db.ExecuteAsync(sql, new { Id = id, PasswordHash = passwordHash });
        }

        public async Task LinkGoogleIdAsync(long id, string googleId)
        {
            var sql = IsSqlite(_db) ? "UPDATE users SET google_id = @GoogleId, updated_at = strftime('%Y-%m-%dT%H:%M:%fZ', 'now') WHERE id = @Id" : "UPDATE dbo.users SET google_id = @GoogleId, updated_at = SYSUTCDATETIME() WHERE id = @Id";
            await _db.ExecuteAsync(sql, new { Id = id, GoogleId = googleId });
        }

        public async Task LinkFacebookIdAsync(long id, string facebookId)
        {
            var sql = IsSqlite(_db) ? "UPDATE users SET facebook_id = @FacebookId, updated_at = strftime('%Y-%m-%dT%H:%M:%fZ', 'now') WHERE id = @Id" : "UPDATE dbo.users SET facebook_id = @FacebookId, updated_at = SYSUTCDATETIME() WHERE id = @Id";
            await _db.ExecuteAsync(sql, new { Id = id, FacebookId = facebookId });
        }
    }
}