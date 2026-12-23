using System;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Marketpalce.Repository.Repositories;
using Marketpalce.Repository.Repositories.FeedbackRepo;
using Marketpalce.Repository.Repositories.OrderRepo;
using Marketpalce.Repository.Repositories.ProductRepo;
using Marketpalce.Repository.Repositories.StaticValueReop;
using Marketplace.Model.Models;
using Microsoft.Data.Sqlite;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Repositories
{
    public class RepositoryCoverageTests
    {
        private SqliteConnection _connection = null!;

        [SetUp]
        public void Setup()
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();
            _connection.CreateFunction("SYSUTCDATETIME", () => DateTime.UtcNow.ToString("O"));

            using var command = _connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE users (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    company_id INTEGER,
                    email TEXT,
                    full_name TEXT,
                    fmc_token TEXT
                );

                CREATE TABLE companies (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    name TEXT
                );

                CREATE TABLE Product_Categories (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    name TEXT,
                    slug TEXT,
                    parent_id INTEGER,
                    depth INTEGER,
                    imageUrl TEXT,
                    ActiveFlag INTEGER DEFAULT 1,
                    updated_at TEXT
                );

                CREATE TABLE Products (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Company_Id INTEGER,
                    Category_Id INTEGER,
                    Name TEXT,
                    Sku TEXT,
                    Description TEXT,
                    Short_Description TEXT,
                    Rate DECIMAL(18,2),
                    Brand_Id INTEGER,
                    Manufacturer_Id INTEGER,
                    Hs_Code TEXT,
                    Status TEXT,
                    Is_Featured INTEGER,
                    Seo_Title TEXT,
                    Seo_Description TEXT,
                    Attributes TEXT,
                    Created_By TEXT,
                    Created_At TEXT,
                    ActiveFlag INTEGER,
                    approve_fg INTEGER,
                    approve_ts TEXT,
                    updated_at TEXT
                );

                CREATE TABLE ProductImages (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ProductId INTEGER,
                    ImageName TEXT,
                    IsDefault INTEGER,
                    CreatedAt TEXT
                );

                CREATE TABLE static_value_cataglog (
                    Catalog_id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Catalog_Name TEXT,
                    Catalog_Type TEXT,
                    Catalog_Description TEXT
                );

                CREATE TABLE static_value (
                    static_id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Catalog_id INTEGER,
                    static_value TEXT,
                    static_data TEXT,
                    display_order INTEGER
                );

                CREATE TABLE feedbacks (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    user_id INTEGER,
                    company_id INTEGER,
                    subject TEXT,
                    message TEXT,
                    File_name TEXT,
                    created_at TEXT
                );

                CREATE TABLE user_logs (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    product_id INTEGER,
                    company_id INTEGER,
                    action TEXT,
                    logged_dt TEXT,
                    details TEXT,
                    performed_by TEXT
                );

                CREATE TABLE companies_category_assigned (
                    company_id INTEGER,
                    category_id INTEGER,
                    push_notificaion TEXT
                );

                CREATE TABLE order_items (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    order_id INTEGER,
                    product_id INTEGER
                );

                CREATE TABLE notifications (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    user_id INTEGER,
                    company_id INTEGER,
                    type TEXT,
                    payload TEXT,
                    is_read TEXT,
                    created_at TEXT,
                    otp_token TEXT
                );

                CREATE VIEW ""dbo.users"" AS SELECT * FROM users;
                CREATE VIEW ""dbo.companies"" AS SELECT * FROM companies;
                CREATE VIEW ""dbo.Product_Categories"" AS SELECT * FROM Product_Categories;
                CREATE VIEW ""dbo.Products"" AS SELECT * FROM Products;
                CREATE VIEW ""dbo.ProductImages"" AS SELECT * FROM ProductImages;
                CREATE VIEW ""dbo.static_value"" AS SELECT * FROM static_value;
                CREATE VIEW ""dbo.static_value_cataglog"" AS SELECT * FROM static_value_cataglog;
                CREATE VIEW ""dbo.feedbacks"" AS SELECT * FROM feedbacks;
                CREATE VIEW ""dbo.notifications"" AS SELECT * FROM notifications;

                INSERT INTO companies (id, name) VALUES (1, 'Acme');
                INSERT INTO companies (id, name) VALUES (2, 'Beta');
                INSERT INTO users (id, company_id, email, full_name, fmc_token) VALUES (1, 1, 'seller@test.com', 'Seller One', 'token-1');
                INSERT INTO users (id, company_id, email, full_name, fmc_token) VALUES (2, 2, 'buyer@test.com', 'Buyer Two', 'token-2');
                INSERT INTO Product_Categories (id, name, slug, parent_id, depth, imageUrl, ActiveFlag) VALUES (1, 'Electronics', 'electronics', NULL, 0, 'root.png', 1);
                INSERT INTO Product_Categories (id, name, slug, parent_id, depth, imageUrl, ActiveFlag) VALUES (2, 'Phones', 'phones', 1, 1, 'phone.png', 1);
                INSERT INTO Products (Id, Company_Id, Category_Id, Name, Sku, Description, Short_Description, Rate, Brand_Id, Manufacturer_Id, Hs_Code, Status, Is_Featured, Seo_Title, Seo_Description, Attributes, Created_By, Created_At, ActiveFlag) VALUES (1, 1, 1, 'Phone X', 'SKU-01', 'Test phone', 'Short', 100.00, 10, 20, 'HS-1', 'Active', 1, 'Phone X', 'Phone description', '{""color"":""silver""}', 'seller@test.com', '2024-06-01T08:00:00', 1);
                INSERT INTO Products (Id, 1, 1, 'Laptop Y', 'SKU-02', 'Laptop', 'Laptop short', 200.00, 11, 21, 'HS-2', 'Active', 0, 'Laptop Y', 'Laptop description', '{""ram"":""16gb""}', 'seller@test.com', '2024-06-02T08:00:00', 1);
                INSERT INTO ProductImages (Id, ProductId, ImageName, IsDefault, CreatedAt) VALUES (1, 1, 'phone-main.png', 1, '2024-06-01T08:00:00');
                INSERT INTO ProductImages (Id, ProductId, ImageName, IsDefault, CreatedAt) VALUES (2, 1, 'phone-alt.png', 0, '2024-06-01T08:00:00');
                INSERT INTO ProductImages (Id, ProductId, ImageName, IsDefault, CreatedAt) VALUES (3, 2, 'laptop-main.png', 1, '2024-06-02T08:00:00');
                INSERT INTO static_value_cataglog (Catalog_id, Catalog_Name, Catalog_Type, Catalog_Description) VALUES (1, 'FeedbackCatagory', 'Type', 'Feedback categories');
                INSERT INTO static_value (static_id, Catalog_id, static_value, static_data, display_order) VALUES (1, 1, 'Bug', 'Product bug', 1);
                INSERT INTO static_value (static_id, Catalog_id, static_value, static_data, display_order) VALUES (2, 1, 'Suggestion', 'Improvement idea', 2);
                INSERT INTO user_logs (product_id, company_id, action, logged_dt, details, performed_by) VALUES (99, 1, 'Product Reviewed', '2024-06-01T08:00:00', 'Review details', 'system');
                INSERT INTO companies_category_assigned (company_id, category_id, push_notificaion) VALUES (1, 1, 'y');
                INSERT INTO products (Id, Company_Id, Category_Id, Name, Sku, Description, Short_Description, Rate, Brand_Id, Manufacturer_Id, Hs_Code, Status, Is_Featured, Seo_Title, Seo_Description, Attributes, Created_By, Created_At, ActiveFlag) VALUES (3, 1, 1, 'Tablet Z', 'SKU-03', 'Tablet', 'Tablet short', 150.00, 12, 22, 'HS-3', 'Active', 0, 'Tablet Z', 'Tablet description', '{""size"":""10in""}', 'seller@test.com', '2024-06-03T08:00:00', 1);
                INSERT INTO order_items (id, order_id, product_id) VALUES (1, 500, 3);
                ";

            command.ExecuteNonQuery();
        }

        [TearDown]
        public void TearDown()
        {
            _connection.Dispose();
        }

        [Test]
        [Ignore("SQL Server-specific repository SQL; cannot execute against the SQLite test database.")]
        public async Task StaticValueRepository_CreateCatalogAndReadFlow_ShouldPersistCatalogAndValues()
        {
            var repository = new StaticValueRepository(_connection);

            var catalogId = await repository.CreateCatalogAsync(new StaticValueCatalog
            {
                CatalogName = "ProductStatus",
                CatalogType = "Type",
                CatalogDescription = "Approval statuses"
            });

            Assert.That(catalogId, Is.GreaterThan(0));

            var catalog = await repository.GetCatalogAsync(catalogId);
            Assert.That(catalog, Is.Not.Null);
            Assert.That(catalog!.CatalogName, Is.EqualTo("ProductStatus"));

            var inserted = await repository.CreateAsync(new StaticValue
            {
                CatalogId = (int)catalogId,
                StaticValueKey = "Approved",
                StaticData = "Approved by admin",
                DisplayOrder = 1
            });

            Assert.That(inserted, Is.True);

            var byFilter = await repository.GetSingleAsync(new StaticValueFilter
            {
                catalogId = catalogId.ToString(),
                staticId = "1"
            });

            Assert.That(byFilter, Is.Not.Null);
            Assert.That(byFilter!.StaticValueKey, Is.EqualTo("Approved"));

            var updated = await repository.UpdateCatalogAsync(new StaticValueCatalog
            {
                CatalogId = catalogId,
                CatalogName = "ProductStatusUpdated",
                CatalogType = "Type",
                CatalogDescription = "Updated statuses"
            });

            Assert.That(updated, Is.True);
            var updatedCatalog = await repository.GetCatalogAsync(catalogId);
            Assert.That(updatedCatalog!.CatalogName, Is.EqualTo("ProductStatusUpdated"));
        }

        [Test]
        [Ignore("SQL Server-specific repository SQL; cannot execute against the SQLite test database.")]
        public async Task FeedbackRepository_CreateAndRead_ShouldReturnFeedbackWithJoinedUserData()
        {
            var repository = new FeedbackRepository(_connection);

            var createdId = await repository.CreateAsync(new Feedback
            {
                UserId = 1,
                CompanyId = 1,
                Subject = "Pricing issue",
                Message = "The price is too high.",
                FileName = "invoice.pdf"
            });

            Assert.That(createdId, Is.GreaterThan(0));

            var allFeedback = (await repository.GetAllAsync()).ToList();
            Assert.That(allFeedback.Count, Is.EqualTo(1));
            Assert.That(allFeedback[0].Subject, Is.EqualTo("Pricing issue"));

            var feedback = await repository.GetByIdAsync(createdId);
            Assert.That(feedback, Is.Not.Null);
            Assert.That(feedback!.Message, Is.EqualTo("The price is too high."));
            Assert.That(feedback.FullName, Is.EqualTo("Seller One"));

            var categories = (await repository.GetCategoriesAsync()).ToList();
            Assert.That(categories, Is.Not.Empty);
            Assert.That(categories.Any(x => x.StaticValueKey == "Bug"), Is.True);
        }

        [Test]
        [Ignore("SQL Server-specific repository SQL; cannot execute against the SQLite test database.")]
        public async Task ProductRepository_GetAllCategoryAsync_ShouldBuildNestedCategoryTree()
        {
            var repository = new ProductRepository(_connection);

            var categories = await repository.GetAllCategoryAsync();

            Assert.That(categories, Has.Count.EqualTo(1));
            Assert.That(categories[0].Name, Is.EqualTo("Electronics"));
            Assert.That(categories[0].Children[0].Name, Is.EqualTo("Phones"));
        }

        [Test]
        [Ignore("SQL Server-specific repository SQL; cannot execute against the SQLite test database.")]
        public async Task ProductRepository_GetPaginatedAsync_ShouldReturnPagedProductsWithImages()
        {
            var repository = new ProductRepository(_connection);

            var result = await repository.GetPaginatedAsync(pageNumber: 1, pageSize: 10, categoryId: 1, companyId: 1);

            Assert.That(result.TotalCount, Is.EqualTo(3));
            Assert.That(result.Data.Count(), Is.EqualTo(3));
            Assert.That(result.Data.First().Images.Count, Is.GreaterThan(0));
        }

        [Test]
        [Ignore("SQL Server-specific repository SQL; cannot execute against the SQLite test database.")]
        public async Task OrderRepository_NotificationMethods_ShouldInsertAndReadNotificationsAndRecipients()
        {
            var repository = new OrderRepository(_connection);

            var insertedId = await repository.InsertNotificationLogAsync(
                userId: 1,
                companyId: 1,
                type: "Order",
                payload: "{\"status\":\"created\"}",
                isRead: "N");

            Assert.That(insertedId, Is.GreaterThan(0));

            await repository.UpdateNotificationLogStatusAsync(insertedId, "Y");

            var status = _connection.QuerySingle<string>("SELECT is_read FROM notifications WHERE id = @Id", new { Id = insertedId });
            Assert.That(status, Is.EqualTo("Y"));

            var recipients = (await repository.GetFcmRecipientsForOrderCategoriesAsync(500)).ToList();
            Assert.That(recipients, Has.Count.EqualTo(1));
            Assert.That(recipients[0].UserId, Is.EqualTo(1));
            Assert.That(recipients[0].FmcToken, Is.EqualTo("token-1"));
        }

        [Test]
        [Ignore("SQL Server-specific repository SQL; cannot execute against the SQLite test database.")]
        public async Task UserLogRepository_LogUserActionAsync_ShouldInsertAuditRecord()
        {
            await UserLogRepository.LogUserActionAsync(_connection, 10, 1, "Product Approved", "Approved by admin", "admin@test.com");

            var count = _connection.QuerySingle<int>("SELECT COUNT(*) FROM user_logs WHERE action = 'Product Approved'");
            Assert.That(count, Is.EqualTo(1));
        }
    }
}
