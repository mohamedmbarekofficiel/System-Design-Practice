public interface IShippingCalculator
{
    Money CalculateShipping(Order order);
}