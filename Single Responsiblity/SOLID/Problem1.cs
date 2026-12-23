// Task: break up this God class while keeping the public API and outputs identical (Single Responsibility).
// - InventoryManager: owns the stock map, availability checks, and stock updates.
// - NotificationService: owns confirmation formatting and the message history.
// - OrderProcessor: validation, pricing, order IDs, and workflow coordination.
// - Give OrderProcessor a constructor that takes an InventoryManager and a NotificationService,
//   and keep the no-argument form that builds defaults for the judge.
// Rejected orders must not change stock, consume an order ID, or record a confirmation.

using System.Collections;

public class InventoryManager
{
    private readonly Dictionary<string, int> stock = new Dictionary<string, int> {
        {"LAPTOP", 10}, {"PHONE", 25}, {"TABLET", 15}
    };

    public InventoryManager() { }

    public int StockOf(string productId)
    {
        return stock.ContainsKey(productId) ? stock[productId] : 0;
    }

    public bool HasStock(string productId, int quantity)
    {
        return stock.ContainsKey(productId) && stock[productId] - quantity >= quantity;
    }

    public void StockUpdate(string productId, int quantity)
    {
        stock[productId] -= quantity;
    }
}


public class NotificationService
{
    private readonly List<string> messages = new List<string>();

    public NotificationService() { }

    public void AddMessage(string customerEmail, string orderId, double total)
    {
        messages.Add(string.Format(
        System.Globalization.CultureInfo.InvariantCulture,
        "EMAIL {0} | {1} confirmed | total ${2:F2}",
        customerEmail, orderId, total));
    }

    public string[] Confirmations()
    {
        return messages.ToArray();
    }
}

public class OrderProcessor
{
    private int orderCounter = 0;
    private readonly InventoryManager inventoryManager;
    private readonly NotificationService notificationService;

    public OrderProcessor() : this(new InventoryManager(), new NotificationService()) { }

    public OrderProcessor(InventoryManager iManager, NotificationService nService)
    {
        this.inventoryManager = iManager;
        this.notificationService = nService;
    }

    private bool ValidEmail(string email)
    {
        int at = email.IndexOf('@');
        return at > 0 && at < email.Length - 1;
    }

    public string PlaceOrder(string productId, int quantity, string customerEmail)
    {
        if (productId == "" || quantity <= 0 || !ValidEmail(customerEmail))
        {
            return "INVALID_ORDER";
        }
        if (!inventoryManager.HasStock(productId, quantity)) return "OUT_OF_STOCK";
        inventoryManager.StockUpdate(productId, quantity);
        orderCounter++;
        string orderId = "ORD-" + orderCounter;
        double total = UnitPrice(productId) * quantity;
        notificationService.AddMessage(customerEmail, orderId, total);
        return orderId;
    }

    private int StockOf(string productId)
    {
        return inventoryManager.StockOf(productId);
    }

    private string[] Confirmations()
    {
        return notificationService.Confirmations();
    }

    public int OrderCount()
    {
        return orderCounter;
    }

    private double UnitPrice(string productId)
    {
        if (productId == "LAPTOP") return 1000.0;
        if (productId == "PHONE") return 500.0;
        if (productId == "TABLET") return 300.0;
        return 0.0;
    }
}