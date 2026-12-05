
using JustPOS.Domain.Enums;

namespace JustPOS.Application.Validators.Product
{
    public static class ProductTypeValidator
    {
        public static string? Validate(
            string? productType,
            string fieldLabel = "productType")
        {
            if (productType is not (nameof(ProductType.INVENTORY) or nameof(ProductType.NON_INVENTORY)))
            {
                return $"{fieldLabel} must be either \"INVENTORY\" or \"NON_INVENTORY\"";
            }

            return null;
        }
    }
}
