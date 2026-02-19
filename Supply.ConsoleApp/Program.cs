using Supply.Domain;
using Supply.Infrastructure;

var repo = new InMemoryRepository();
var supplier = new MockSupplierAdapter();

ISupplyOrderUseCase supplySystem = new SupplyOrderService(repo, supplier);

Console.WriteLine("Гексагональная архитектура закупки");
supplySystem.CreateNewOrder("ORD-100", "Сыр", 50);

var order = supplySystem.GetOrder("ORD-100");
Console.WriteLine($"Заказ создан. Статус: {order.Status}");

Console.WriteLine("Принимаем товар. Качество в норме? (y/n)");
bool ok = Console.ReadLine() == "y";
supplySystem.DeliverOrder("ORD-100", ok);

order = supplySystem.GetOrder("ORD-100");
Console.WriteLine($"Итоговый статус: {order.Status}");