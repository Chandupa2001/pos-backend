using JustPOS.Application.Common;

namespace JustPOS.Application.Constants
{
    // Every error the API can return, in one place
    public static class ErrorConstants
    {
        public static class Auth
        {
            public static Error InvalidInput(string message) =>
                Error.Validation("Auth.InvalidInput", message);

            public static readonly Error InvalidCredentials =
                Error.Unauthorized("Auth.InvalidCredentials", "Invalid username or password");

            public static readonly Error Deactivated =
                Error.Unauthorized("Auth.Deactivated", "User is deactivated");
        }

        public static class Users
        {
            public static Error InvalidInput(string message) =>
                Error.Validation("User.InvalidInput", message);

            public static readonly Error EmailExists =
                Error.Conflict("User.EmailExists", "User already exists");

            public static readonly Error UsernameExists =
                Error.Conflict("User.UsernameExists", "Username already exists");

            public static readonly Error Duplicate =
                Error.Conflict("User.Duplicate", "User already exists");

            public static readonly Error SelfDeactivation =
                Error.Validation("User.SelfDeactivation", "You cannot deactivate your own account");

            public static readonly Error NotFound =
                Error.NotFound("User.NotFound", "User not found");

            public static readonly Error NotProfileOwner =
                Error.Forbidden("User.NotProfileOwner", "You can only edit your own profile");

            public static readonly Error RoleChangeNotAllowed =
                Error.Forbidden("User.RoleChangeNotAllowed", "Only an admin can change roles");

            public static readonly Error SelfRoleChange =
                Error.Validation("User.SelfRoleChange", "You cannot change your own role");

            public static readonly Error SelfDeletion =
                Error.Validation("User.SelfDeletion", "You cannot delete your own account");

            public static readonly Error WrongOldPassword =
                Error.Validation("User.WrongOldPassword", "Old password is incorrect");

            public static readonly Error SelfPasswordReset =
                Error.Validation("User.SelfPasswordReset", "Use change password for your own account");
        }

        public static class Setup
        {
            public static Error InvalidInput(string message) =>
                Error.Validation("Setup.InvalidInput", message);

            public static readonly Error InvalidKey =
                Error.Unauthorized("Setup.InvalidKey", "Invalid setup key");

            public static readonly Error AlreadyCompleted =
                Error.Conflict("Setup.AlreadyCompleted", "Setup has already been completed");
        }

        public static class Products
        {
            public static Error InvalidInput(string message) =>
                Error.Validation("Product.InvalidInput", message);

            public static readonly Error CodeExists =
                Error.Conflict("Product.CodeExists", "Product with this code already exists");

            public static readonly Error Duplicate =
                Error.Conflict("Product.Duplicate", "Product already exists");

            public static readonly Error CategoryNotFound =
                Error.NotFound("Product.CategoryNotFound", "Category not found");

            public static readonly Error SellingPriceRequired =
                Error.Validation("Product.SellingPriceRequired", "Selling price is required for non-inventory products");

            public static readonly Error NotFound =
                Error.NotFound("Product.NotFound", "Product not found");

            public static readonly Error HasStock =
                Error.Validation("Product.HasStock", "This product still has stock, so it cannot be converted to a non-inventory product");

            public static readonly Error HasDiscounts =
                Error.Conflict("Product.HasDiscounts", "This product has discounts, so its type cannot be changed");

            public static readonly Error PriceBelowDiscount =
                Error.Conflict("Product.PriceBelowDiscount", "A fixed discount of this product is not below the new selling price. Change the discount first");
        }

        public static class Categories
        {
            public static Error InvalidInput(string message) =>
                Error.Validation("Category.InvalidInput", message);

            public static readonly Error NameExists =
                Error.Conflict("Category.NameExists", "Category with this name already exists");

            public static readonly Error Duplicate =
                Error.Conflict("Category.Duplicate", "Category already exists");

            public static readonly Error NotFound =
                Error.NotFound("Category.NotFound", "Category not found");

            public static readonly Error HasProducts =
                Error.Conflict("Category.HasProducts", "This category has products. Deactivate category instead of deleting it");
        }

        public static class Suppliers
        {
            public static Error InvalidInput(string message) =>
                Error.Validation("Supplier.InvalidInput", message);

            public static readonly Error CodeExists =
                Error.Conflict("Supplier.CodeExists", "Supplier with this code already exists");

            public static readonly Error NameExists =
                Error.Conflict("Supplier.NameExists", "Supplier with this name already exists");

            public static readonly Error EmailExists =
                Error.Conflict("Supplier.EmailExists", "Supplier with this email already exists");

            public static readonly Error Duplicate =
                Error.Conflict("Supplier.Duplicate", "Supplier already exists");

            public static readonly Error NotFound =
                Error.NotFound("Supplier.NotFound", "Supplier not found");
        }

        public static class Stocks
        {
            public static Error InvalidInput(string message) =>
                Error.Validation("Stock.InvalidInput", message);

            public static readonly Error CodeExists =
                Error.Conflict("Stock.CodeExists", "Stock with this code already exists");

            public static readonly Error Duplicate =
                Error.Conflict("Stock.Duplicate", "Stock already exists");

            public static readonly Error SupplierNotFound =
                Error.NotFound("Stock.SupplierNotFound", "Supplier not found or inactive");

            public static Error ProductNotFound(string productCode) =>
                Error.NotFound("Stock.ProductNotFound", $"Product {productCode} not found");

            public static Error NotInventoryProduct(string productCode) =>
                Error.Validation("Stock.NotInventoryProduct", $"Product {productCode} is not an inventory product, so it cannot have stock");

            public static readonly Error NotFound =
                Error.NotFound("Stock.NotFound", "Stock not found");

            public static readonly Error ItemNotFound =
                Error.NotFound("Stock.ItemNotFound", "A stock item does not belong to this stock");

            public static readonly Error SoldItemRemoved =
                Error.Conflict("Stock.SoldItemRemoved", "An item with sold units cannot be removed");

            public static readonly Error SoldItemProductChanged =
                Error.Conflict("Stock.SoldItemProductChanged", "The product of an item with sold units cannot be changed");

            public static Error QuantityBelowSold(string productCode, int sold) =>
                Error.Conflict("Stock.QuantityBelowSold", $"{sold} units of product {productCode} are already sold, so the quantity cannot be lower");

            public static readonly Error ChangedMeanwhile =
                Error.Conflict("Stock.ChangedMeanwhile", "This stock was changed by someone else. Reload it and try again");

            public static readonly Error ItemHasDiscount =
                Error.Conflict("Stock.ItemHasDiscount", "An item with a discount cannot be removed or changed to another product");

            public static readonly Error PriceBelowDiscount =
                Error.Conflict("Stock.PriceBelowDiscount", "A fixed discount is not below the new selling price. Change the discount first");
        }

        public static class Discounts
        {
            public static Error InvalidInput(string message) =>
                Error.Validation("Discount.InvalidInput", message);

            public static readonly Error ProductNotFound =
                Error.NotFound("Discount.ProductNotFound", "Product not found");

            public static readonly Error StockItemRequired =
                Error.Validation("Discount.StockItemRequired", "A stock item is required for inventory products");

            public static readonly Error StockItemNotFound =
                Error.NotFound("Discount.StockItemNotFound", "Stock item not found for this product");

            public static Error QuantityExceedsStock(int available) =>
                Error.Validation("Discount.QuantityExceedsStock", $"Only {available} units are left in this stock item");

            public static Error ValueNotBelowPrice(decimal price) =>
                Error.Validation("Discount.ValueNotBelowPrice", $"A fixed discount must be less than the selling price of {price:0.00}");

            public static readonly Error Overlapping =
                Error.Conflict("Discount.Overlapping", "Another discount already covers part of this date range");

            public static readonly Error NotFound =
                Error.NotFound("Discount.NotFound", "Discount not found");

            public static readonly Error Expired =
                Error.Conflict("Discount.Expired", "An expired discount cannot be edited");

            public static Error QuantityBelowSold(int sold) =>
                Error.Conflict("Discount.QuantityBelowSold", $"{sold} units are already sold with this discount, so the quantity cannot be lower");

            public static readonly Error ChangedMeanwhile =
                Error.Conflict("Discount.ChangedMeanwhile", "This discount was changed meanwhile. Reload it and try again");

            public static readonly Error ExpiredStatus =
                Error.Conflict("Discount.ExpiredStatus", "The status of an expired discount cannot be changed");

            public static readonly Error HasSales =
                Error.Conflict("Discount.HasSales", "This discount has sales, so it cannot be deleted. Switch it off instead");
        }

        public static class Carts
        {
            public static Error InvalidInput(string message) =>
                Error.Validation("Cart.InvalidInput", message);

            public static readonly Error ProductNotFound =
                Error.NotFound("Cart.ProductNotFound", "Product not found");

            public static readonly Error ProductInactive =
                Error.Conflict("Cart.ProductInactive", "This product is not currently active");

            public static readonly Error StockItemRequired =
                Error.Validation("Cart.StockItemRequired", "A stock item is required for inventory products");

            public static readonly Error StockItemNotFound =
                Error.NotFound("Cart.StockItemNotFound", "Stock item not found for this product");

            public static readonly Error OutOfStock =
                Error.Conflict("Cart.OutOfStock", "This stock item is out of stock");

            public static readonly Error DiscountUnavailable =
                Error.Conflict("Cart.DiscountUnavailable", "This discount is no longer available. Refresh the product list");

            public static Error NotEnoughQuantity(int max) =>
                Error.Conflict("Cart.NotEnoughQuantity", $"Only {max} unit(s) available at this price");

            public static readonly Error ItemNotFound =
                Error.NotFound("Cart.ItemNotFound", "This item is not in your cart");
        }

        public static class Orders
        {
            public static Error InvalidInput(string message) =>
                Error.Validation("Order.InvalidInput", message);

            public static readonly Error EmptyCart =
                Error.Validation("Order.EmptyCart", "Cart is empty");

            public static Error ProductUnavailable(string name) =>
                Error.Conflict("Order.ProductUnavailable", $"\"{name}\" is no longer available. Remove it from the cart");

            public static Error PriceChanged(string name) =>
                Error.Conflict("Order.PriceChanged", $"The price of \"{name}\" has changed. Remove it from the cart and add it again");

            public static Error DiscountUnavailable(string name) =>
                Error.Conflict("Order.DiscountUnavailable", $"The discount on \"{name}\" is no longer available. Remove it from the cart and add it again");

            public static Error OutOfStock(string name) =>
                Error.Conflict("Order.OutOfStock", $"Not enough stock left for \"{name}\". Review the cart");

            public static readonly Error CartChanged =
                Error.Conflict("Order.CartChanged", "The cart changed during checkout. Review it and try again");

            public static Error CashInsufficient(decimal total) =>
                Error.Validation("Order.CashInsufficient", $"Cash received must cover the total of {total:0.00}");
        }
    }
}