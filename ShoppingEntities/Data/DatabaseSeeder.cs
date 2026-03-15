using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingEntities.Entities;

namespace ShoppingEntities.Data
{
    public class DatabaseSeeder
    {
        public static void SeedDatabase(ShoppingContext context)
        {
            try
            {
                // Only seed if database is empty
                if (context.Categories.Any() || context.Products.Any())
                {
                    Console.WriteLine("[Seeder] Database already seeded - skipping");
                    return;
                }

                Console.WriteLine("\n========== DATABASE SEEDING STARTED ==========\n");

                // Seed Categories
                try
                {
                    Console.WriteLine("[Seeder] Step 1: Creating categories...");
                    var categories = new List<Category>
                    {
                        new Category { Name = "Electronics", ParentCategoryId = null },
                        new Category { Name = "Clothing", ParentCategoryId = null },
                        new Category { Name = "Books", ParentCategoryId = null }
                    };

                    context.Categories.AddRange(categories);
                    context.SaveChanges();
                    Console.WriteLine($"[Seeder] ✅ Step 1 PASSED: {categories.Count} root categories created\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Seeder] ❌ Step 1 FAILED: {ex.Message}\n");
                    throw;
                }

                var electronicsCategory = context.Categories.FirstOrDefault(c => c.Name == "Electronics");
                var clothingCategory = context.Categories.FirstOrDefault(c => c.Name == "Clothing");
                var booksCategory = context.Categories.FirstOrDefault(c => c.Name == "Books");

                // Seed Subcategories
                try
                {
                    Console.WriteLine("[Seeder] Step 2: Creating subcategories...");
                    var subCategories = new List<Category>
                    {
                        new Category { Name = "Smartphones", ParentCategoryId = electronicsCategory?.CategoryId },
                        new Category { Name = "Laptops", ParentCategoryId = electronicsCategory?.CategoryId },
                        new Category { Name = "Men's Clothing", ParentCategoryId = clothingCategory?.CategoryId },
                        new Category { Name = "Women's Clothing", ParentCategoryId = clothingCategory?.CategoryId }
                    };

                    context.Categories.AddRange(subCategories);
                    context.SaveChanges();
                    Console.WriteLine($"[Seeder] ✅ Step 2 PASSED: {subCategories.Count} subcategories created\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Seeder] ❌ Step 2 FAILED: {ex.Message}\n");
                    throw;
                }

                var smartphonesCategory = context.Categories.FirstOrDefault(c => c.Name == "Smartphones");
                var laptopsCategory = context.Categories.FirstOrDefault(c => c.Name == "Laptops");
                var mensCategory = context.Categories.FirstOrDefault(c => c.Name == "Men's Clothing");
                var womensCategory = context.Categories.FirstOrDefault(c => c.Name == "Women's Clothing");

                // Seed Products
                try
                {
                    Console.WriteLine("[Seeder] Step 3: Creating products...");
                    var products = new List<Product>
                    {
                        new Product { Name = "iPhone 15 Pro", SKU = "PROD-001", Price = 999.99m, StockQuantity = 50, CategoryId = smartphonesCategory?.CategoryId ?? 1, CreatedAt = DateTime.Now },
                        new Product { Name = "Samsung Galaxy S24", SKU = "PROD-002", Price = 899.99m, StockQuantity = 45, CategoryId = smartphonesCategory?.CategoryId ?? 1, CreatedAt = DateTime.Now },
                        new Product { Name = "Google Pixel 8", SKU = "PROD-003", Price = 799.99m, StockQuantity = 30, CategoryId = smartphonesCategory?.CategoryId ?? 1, CreatedAt = DateTime.Now },
                        new Product { Name = "MacBook Pro 16", SKU = "PROD-004", Price = 2499.99m, StockQuantity = 20, CategoryId = laptopsCategory?.CategoryId ?? 2, CreatedAt = DateTime.Now },
                        new Product { Name = "Dell XPS 15", SKU = "PROD-005", Price = 1899.99m, StockQuantity = 25, CategoryId = laptopsCategory?.CategoryId ?? 2, CreatedAt = DateTime.Now },
                        new Product { Name = "HP Pavilion 15", SKU = "PROD-006", Price = 599.99m, StockQuantity = 40, CategoryId = laptopsCategory?.CategoryId ?? 2, CreatedAt = DateTime.Now },
                        new Product { Name = "Clean Code", SKU = "PROD-007", Price = 49.99m, StockQuantity = 100, CategoryId = booksCategory?.CategoryId ?? 3, CreatedAt = DateTime.Now },
                        new Product { Name = "Design Patterns", SKU = "PROD-008", Price = 54.99m, StockQuantity = 80, CategoryId = booksCategory?.CategoryId ?? 3, CreatedAt = DateTime.Now },
                        new Product { Name = "The Pragmatic Programmer", SKU = "PROD-009", Price = 59.99m, StockQuantity = 70, CategoryId = booksCategory?.CategoryId ?? 3, CreatedAt = DateTime.Now },
                        new Product { Name = "Cotton T-Shirt", SKU = "PROD-010", Price = 29.99m, StockQuantity = 200, CategoryId = mensCategory?.CategoryId ?? 4, CreatedAt = DateTime.Now },
                        new Product { Name = "Denim Jeans", SKU = "PROD-011", Price = 79.99m, StockQuantity = 150, CategoryId = mensCategory?.CategoryId ?? 4, CreatedAt = DateTime.Now },
                        new Product { Name = "Formal Shirt", SKU = "PROD-012", Price = 49.99m, StockQuantity = 120, CategoryId = mensCategory?.CategoryId ?? 4, CreatedAt = DateTime.Now },
                        new Product { Name = "Summer Dress", SKU = "PROD-013", Price = 59.99m, StockQuantity = 180, CategoryId = womensCategory?.CategoryId ?? 5, CreatedAt = DateTime.Now },
                        new Product { Name = "Leggings", SKU = "PROD-014", Price = 39.99m, StockQuantity = 220, CategoryId = womensCategory?.CategoryId ?? 5, CreatedAt = DateTime.Now },
                        new Product { Name = "Cardigan", SKU = "PROD-015", Price = 69.99m, StockQuantity = 100, CategoryId = womensCategory?.CategoryId ?? 5, CreatedAt = DateTime.Now }
                    };

                    context.Products.AddRange(products);
                    context.SaveChanges();
                    Console.WriteLine($"[Seeder] ✅ Step 3 PASSED: {products.Count} products created\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Seeder] ❌ Step 3 FAILED: {ex.Message}\n");
                    throw;
                }

                // Seed Users
                try
                {
                    Console.WriteLine("[Seeder] Step 4: Creating users...");
                    var users = new List<AppUser>
                    {
                        new AppUser {  Id = Guid.NewGuid().ToString(),Email = "admin@example.com", FullName = "Admin User" },
                        new AppUser {  Id = Guid.NewGuid().ToString(),Email = "john@example.com", FullName = "John Doe" },
                        new AppUser {  Id = Guid.NewGuid().ToString(),Email = "jane@example.com", FullName = "Jane Smith" },
                        new AppUser {  Id = Guid.NewGuid().ToString(),Email = "bob@example.com", FullName = "Bob Johnson" }
                    };

                    Console.WriteLine($"[Seeder] Adding {users.Count} users to context...");
                    context.Users.AddRange(users);

                    Console.WriteLine("[Seeder] Calling SaveChanges()...");
                    context.SaveChanges();
                    Console.WriteLine($"[Seeder] ✅ Step 4 PASSED: {users.Count} users created\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Seeder] ❌ Step 4 FAILED: {ex.Message}");
                    Console.WriteLine($"[Seeder] InnerException: {ex.InnerException?.Message}");
                    Console.WriteLine($"[Seeder] StackTrace: {ex.StackTrace}\n");
                    throw;
                }

                // Get created users
                try
                {
                    Console.WriteLine("[Seeder] Step 5: Fetching users from database...");
                    var adminUser = context.Users.FirstOrDefault(u => u.Email == "admin@example.com");
                    var johnUser = context.Users.FirstOrDefault(u => u.Email == "john@example.com");
                    var janeUser = context.Users.FirstOrDefault(u => u.Email == "jane@example.com");
                    var bobUser = context.Users.FirstOrDefault(u => u.Email == "bob@example.com");

                    Console.WriteLine("[Seeder] User IDs from database:");
                    Console.WriteLine($"  Admin: {adminUser?.Id ?? "NULL"}");
                    Console.WriteLine($"  John: {johnUser?.Id ?? "NULL"}");
                    Console.WriteLine($"  Jane: {janeUser?.Id ?? "NULL"}");
                    Console.WriteLine($"  Bob: {bobUser?.Id ?? "NULL"}\n");

                    // Seed Addresses
                    Console.WriteLine("[Seeder] Step 6: Creating addresses...");
                    var addresses = new List<Address>();

                    if (adminUser != null)
                    {
                        addresses.Add(new Address
                        {
                            Street = "123 Main Street",
                            City = "New York",
                            Country = "United States",
                            Zip = "10001",
                            UserId = adminUser.Id
                        });
                    }
                    else
                    {
                        Console.WriteLine("[Seeder] ⚠️ WARNING: Admin user not found");
                    }

                    if (johnUser != null)
                    {
                        addresses.Add(new Address
                        {
                            Street = "456 Oak Avenue",
                            City = "Los Angeles",
                            Country = "United States",
                            Zip = "90001",
                            UserId = johnUser.Id
                        });

                        addresses.Add(new Address
                        {
                            Street = "654 Maple Drive",
                            City = "Phoenix",
                            Country = "United States",
                            Zip = "85001",
                            UserId = johnUser.Id
                        });
                    }
                    else
                    {
                        Console.WriteLine("[Seeder] ⚠️ WARNING: John user not found");
                    }

                    if (janeUser != null)
                    {
                        addresses.Add(new Address
                        {
                            Street = "789 Pine Road",
                            City = "Chicago",
                            Country = "United States",
                            Zip = "60601",
                            UserId = janeUser.Id
                        });
                    }
                    else
                    {
                        Console.WriteLine("[Seeder] ⚠️ WARNING: Jane user not found");
                    }

                    if (bobUser != null)
                    {
                        addresses.Add(new Address
                        {
                            Street = "321 Elm Street",
                            City = "Houston",
                            Country = "United States",
                            Zip = "77001",
                            UserId = bobUser.Id
                        });
                    }
                    else
                    {
                        Console.WriteLine("[Seeder] ⚠️ WARNING: Bob user not found");
                    }

                    Console.WriteLine($"[Seeder] Adding {addresses.Count} addresses to context...");
                    context.Addresses.AddRange(addresses);

                    Console.WriteLine("[Seeder] Calling SaveChanges() for addresses...");
                    context.SaveChanges();
                    Console.WriteLine($"[Seeder] ✅ Step 6 PASSED: {addresses.Count} addresses created\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Seeder] ❌ Step 6 FAILED: {ex.Message}");
                    Console.WriteLine($"[Seeder] InnerException: {ex.InnerException?.Message}");
                    Console.WriteLine($"[Seeder] StackTrace: {ex.StackTrace}\n");
                    throw;
                }

                Console.WriteLine("========== DATABASE SEEDING COMPLETED SUCCESSFULLY ==========");
                Console.WriteLine("\n✅ Admin Account:");
                Console.WriteLine($"   Email: admin@example.com");
                Console.WriteLine($"   Password: admin123\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine("\n❌ ========== DATABASE SEEDING FAILED ==========");
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}\n");
            }
        }
    }
}
