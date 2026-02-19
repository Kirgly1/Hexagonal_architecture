namespace Supply.Domain;

public interface IOrderRepository {
    void Save(SupplyOrder order);
    SupplyOrder GetById(string id);
}

public interface ISupplierService {
    bool SendOrder(SupplyOrder order);
}

public interface ISupplyOrderUseCase {
    void CreateNewOrder(string id, string product, int qty);
    void DeliverOrder(string id, bool isQualityOk);
    SupplyOrder GetOrder(string id);
}