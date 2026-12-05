using JustPOS.Application.Common;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request.Product;
using JustPOS.Application.Exceptions;
using JustPOS.Application.Validators.Product;
using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.Enums;
using JustPOS.Domain.RepositoryInterface;
using Microsoft.Extensions.Logging;
using static JustPOS.Application.Constants.ErrorConstants;

namespace JustPOS.Application.Implementations
{
    public class ProductService(
        IProductRepository products,
        ICategoryRepository categories,
        ILogger<ProductService> logger) : IProductService
    {
        public async Task<Result> AddProductAsync(AddProductRequestDto request, string createdBy)
        {
            var validationError = ProductRequestValidator.AddProductValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(Products.InvalidInput(validationError));
            }

            if (await products.ProductExistsAsync(request.Code))
            {
                return Result.Failure(Products.CodeExists);
            }

            var category = await categories.GetByNameAsync(request.Category);
            if (category is null || !category.IsActive)
            {
                return Result.Failure(Products.CategoryNotFound);
            }

            var type = Enum.Parse<ProductType>(request.Type);

            if (type == ProductType.NON_INVENTORY && request.SellingPrice is null)
            {
                return Result.Failure(Products.SellingPriceRequired);
            }

            var product = new ProductDomain
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Code = request.Code,
                Type = type,
                MinStock = type == ProductType.INVENTORY ? request.MinStock ?? 0 : 0,
                SellingPrice = type == ProductType.NON_INVENTORY ? request.SellingPrice : null,
                CostPrice = type == ProductType.NON_INVENTORY ? request.CostPrice : 0,
                ImageUrl = request.ImageUrl,
                ImagePublicId = request.ImagePublicId,
                IsActive = true,
                CategoryId = category.Id,
            };

            try
            {
                await products.AddAsync(product);
                await products.CommitAsync();
            }
            catch (DuplicateRecordException)
            {
                return Result.Failure(Products.Duplicate);
            }

            logger.LogInformation(
                "Product {ProductId} ({ProductCode}, {ProductType}) created in category {CategoryId} by {ActorId}",
                product.Id, product.Code, product.Type, product.CategoryId, createdBy);

            return Result.Success();
        }
    }
}
