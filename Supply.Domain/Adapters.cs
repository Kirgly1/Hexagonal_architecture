using Supply.Domain;

namespace Supply.Infrastructure;

public class InMemoryOrderAdapter : IOrderRepository {
    private readonly Dictionary<string, SupplyOrder> _db = new();
    public void Save(SupplyOrder order) => _db[order.Id] = order;
    public SupplyOrder GetById(string id) => _db.GetValueOrDefault(id);
    public IEnumerable<SupplyOrder> GetAll() => _db.Values;
}

public class EmailSupplierAdapter : ISupplierService 
{
    public bool SendOrder(SupplyOrder order) 
    {
        Console.WriteLine($"[ADAPTER] Отправка Email поставщику: Заказ {order.Id} на {order.Product}");
        return true;
    }
}