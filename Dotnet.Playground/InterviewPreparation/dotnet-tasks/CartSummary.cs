namespace Dotnet.Playground.InterviewPreparation.dotnet_tasks;

public sealed class CartSummary
{
    public decimal Subtotal { get; init; }
    public decimal Discount { get; init; }
    public decimal Total { get; init; }
    public int ItemCount { get; init; }
    public int DiscountedItemCount { get; init; }
    
    public static CartSummary Calculate(CartItem[] cart)
    {
        if (cart.Length == 0) return new CartSummary();
        
        var subtotals = new decimal[cart.Length];
        var price = cart.Sum(c => c.Price * c.Quantity);
        var discount = price > 4999 ? 15 : price > 2999 ? 10 : 0;
        var discountCounter = 0;
        
        for (var i = 0; i < cart.Length; i++)
        {
            if (CantBeWithDiscount(cart[i]))
            {
                subtotals[i] = CalcSubtotal(cart[i]);
                continue;
            }
            
            subtotals[i] = CalcSubtotal(cart[i]) * (1 - discount / 100m);
            discountCounter++;
        }

        return new CartSummary
        {
            Subtotal = price,
            Discount = discount,
            Total = subtotals.Sum(),
            ItemCount = cart.Length,
            DiscountedItemCount = discountCounter
        };
    }

    private static bool CantBeWithDiscount(CartItem ci) => ci.IsAlcohol || ci.Discounted;

    private static decimal CalcSubtotal(CartItem ci)
    {
        if (ci.Quantity <= 0) return 0;
        if (ci.Price <= 0) return 0;

        return ci.Quantity * ci.Price;
    }
}

public sealed class CartItem
{
    public string Sku { get; init; } = null!;
    public string Name { get; init; } = null!;
    public decimal Price { get; init; }
    public int Quantity { get; init; }
    public bool IsAlcohol { get; init; }
    public bool Discounted { get; init; }
}

