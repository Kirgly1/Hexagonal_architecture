using Supply.Domain;

namespace Supply.Infrastructure;

public class MockSupplierAdapter : ISupplierService {
    public bool SendOrder(SupplyOrder order) {
        Console.WriteLine($"[API] Заказ {order.Id} успешно отправлен поставщику.");
        return true;
    }
}