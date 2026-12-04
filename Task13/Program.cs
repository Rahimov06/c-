using System;

namespace ProductOrderSystem
{
  enum OrderStatus
  {
    New,
    Processing,
    Completed,
    Cancelled
  }

  struct ProductDetails
  {
    public string Manufacturer { get; set; }
    public int WarrantyMonths { get; set; }
    public double WeightKg { get; set; }

    public ProductDetails(string manufacturer, int warrantyMonths, double weightKg)
    {
      Manufacturer = manufacturer;
      WarrantyMonths = warrantyMonths;
      WeightKg = weightKg;
    }

    public override string ToString()
    {
      return $"Истеҳсолкунанда: {Manufacturer}, Кафолат: {WarrantyMonths} моҳ, Вазн: {WeightKg} кг";
    }
  }

  class Order
  {
    public string ProductName { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public OrderStatus Status { get; set; }
    public ProductDetails Details { get; set; }

    public Order(string productName, decimal price, int quantity, ProductDetails details)
    {
      ProductName = productName;
      Price = price;
      Quantity = quantity;
      Details = details;
      Status = OrderStatus.New;
    }

    public decimal CalculateTotal()
    {
      return Price * Quantity;
    }

    public void UpdateStatus(OrderStatus newStatus)
    {
      Status = newStatus;
      Console.WriteLine($"[Навсозӣ] Ҳолати фармоиши '{ProductName}' ба '{Status}' иваз шуд.");
    }

    public void DisplayOrderInfo()
    {
      Console.WriteLine("=========================================");
      Console.WriteLine($"Маҳсулот: {ProductName}");
      Console.WriteLine($"Нарх: {Price:F2} сомонӣ | Миқдор: {Quantity} дона");
      Console.WriteLine($"Маблағи умумӣ: {CalculateTotal():F2} сомонӣ");
      Console.WriteLine($"Маълумоти иловагӣ: {Details}");
      Console.WriteLine($"Ҳолати кунунӣ: {GetStatusInTajik()} ({Status})");
      Console.WriteLine("=========================================\n");
    }

    private string GetStatusInTajik()
    {
      switch (Status)
      {
        case OrderStatus.New: return "Нав";
        case OrderStatus.Processing: return "Дар ҳоли коркард";
        case OrderStatus.Completed: return "Анҷомёфта";
        case OrderStatus.Cancelled: return "Бекоршуда";
        default: return "Номаълум";
      }
    }
  }

  class Program
  {
    static void Main(string[] args)
    {
      Console.OutputEncoding = System.Text.Encoding.UTF8;

      ProductDetails laptopDetails = new ProductDetails("ASUS", 24, 1.8);
      ProductDetails phoneDetails = new ProductDetails("Samsung", 12, 0.2);

      Order order1 = new Order("Ноутбуки ASUS Vivobook", 6500.00m, 2, laptopDetails);
      Order order2 = new Order("Смартфони Samsung Galaxy", 3200.00m, 1, phoneDetails);

      order1.DisplayOrderInfo();

      order1.UpdateStatus(OrderStatus.Processing);
      order1.UpdateStatus(OrderStatus.Completed);
      order1.DisplayOrderInfo();

      order2.UpdateStatus(OrderStatus.Cancelled);
      order2.DisplayOrderInfo();
    }
  }
}
