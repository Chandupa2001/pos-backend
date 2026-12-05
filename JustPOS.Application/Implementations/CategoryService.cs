using JustPOS.Application.Common;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request.Category;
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
        ILogger<CategoryService> logger) : ICategoryService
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
    }
}
