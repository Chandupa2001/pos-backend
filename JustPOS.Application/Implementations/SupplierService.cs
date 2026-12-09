using JustPOS.Application.Common;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request.Supplier;
using JustPOS.Application.DTOs.Response;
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

        public async Task<Result> EditSupplierAsync(EditSupplierRequestDto request, string updatedBy)
        {
            // 1. Validate every input before any database query
            var validationError = SupplierRequestValidator.EditSupplierValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(Suppliers.InvalidInput(validationError));
            }

            var supplier = await suppliers.GetByCodeAsync(request.Code);
            if (supplier is null)
            {
                return Result.Failure(Suppliers.NotFound);
            }

            // 2. A field that was not sent keeps its value. An empty contact detail clears it
            var name = request.Name ?? supplier.Name;
            var contactPerson = request.ContactPerson is null ? supplier.ContactPerson : NullIfBlank(request.ContactPerson);
            var contactNumber = request.ContactNumber is null ? supplier.ContactNumber : NullIfBlank(request.ContactNumber);
            var email = request.Email is null ? supplier.Email : NullIfBlank(request.Email);

            // 3. A new name or email must be unused. Changing only the letter case is allowed
            if (!string.Equals(name, supplier.Name, StringComparison.OrdinalIgnoreCase)
                && await suppliers.NameExistsAsync(name))
            {
                return Result.Failure(Suppliers.NameExists);
            }

            if (email is not null
                && !string.Equals(email, supplier.Email, StringComparison.OrdinalIgnoreCase)
                && await suppliers.EmailExistsAsync(email))
            {
                return Result.Failure(Suppliers.EmailExists);
            }

            var changedFields = new List<string>();
            if (name != supplier.Name) changedFields.Add(nameof(supplier.Name));
            if (contactPerson != supplier.ContactPerson) changedFields.Add(nameof(supplier.ContactPerson));
            if (contactNumber != supplier.ContactNumber) changedFields.Add(nameof(supplier.ContactNumber));
            if (email != supplier.Email) changedFields.Add(nameof(supplier.Email));

            if (changedFields.Count == 0)
            {
                return Result.Success();
            }

            supplier.Name = name;
            supplier.ContactPerson = contactPerson;
            supplier.ContactNumber = contactNumber;
            supplier.Email = email;

            // 4. Save. The code and the status are never changed here
            try
            {
                if (!await suppliers.UpdateAsync(supplier.Id, supplier))
                {
                    return Result.Failure(Suppliers.NotFound);
                }

                await suppliers.CommitAsync();
            }
            catch (DuplicateRecordException)
            {
                return Result.Failure(Suppliers.Duplicate);
            }

            // Only the field names are logged, never the values
            logger.LogInformation(
                "Supplier {SupplierId} updated by {ActorId}. Changed: {ChangedFields}",
                supplier.Id, updatedBy, string.Join(", ", changedFields));

            return Result.Success();
        }

        public async Task<Result> UpdateSupplierStatusAsync(UpdateSupplierStatusRequestDto request, string updatedBy)
        {
            var validationError = SupplierRequestValidator.UpdateSupplierStatusValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(Suppliers.InvalidInput(validationError));
            }

            var isActive = request.IsActive!.Value;

            if (!await suppliers.UpdateIsActiveStatusAsync(request.Code, isActive))
            {
                return Result.Failure(Suppliers.NotFound);
            }

            await suppliers.CommitAsync();

            logger.LogInformation(
                "Supplier {SupplierCode} status updated to {IsActive} by {ActorId}",
                request.Code, isActive, updatedBy);

            return Result.Success();
        }

        public async Task<Result<IReadOnlyList<SupplierResponseDto>>> GetAllAsync()
        {
            var allSuppliers = await suppliers.GetAllAsync();

            IReadOnlyList<SupplierResponseDto> response = allSuppliers
                .OrderBy(supplier => supplier.Name)
                .Select(supplier => new SupplierResponseDto(
                    supplier.Id,
                    supplier.Code,
                    supplier.Name,
                    supplier.ContactPerson,
                    supplier.ContactNumber,
                    supplier.Email,
                    supplier.IsActive))
                .ToList();

            return Result.Success(response);
        }
    }
}