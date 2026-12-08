using JustPOS.Application.Common;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request.Category;
using JustPOS.Application.DTOs.Response;
using JustPOS.Application.Exceptions;
using JustPOS.Application.Validators.Category;
using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.RepositoryInterface;
using Microsoft.Extensions.Logging;
using static JustPOS.Application.Constants.ErrorConstants;

namespace JustPOS.Application.Implementations
{
    public class CategoryService(
        ICategoryRepository categories,
        ILogger<CategoryService> logger,
        IProductRepository products) : ICategoryService
    {
        public async Task<Result> AddCategoryAsync(AddCategoryRequestDto request, string createdBy)
        {
            var validationError = CategoryRequestValidator.AddCategoryValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(Categories.InvalidInput(validationError));
            }

            if (await categories.CategoryExistsAsync(request.Name))
            {
                return Result.Failure(Categories.NameExists);
            }

            var category = new CategoryDomain
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                IsActive = true
            };

            try
            {
                await categories.AddAsync(category);
                await categories.CommitAsync();
            }
            catch (DuplicateRecordException)
            {
                return Result.Failure(Categories.Duplicate);
            }

            logger.LogInformation(
                "Category {CategoryId} ({CategoryName}) created by {ActorId}",
                category.Id, category.Name, createdBy);

            return Result.Success();
        }

        public async Task<Result> EditCategoryAsync(EditCategoryRequestDto request, string updatedBy)
        {
            // 1. Validate every input before any database query
            var validationError = CategoryRequestValidator.EditCategoryValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(Categories.InvalidInput(validationError));
            }

            var category = await categories.GetByIdAsync(request.CategoryId);
            if (category is null)
            {
                return Result.Failure(Categories.NotFound);
            }

            // 2. A field that was not sent keeps its value. An empty description clears it
            var name = request.Name ?? category.Name;
            var description = request.Description is null
                ? category.Description
                : string.IsNullOrWhiteSpace(request.Description) ? null : request.Description;

            // 3. A new name must be unused. Changing only the letter case is allowed
            if (!string.Equals(name, category.Name, StringComparison.OrdinalIgnoreCase)
                && await categories.CategoryExistsAsync(name))
            {
                return Result.Failure(Categories.NameExists);
            }

            var previousName = category.Name;

            category.Name = name;
            category.Description = description;

            // 4. Save. The status is never changed here
            try
            {
                if (!await categories.UpdateAsync(category.Id, category))
                {
                    return Result.Failure(Categories.NotFound);
                }

                await categories.CommitAsync();
            }
            catch (DuplicateRecordException)
            {
                return Result.Failure(Categories.Duplicate);
            }

            logger.LogInformation("Category {CategoryId} updated by {ActorId}", category.Id, updatedBy);

            if (name != previousName)
            {
                logger.LogInformation(
                    "Category {CategoryId} renamed from {OldName} to {NewName} by {ActorId}",
                    category.Id, previousName, name, updatedBy);
            }

            return Result.Success();
        }

        public async Task<Result> UpdateCategoryStatusAsync(UpdateCategoryStatusRequestDto request, string updatedBy)
        {
            var validationError = CategoryRequestValidator.UpdateCategoryStatusValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(Categories.InvalidInput(validationError));
            }

            var isActive = request.Status!.Value;

            if (!await categories.UpdateIsActiveStatusAsync(request.CategoryName, isActive))
            {
                return Result.Failure(Categories.NotFound);
            }

            await categories.CommitAsync();

            logger.LogInformation(
                "Category {CategoryName} status updated to {IsActive} by {ActorId}",
                request.CategoryName, isActive, updatedBy);

            return Result.Success(); 
        }

        public async Task<Result> DeleteCategoryAsync(DeleteCategoryRequestDto request, string deletedBy)
        {
            var validationError = CategoryRequestValidator.DeleteCategoryValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(Categories.InvalidInput(validationError));
            }

            var category = await categories.GetByNameAsync(request.CategoryName);
            if (category is null)
            {
                return Result.Failure(Categories.NotFound);
            }

            if (await products.IsCategoryHaveProducts(category.Id))
            {
                return Result.Failure(Categories.HasProducts);
            }

            await categories.DeleteCategoryAsync(category.Id);

            logger.LogInformation("Category {CategoryId} deleted by {ActorId}", category.Id, deletedBy);

            return Result.Success();
        }

        public async Task<Result<IReadOnlyList<CategoryResponseDto>>> GetAllAsync()
        {
            var allCategories = await categories.GetAllAsync();

            IReadOnlyList<CategoryResponseDto> response = allCategories
                .OrderBy(category => category.Name)
                .Select(category => new CategoryResponseDto(
                    category.Id,
                    category.Name,
                    category.Description,
                    category.IsActive))
                .ToList();

            return Result.Success(response);
        }
    }
}
