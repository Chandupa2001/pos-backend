using JustPOS.Application.Common;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request.Supplier;
using JustPOS.Application.Exceptions;
using JustPOS.Application.Validators.Supplier;
using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.RepositoryInterface;
using Microsoft.Extensions.Logging;
using static JustPOS.Application.Constants.ErrorConstants;

namespace JustPOS.Application.Implementations
{
    public class SupplierService(
        ISupplierRepository suppliers,
        ILogger<SupplierService> logger) : ISupplierService
    {
        public async Task<Result> AddSupplierAsync(AddSupplierRequestDto request, string createdBy)
        {
            var validationError = SupplierRequestValidator.AddSupplierValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(Suppliers.InvalidInput(validationError));
            }

            // An empty optional value is saved as null, so many suppliers can have no email
            var email = NullIfBlank(request.Email);

            if (await suppliers.CodeExistsAsync(request.Code))
            {
                return Result.Failure(Suppliers.CodeExists);
            }

            if (await suppliers.NameExistsAsync(request.Name))
            {
                return Result.Failure(Suppliers.NameExists);
            }

            if (email is not null && await suppliers.EmailExistsAsync(email))
            {
                return Result.Failure(Suppliers.EmailExists);
            }

            var supplier = new SupplierDomain
            {
                Id = Guid.NewGuid(),
                Code = request.Code,
                Name = request.Name,
                ContactPerson = NullIfBlank(request.ContactPerson),
                ContactNumber = NullIfBlank(request.ContactNumber),
                Email = email,
                IsActive = true
            };

            try
            {
                await suppliers.AddAsync(supplier);
                await suppliers.CommitAsync();
            }
            catch (DuplicateRecordException)
            {
                return Result.Failure(Suppliers.Duplicate);
            }

            logger.LogInformation(
                "Supplier {SupplierId} ({SupplierCode}) created by {ActorId}",
                supplier.Id, supplier.Code, createdBy);

            return Result.Success();
        }

        private static string? NullIfBlank(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}