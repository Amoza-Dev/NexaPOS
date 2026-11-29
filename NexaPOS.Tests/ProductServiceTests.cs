using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.DTOs.Product;
using NexaPOS.Domain.Entities;
using NexaPOS.Infrastructure.Persistence;
using NexaPOS.Infrastructure.Services;
using Xunit;

namespace NexaPOS.Tests;

public class ProductServiceTests
{
    // =========================================================
    // CREATE
    // =========================================================

    [Fact]
    public async Task CreateProductAsync_Should_Create_Product()
    {
        // Arrange
        var databaseName = Guid.NewGuid().ToString();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        var categoryId = Guid.NewGuid();
        var unitId = Guid.NewGuid();

        await using (var seedContext = new ApplicationDbContext(options, new TestCurrentUserService()))
        {
            seedContext.Categories.Add(new Category
            {
                Id = categoryId,
                Name = "خواردن"
            });

            seedContext.Units.Add(new Unit
            {
                Id = unitId,
                Name = "دانە",
                Symbol = "دانە"
            });

            await seedContext.SaveChangesAsync();
        }

        var factory = new TestDbContextFactory(options);
        var service = new ProductService(factory);

        var request = new CreateProductDto
        {
            Name = "شەربەتی پرتەقاڵ",
            SKU = "JUICE-001",
            CategoryId = categoryId,
            MinimumStock = 10,

            Units =
            {
                new ProductUnitDto
                {
                    UnitId = unitId,
                    ConversionFactor = 1,
                    IsBaseUnit = true,
                    CostPrice = 750,
                    SellingPrice = 1000
                }
            },

            Barcodes =
            {
                new ProductBarcodeDto
                {
                    Name = "پرتەقاڵ",
                    Barcode = "1234567890123"
                }
            }
        };

        // Act
        var productId =
            await service.CreateProductAsync(request);

        // Assert
        Assert.NotEqual(Guid.Empty, productId);

        await using var context =
            new ApplicationDbContext(options, new TestCurrentUserService());

        var product = await context.Products
            .Include(p => p.ProductUnits)
            .Include(p => p.ProductBarcodes)
            .FirstOrDefaultAsync(p => p.Id == productId);

        Assert.NotNull(product);

        Assert.Equal(
            "شەربەتی پرتەقاڵ",
            product.Name);

        Assert.Equal(
            "JUICE-001",
            product.SKU);

        Assert.Equal(
            categoryId,
            product.CategoryId);

        Assert.Equal(
            10,
            product.MinimumStock);

        Assert.True(product.IsActive);

        Assert.Single(product.ProductUnits);
        Assert.Single(product.ProductBarcodes);

        var productUnit =
            product.ProductUnits.First();

        Assert.Equal(
            unitId,
            productUnit.UnitId);

        Assert.True(
            productUnit.IsBaseUnit);

        Assert.Equal(
            1,
            productUnit.ConversionFactor);

        Assert.Equal(
            750,
            productUnit.CostPrice);

        Assert.Equal(
            1000,
            productUnit.SellingPrice);

        var barcode =
            product.ProductBarcodes.First();

        Assert.Equal(
            "پرتەقاڵ",
            barcode.Name);

        Assert.Equal(
            "1234567890123",
            barcode.Barcode);
    }


    [Fact]
    public async Task CreateProductAsync_Should_Throw_When_Sku_Already_Exists()
    {
        // Arrange
        var databaseName = Guid.NewGuid().ToString();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        var categoryId = Guid.NewGuid();
        var unitId = Guid.NewGuid();

        await using (var seedContext = new ApplicationDbContext(options, new TestCurrentUserService()))
        {
            seedContext.Categories.Add(new Category
            {
                Id = categoryId,
                Name = "خواردن"
            });

            seedContext.Units.Add(new Unit
            {
                Id = unitId,
                Name = "دانە",
                Symbol = "دانە"
            });

            seedContext.Products.Add(new Product
            {
                Id = Guid.NewGuid(),
                Name = "بەرهەمی یەکەم",
                SKU = "SKU-001",
                CategoryId = categoryId,
                IsActive = true
            });

            await seedContext.SaveChangesAsync();
        }

        var factory = new TestDbContextFactory(options);
        var service = new ProductService(factory);

        var request = new CreateProductDto
        {
            Name = "بەرهەمی دووەم",
            SKU = "SKU-001",
            CategoryId = categoryId,

            Units =
            {
                new ProductUnitDto
                {
                    UnitId = unitId,
                    ConversionFactor = 1,
                    IsBaseUnit = true,
                    CostPrice = 500,
                    SellingPrice = 700
                }
            }
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateProductAsync(request));
    }


    [Fact]
    public async Task CreateProductAsync_Should_Throw_When_Barcode_Already_Exists()
    {
        // Arrange
        var databaseName = Guid.NewGuid().ToString();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        var categoryId = Guid.NewGuid();
        var unitId = Guid.NewGuid();
        var existingProductId = Guid.NewGuid();

        await using (var seedContext = new ApplicationDbContext(options, new TestCurrentUserService()))
        {
            seedContext.Categories.Add(new Category
            {
                Id = categoryId,
                Name = "خواردن"
            });

            seedContext.Units.Add(new Unit
            {
                Id = unitId,
                Name = "دانە",
                Symbol = "دانە"
            });

            seedContext.Products.Add(new Product
            {
                Id = existingProductId,
                Name = "بەرهەمی یەکەم",
                SKU = "SKU-001",
                CategoryId = categoryId,
                IsActive = true
            });

            seedContext.ProductBarcodes.Add(new ProductBarcode
            {
                Id = Guid.NewGuid(),
                Name = "جۆری یەکەم",
                Barcode = "1234567890123",
                ProductId = existingProductId
            });

            await seedContext.SaveChangesAsync();
        }

        var factory = new TestDbContextFactory(options);
        var service = new ProductService(factory);

        var request = new CreateProductDto
        {
            Name = "بەرهەمی دووەم",
            SKU = "SKU-002",
            CategoryId = categoryId,

            Units =
            {
                new ProductUnitDto
                {
                    UnitId = unitId,
                    ConversionFactor = 1,
                    IsBaseUnit = true,
                    CostPrice = 500,
                    SellingPrice = 700
                }
            },

            Barcodes =
            {
                new ProductBarcodeDto
                {
                    Name = "جۆری دووەم",
                    Barcode = "1234567890123"
                }
            }
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateProductAsync(request));
    }


    [Fact]
    public async Task CreateProductAsync_Should_Throw_When_Product_Has_Multiple_Base_Units()
    {
        // Arrange
        var databaseName = Guid.NewGuid().ToString();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        var categoryId = Guid.NewGuid();
        var unitId1 = Guid.NewGuid();
        var unitId2 = Guid.NewGuid();

        await using (var seedContext = new ApplicationDbContext(options, new TestCurrentUserService()))
        {
            seedContext.Categories.Add(new Category
            {
                Id = categoryId,
                Name = "خواردن"
            });

            seedContext.Units.AddRange(
                new Unit
                {
                    Id = unitId1,
                    Name = "دانە",
                    Symbol = "دانە"
                },
                new Unit
                {
                    Id = unitId2,
                    Name = "پاکەت",
                    Symbol = "پاکەت"
                });

            await seedContext.SaveChangesAsync();
        }

        var factory = new TestDbContextFactory(options);
        var service = new ProductService(factory);

        var request = new CreateProductDto
        {
            Name = "شەربەتی پرتەقاڵ",
            SKU = "JUICE-002",
            CategoryId = categoryId,

            Units =
            {
                new ProductUnitDto
                {
                    UnitId = unitId1,
                    ConversionFactor = 1,
                    IsBaseUnit = true,
                    CostPrice = 750,
                    SellingPrice = 1000
                },

                new ProductUnitDto
                {
                    UnitId = unitId2,
                    ConversionFactor = 6,
                    IsBaseUnit = true,
                    CostPrice = 4500,
                    SellingPrice = 6000
                }
            }
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateProductAsync(request));
    }


    // =========================================================
    // UPDATE
    // =========================================================

    [Fact]
    public async Task UpdateProductAsync_Should_Update_Product()
    {
        // Arrange
        var databaseName = Guid.NewGuid().ToString();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        var categoryId = Guid.NewGuid();
        var unitId = Guid.NewGuid();
        var productId = Guid.NewGuid();

        var productUnitId = Guid.NewGuid();
        var productBarcodeId = Guid.NewGuid();

        await using (var seedContext = new ApplicationDbContext(options, new TestCurrentUserService()))
        {
            seedContext.Categories.Add(new Category
            {
                Id = categoryId,
                Name = "خواردن"
            });

            seedContext.Units.Add(new Unit
            {
                Id = unitId,
                Name = "دانە",
                Symbol = "دانە"
            });

            seedContext.Products.Add(new Product
            {
                Id = productId,
                Name = "شەربەتی کۆن",
                SKU = "JUICE-OLD",
                CategoryId = categoryId,
                MinimumStock = 5,
                IsActive = true
            });

            seedContext.ProductUnits.Add(new ProductUnit
            {
                Id = productUnitId,
                ProductId = productId,
                UnitId = unitId,
                ConversionFactor = 1,
                IsBaseUnit = true,
                CostPrice = 500,
                SellingPrice = 700
            });

            seedContext.ProductBarcodes.Add(new ProductBarcode
            {
                Id = productBarcodeId,
                ProductId = productId,
                Name = "جۆری کۆن",
                Barcode = "1111111111111"
            });

            await seedContext.SaveChangesAsync();
        }

        var factory = new TestDbContextFactory(options);
        var service = new ProductService(factory);

        var request = new UpdateProductDto
        {
            Name = "شەربەتی نوێ",
            SKU = "JUICE-NEW",
            Description = "تاقیکردنەوەی Update",
            CategoryId = categoryId,
            MinimumStock = 20,
            IsActive = true,

            Units =
            {
                new ProductUnitDto
                {
                    Id = productUnitId,
                    UnitId = unitId,
                    ConversionFactor = 1,
                    IsBaseUnit = true,
                    CostPrice = 750,
                    SellingPrice = 1000
                }
            },

            Barcodes =
            {
                new ProductBarcodeDto
                {
                    Id = productBarcodeId,
                    Name = "جۆری نوێ",
                    Barcode = "2222222222222"
                }
            }
        };

        // Act
        await service.UpdateProductAsync(
            productId,
            request);

        // Assert
        await using var context =
            new ApplicationDbContext(options, new TestCurrentUserService());

        var product = await context.Products
            .Include(p => p.ProductUnits)
            .Include(p => p.ProductBarcodes)
            .FirstOrDefaultAsync(p => p.Id == productId);

        Assert.NotNull(product);

        Assert.Equal(
            "شەربەتی نوێ",
            product.Name);

        Assert.Equal(
            "JUICE-NEW",
            product.SKU);

        Assert.Equal(
            "تاقیکردنەوەی Update",
            product.Description);

        Assert.Equal(
            20,
            product.MinimumStock);

        Assert.True(product.IsActive);

        Assert.Single(product.ProductUnits);
        Assert.Single(product.ProductBarcodes);

        var productUnit =
            product.ProductUnits.First();

        Assert.Equal(
            productUnitId,
            productUnit.Id);

        Assert.Equal(
            750,
            productUnit.CostPrice);

        Assert.Equal(
            1000,
            productUnit.SellingPrice);

        var barcode =
            product.ProductBarcodes.First();

        Assert.Equal(
            productBarcodeId,
            barcode.Id);

        Assert.Equal(
            "جۆری نوێ",
            barcode.Name);

        Assert.Equal(
            "2222222222222",
            barcode.Barcode);
    }


    // =========================================================
    // DELETE
    // =========================================================

    [Fact]
    public async Task DeleteProductAsync_Should_Soft_Delete_Product()
    {
        // Arrange
        var databaseName = Guid.NewGuid().ToString();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        var categoryId = Guid.NewGuid();
        var unitId = Guid.NewGuid();
        var productId = Guid.NewGuid();

        await using (var seedContext = new ApplicationDbContext(options, new TestCurrentUserService()))
        {
            seedContext.Categories.Add(new Category
            {
                Id = categoryId,
                Name = "خواردن"
            });

            seedContext.Units.Add(new Unit
            {
                Id = unitId,
                Name = "دانە",
                Symbol = "دانە"
            });

            seedContext.Products.Add(new Product
            {
                Id = productId,
                Name = "شەربەتی پرتەقاڵ",
                SKU = "JUICE-DELETE",
                CategoryId = categoryId,
                MinimumStock = 10,
                IsActive = true
            });

            await seedContext.SaveChangesAsync();
        }

        var factory = new TestDbContextFactory(options);
        var service = new ProductService(factory);

        // Act
        await service.DeleteProductAsync(productId);

        // Assert
        await using var context =
            new ApplicationDbContext(options, new TestCurrentUserService());

        var deletedProduct =
            await context.Products
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => p.Id == productId);

        Assert.NotNull(deletedProduct);

        Assert.True(
            deletedProduct.IsDeleted);

        Assert.NotNull(
            deletedProduct.DeletedAt);
    }


    [Fact]
    public async Task DeleteProductAsync_Should_Soft_Delete_Product_And_Children()
    {
        // Arrange
        var databaseName = Guid.NewGuid().ToString();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        var categoryId = Guid.NewGuid();
        var unitId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var productUnitId = Guid.NewGuid();
        var productBarcodeId = Guid.NewGuid();

        await using (var seedContext = new ApplicationDbContext(options, new TestCurrentUserService()))
        {
            seedContext.Categories.Add(new Category
            {
                Id = categoryId,
                Name = "خواردن"
            });

            seedContext.Units.Add(new Unit
            {
                Id = unitId,
                Name = "دانە",
                Symbol = "دانە"
            });

            seedContext.Products.Add(new Product
            {
                Id = productId,
                Name = "شەربەتی پرتەقاڵ",
                SKU = "JUICE-DELETE-CHILDREN",
                CategoryId = categoryId,
                MinimumStock = 10,
                IsActive = true
            });

            seedContext.ProductUnits.Add(new ProductUnit
            {
                Id = productUnitId,
                ProductId = productId,
                UnitId = unitId,
                ConversionFactor = 1,
                IsBaseUnit = true,
                CostPrice = 500,
                SellingPrice = 700
            });

            seedContext.ProductBarcodes.Add(new ProductBarcode
            {
                Id = productBarcodeId,
                ProductId = productId,
                Name = "جۆری سڕینەوە",
                Barcode = "9999999999999"
            });

            await seedContext.SaveChangesAsync();
        }

        var factory = new TestDbContextFactory(options);
        var service = new ProductService(factory);

        // Act
        await service.DeleteProductAsync(productId);

        // Assert
        await using var context =
            new ApplicationDbContext(options, new TestCurrentUserService());

        var deletedProduct =
            await context.Products
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => p.Id == productId);

        var deletedProductUnit =
            await context.ProductUnits
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => p.Id == productUnitId);

        var deletedProductBarcode =
            await context.ProductBarcodes
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => p.Id == productBarcodeId);

        Assert.NotNull(deletedProduct);
        Assert.NotNull(deletedProductUnit);
        Assert.NotNull(deletedProductBarcode);

        Assert.True(
            deletedProduct.IsDeleted);

        Assert.True(
            deletedProductUnit.IsDeleted);

        Assert.True(
            deletedProductBarcode.IsDeleted);

        Assert.NotNull(
            deletedProduct.DeletedAt);

        Assert.NotNull(
            deletedProductUnit.DeletedAt);

        Assert.NotNull(
            deletedProductBarcode.DeletedAt);
    }


    // =========================================================
    // GET BY ID
    // =========================================================

    [Fact]
    public async Task GetProductByIdAsync_Should_Return_Product_With_Units_And_Barcodes()
    {
        // Arrange
        var databaseName = Guid.NewGuid().ToString();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        var categoryId = Guid.NewGuid();
        var unitId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var productUnitId = Guid.NewGuid();
        var productBarcodeId = Guid.NewGuid();

        await using (var seedContext = new ApplicationDbContext(options, new TestCurrentUserService()))
        {
            seedContext.Categories.Add(new Category
            {
                Id = categoryId,
                Name = "خواردن"
            });

            seedContext.Units.Add(new Unit
            {
                Id = unitId,
                Name = "دانە",
                Symbol = "دانە"
            });

            seedContext.Products.Add(new Product
            {
                Id = productId,
                Name = "شەربەتی پرتەقاڵ",
                SKU = "JUICE-GET-001",
                Description = "تاقیکردنەوەی Get",
                CategoryId = categoryId,
                MinimumStock = 15,
                IsActive = true
            });

            seedContext.ProductUnits.Add(new ProductUnit
            {
                Id = productUnitId,
                ProductId = productId,
                UnitId = unitId,
                ConversionFactor = 1,
                IsBaseUnit = true,
                CostPrice = 750,
                SellingPrice = 1000
            });

            seedContext.ProductBarcodes.Add(new ProductBarcode
            {
                Id = productBarcodeId,
                ProductId = productId,
                Name = "جۆری پرتەقاڵ",
                Barcode = "1234567890123"
            });

            await seedContext.SaveChangesAsync();
        }

        var factory = new TestDbContextFactory(options);
        var service = new ProductService(factory);

        // Act
        var result =
            await service.GetProductByIdAsync(productId);

        // Assert
        Assert.NotNull(result);

        Assert.Equal(
            productId,
            result.Id);

        Assert.Equal(
            "شەربەتی پرتەقاڵ",
            result.Name);

        Assert.Equal(
            "JUICE-GET-001",
            result.SKU);

        Assert.Equal(
            "تاقیکردنەوەی Get",
            result.Description);

        Assert.Equal(
            categoryId,
            result.CategoryId);

        Assert.Equal(
            15,
            result.MinimumStock);

        Assert.True(
            result.IsActive);

        Assert.Single(result.Units);

        var productUnit =
            result.Units.First();

        Assert.Equal(
            productUnitId,
            productUnit.Id);

        Assert.Equal(
            unitId,
            productUnit.UnitId);

        Assert.Equal(
            1,
            productUnit.ConversionFactor);

        Assert.True(
            productUnit.IsBaseUnit);

        Assert.Equal(
            750,
            productUnit.CostPrice);

        Assert.Equal(
            1000,
            productUnit.SellingPrice);

        Assert.Single(result.Barcodes);

        var barcode =
            result.Barcodes.First();

        Assert.Equal(
            productBarcodeId,
            barcode.Id);

        Assert.Equal(
            "جۆری پرتەقاڵ",
            barcode.Name);

        Assert.Equal(
            "1234567890123",
            barcode.Barcode);
    }


    // =========================================================
    // GET PRODUCTS
    // =========================================================

    [Fact]
    public async Task GetProductsAsync_Should_Return_Products()
    {
        // Arrange
        var databaseName = Guid.NewGuid().ToString();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        var categoryId = Guid.NewGuid();

        await using (var seedContext = new ApplicationDbContext(options, new TestCurrentUserService()))
        {
            seedContext.Categories.Add(new Category
            {
                Id = categoryId,
                Name = "خواردن"
            });

            seedContext.Products.AddRange(
                new Product
                {
                    Id = Guid.NewGuid(),
                    Name = "شەربەتی پرتەقاڵ",
                    SKU = "JUICE-001",
                    CategoryId = categoryId,
                    IsActive = true
                },

                new Product
                {
                    Id = Guid.NewGuid(),
                    Name = "شەربەتی سێو",
                    SKU = "JUICE-002",
                    CategoryId = categoryId,
                    IsActive = true
                },

                new Product
                {
                    Id = Guid.NewGuid(),
                    Name = "ئاوی خواردنەوە",
                    SKU = "WATER-001",
                    CategoryId = categoryId,
                    IsActive = true
                });

            await seedContext.SaveChangesAsync();
        }

        var factory = new TestDbContextFactory(options);
        var service = new ProductService(factory);

        // Act
        var result =
            await service.GetProductsAsync(
                pageNumber: 1,
                pageSize: 10);

        // Assert
        Assert.NotNull(result.Items);

        Assert.Equal(
            3,
            result.TotalCount);

        Assert.Equal(
            3,
            result.Items.Count);

        Assert.Contains(
            result.Items,
            p => p.Name == "شەربەتی پرتەقاڵ");

        Assert.Contains(
            result.Items,
            p => p.Name == "شەربەتی سێو");

        Assert.Contains(
            result.Items,
            p => p.Name == "ئاوی خواردنەوە");
    }


    [Fact]
    public async Task GetProductsAsync_Should_Search_By_Name()
    {
        // Arrange
        var databaseName = Guid.NewGuid().ToString();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        var categoryId = Guid.NewGuid();

        await using (var seedContext = new ApplicationDbContext(options, new TestCurrentUserService()))
        {
            seedContext.Categories.Add(new Category
            {
                Id = categoryId,
                Name = "خواردن"
            });

            seedContext.Products.AddRange(
                new Product
                {
                    Id = Guid.NewGuid(),
                    Name = "شەربەتی پرتەقاڵ",
                    SKU = "JUICE-001",
                    CategoryId = categoryId,
                    IsActive = true
                },

                new Product
                {
                    Id = Guid.NewGuid(),
                    Name = "شەربەتی سێو",
                    SKU = "JUICE-002",
                    CategoryId = categoryId,
                    IsActive = true
                },

                new Product
                {
                    Id = Guid.NewGuid(),
                    Name = "ئاوی خواردنەوە",
                    SKU = "WATER-001",
                    CategoryId = categoryId,
                    IsActive = true
                });

            await seedContext.SaveChangesAsync();
        }

        var factory = new TestDbContextFactory(options);
        var service = new ProductService(factory);

        // Act
        var result =
            await service.GetProductsAsync(
                searchTerm: "پرتەقاڵ",
                pageNumber: 1,
                pageSize: 10);

        // Assert
        Assert.Equal(
            1,
            result.TotalCount);

        Assert.Single(
            result.Items);

        Assert.Equal(
            "شەربەتی پرتەقاڵ",
            result.Items.First().Name);
    }


    [Fact]
    public async Task GetProductsAsync_Should_Search_By_SKU()
    {
        // Arrange
        var databaseName = Guid.NewGuid().ToString();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        var categoryId = Guid.NewGuid();

        await using (var seedContext = new ApplicationDbContext(options, new TestCurrentUserService()))
        {
            seedContext.Categories.Add(new Category
            {
                Id = categoryId,
                Name = "خواردن"
            });

            seedContext.Products.AddRange(
                new Product
                {
                    Id = Guid.NewGuid(),
                    Name = "شەربەتی پرتەقاڵ",
                    SKU = "JUICE-001",
                    CategoryId = categoryId,
                    IsActive = true
                },

                new Product
                {
                    Id = Guid.NewGuid(),
                    Name = "شەربەتی سێو",
                    SKU = "JUICE-002",
                    CategoryId = categoryId,
                    IsActive = true
                });

            await seedContext.SaveChangesAsync();
        }

        var factory = new TestDbContextFactory(options);
        var service = new ProductService(factory);

        // Act
        var result =
            await service.GetProductsAsync(
                searchTerm: "JUICE-002",
                pageNumber: 1,
                pageSize: 10);

        // Assert
        Assert.Equal(
            1,
            result.TotalCount);

        Assert.Single(
            result.Items);

        Assert.Equal(
            "JUICE-002",
            result.Items.First().SKU);
    }


    [Fact]
    public async Task GetProductsAsync_Should_Apply_Pagination()
    {
        // Arrange
        var databaseName = Guid.NewGuid().ToString();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        var categoryId = Guid.NewGuid();

        await using (var seedContext = new ApplicationDbContext(options, new TestCurrentUserService()))
        {
            seedContext.Categories.Add(new Category
            {
                Id = categoryId,
                Name = "خواردن"
            });

            for (var i = 1; i <= 15; i++)
            {
                seedContext.Products.Add(new Product
                {
                    Id = Guid.NewGuid(),
                    Name = $"بەرهەمی {i}",
                    SKU = $"SKU-{i:000}",
                    CategoryId = categoryId,
                    IsActive = true
                });
            }

            await seedContext.SaveChangesAsync();
        }

        var factory = new TestDbContextFactory(options);
        var service = new ProductService(factory);

        // Act
        var page1 =
            await service.GetProductsAsync(
                pageNumber: 1,
                pageSize: 10);

        var page2 =
            await service.GetProductsAsync(
                pageNumber: 2,
                pageSize: 10);

        // Assert
        Assert.Equal(
            15,
            page1.TotalCount);

        Assert.Equal(
            10,
            page1.Items.Count);

        Assert.Equal(
            15,
            page2.TotalCount);

        Assert.Equal(
            5,
            page2.Items.Count);
    }


    [Fact]
    public async Task GetProductsAsync_Should_Exclude_Deleted_Products()
    {
        // Arrange
        var databaseName = Guid.NewGuid().ToString();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        var categoryId = Guid.NewGuid();

        var activeProductId = Guid.NewGuid();
        var deletedProductId = Guid.NewGuid();

        await using (var seedContext = new ApplicationDbContext(options, new TestCurrentUserService()))
        {
            seedContext.Categories.Add(new Category
            {
                Id = categoryId,
                Name = "خواردن"
            });

            var activeProduct = new Product
            {
                Id = activeProductId,
                Name = "بەرهەمی چالاک",
                SKU = "ACTIVE-001",
                CategoryId = categoryId,
                IsActive = true
            };

            var deletedProduct = new Product
            {
                Id = deletedProductId,
                Name = "بەرهەمی سڕاوە",
                SKU = "DELETED-001",
                CategoryId = categoryId,
                IsActive = true
            };

            seedContext.Products.AddRange(
                activeProduct,
                deletedProduct);

            await seedContext.SaveChangesAsync();

            // ==========================================
            // Soft Delete
            // ==========================================

            deletedProduct.IsDeleted = true;
            deletedProduct.DeletedAt = DateTime.UtcNow;

            await seedContext.SaveChangesAsync();
        }

        var factory = new TestDbContextFactory(options);
        var service = new ProductService(factory);

        // Act
        var result =
            await service.GetProductsAsync(
                pageNumber: 1,
                pageSize: 10);

        // Assert
        Assert.Equal(
            1,
            result.TotalCount);

        Assert.Single(
            result.Items);

        Assert.Equal(
            activeProductId,
            result.Items.First().Id);

        Assert.DoesNotContain(
            result.Items,
            p => p.Id == deletedProductId);
    }
}