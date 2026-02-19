namespace Supply.Domain;

public class SupplyOrderService : ISupplyOrderUseCase {
    private readonly IOrderRepository _repository;
    private readonly ISupplierService _supplierService;
    public SupplyOrderService(IOrderRepository repository, ISupplierService supplierService) {
        
        _repository = repository;
        _supplierService = supplierService;
    }

    public void CreateNewOrder(string id, string product, int qty) {
        var order = new SupplyOrder { Id = id, Product = product, Quantity = qty, Status = OrderStatus.Created };
        if (_supplierService.SendOrder(order)) {
            order.Status = OrderStatus.Sent;
        }
        _repository.Save(order);
    }

    public void DeliverOrder(string id, bool isQualityOk) {
        var order = _repository.GetById(id);
        if (order == null) return;

        order.Status = isQualityOk ? OrderStatus.Delivered : OrderStatus.Rejected;
        _repository.Save(order);
    }

    public SupplyOrder GetOrder(string id) => _repository.GetById(id);
}