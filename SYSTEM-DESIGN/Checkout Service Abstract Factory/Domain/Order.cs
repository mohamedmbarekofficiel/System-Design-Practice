public class Order
{
    public record OrderLine(string Sku, int Quantity, decimal UnitPrice, decimal WeightKg);
    public record Address(string Street, string City, string State, string PostalCode, string Country);
    
    public required int Id { get; set; }
    public required string Email { get; set; }
    public required string Currency { get; set; }
    public required Address ShippingAdress { get; set; }
    public required List<OrderLine> Lines { get; set; } 

    public Money Subtotal => new(Lines.Sum(line => line.UnitPrice * line.Quantity), this.Currency);
}