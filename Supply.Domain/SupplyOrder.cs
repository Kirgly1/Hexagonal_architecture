namespace Supply.Domain;

public class SupplyOrder {
    public string Id { get; set; }
    public string Product { get; set; }
    public int Quantity { get; set; }
    public OrderStatus Status { get; set; }
}