using Xunit;

namespace Dotnet.Playground.InterviewPreparation.dotnet_tasks;

public class CardSummaryTest
{
    [Fact]
    public void CalculateArrWithoutDiscount()
    {
        // arrange
        CartItem[] cartItems =
        [
            new CartItem()
            {
                Price = 500m,
                Discounted = false,
                IsAlcohol = true,
                Quantity = 2,
                Name = "eliksir",
                Sku = "ide1"
            },
            new CartItem()
            {
                Price = 500m,
                Discounted = false,
                IsAlcohol = true,
                Quantity = 2,
                Name = "eliksir",
                Sku = "ide1"
            },
        ];
        
        // act
        var actual = CartSummary.Calculate(cartItems);
        
        // assert
        Assert.Equal(2000m, actual.Subtotal);
        Assert.Equal(2000m, actual.Total);
        Assert.Equal(0, actual.DiscountedItemCount);
        Assert.Equal(0, actual.Discount);
        Assert.Equal(2, actual.ItemCount);
    }
    
    [Fact]
    public void CalculateArrWithDiscount()
    {
        // arrange
        CartItem[] cartItems =
        [
            new CartItem()
            {
                Price = 500m,
                Discounted = false,
                IsAlcohol = false,
                Quantity = 3,
                Name = "eliksir",
                Sku = "ide1"
            },
            new CartItem()
            {
                Price = 500m,
                Discounted = false,
                IsAlcohol = false,
                Quantity = 3,
                Name = "eliksir",
                Sku = "ide1"
            },
        ];

        var expectedTotal = 3000m * (1 - 10 / 100m);
        
        // act
        var actual = CartSummary.Calculate(cartItems);
        
        // assert
        Assert.Equal(3000m, actual.Subtotal);
        Assert.Equal(expectedTotal, actual.Total);
        Assert.Equal(2, actual.DiscountedItemCount);
        Assert.Equal(10, actual.Discount);
        Assert.Equal(2, actual.ItemCount);
    }
    
    [Fact]
    public void CalculateArrWithDiscountOne()
    {
        // arrange
        CartItem[] cartItems =
        [
            new CartItem()
            {
                Price = 500m,
                Discounted = false,
                IsAlcohol = false,
                Quantity = 3,
                Name = "eliksir",
                Sku = "ide1"
            },
            new CartItem()
            {
                Price = 500m,
                Discounted = false,
                IsAlcohol = true,
                Quantity = 3,
                Name = "eliksir",
                Sku = "ide1"
            },
        ];
        
        // act
        var actual = CartSummary.Calculate(cartItems);
        
        // assert
        Assert.Equal(3000m, actual.Subtotal);
        Assert.Equal(2850m, actual.Total);
        Assert.Equal(1, actual.DiscountedItemCount);
        Assert.Equal(10, actual.Discount);
        Assert.Equal(2, actual.ItemCount);
    }
}