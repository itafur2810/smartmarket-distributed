namespace Orders.Api.Features.Orders.CreateOrder;

public static class CreateOrderValidator
{
    public static Dictionary<string, string[]> Validate(
        CreateOrderRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.CustomerId))
        {
            errors["customerId"] =
                ["CustomerId is required."];
        }
        else if (request.CustomerId.Trim().Length > 100)
        {
            errors["customerId"] =
                ["CustomerId cannot exceed 100 characters."];
        }

        if (request.Items is null ||
            request.Items.Count == 0)
        {
            errors["items"] =
                ["At least one product is required."];

            return errors;
        }

        if (request.Items.Count > 50)
        {
            errors["items"] =
                ["An order cannot contain more than 50 items."];

            return errors;
        }

        var productIds = new HashSet<Guid>();

        for (var index = 0;
             index < request.Items.Count;
             index++)
        {
            var item = request.Items[index];

            var prefix = $"items[{index}]";

            if (item is null)
            {
                errors[prefix] =
                    ["Order item cannot be null."];

                continue;
            }

            if (item.ProductId == Guid.Empty)
            {
                errors[$"{prefix}.productId"] =
                    ["ProductId is required."];
            }
            else if (!productIds.Add(item.ProductId))
            {
                errors[$"{prefix}.productId"] =
                    ["Duplicate products are not allowed."];
            }

            if (string.IsNullOrWhiteSpace(
                item.ProductName))
            {
                errors[$"{prefix}.productName"] =
                    ["ProductName is required."];
            }
            else if (item.ProductName.Trim().Length > 200)
            {
                errors[$"{prefix}.productName"] =
                    ["ProductName cannot exceed 200 characters."];
            }

            if (item.Quantity <= 0 ||
                item.Quantity > 1000)
            {
                errors[$"{prefix}.quantity"] =
                    ["Quantity must be between 1 and 1000."];
            }

            if (item.UnitPrice <= 0 ||
                item.UnitPrice > 1000000000m)
            {
                errors[$"{prefix}.unitPrice"] =
                    ["UnitPrice must be greater than zero and cannot exceed 1000000000."];
            }
            else if (
                decimal.Round(item.UnitPrice, 2)
                != item.UnitPrice)
            {
                errors[$"{prefix}.unitPrice"] =
                    ["UnitPrice cannot contain more than two decimal places."];
            }
        }

        return errors;
    }
}