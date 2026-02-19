using Supply.Domain;

namespace Supply.Infrastructure;

public class InMemoryRepository : IOrderRepository {
    private readonly Dictionary<string, SupplyOrder> _db = new();
    public void Save(SupplyOrder order) => _db[order.Id] = order;
    public SupplyOrder GetById(string id) => _db.GetValueOrDefault(id);
}