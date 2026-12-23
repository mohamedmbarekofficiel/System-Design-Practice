// Task: make GiftCardPayment honor the IPaymentMethod contract (Liskov Substitution).
// - Charge(amount) returns true only after charging exactly amount.
// - A positive amount above the remaining balance is refused: return false, change nothing.
// - Nonpositive amounts still return false without mutation.
// - No partial charges. Keep CardPayment, PaymentRegister, and the public API unchanged.

public interface IPaymentMethod {
    bool Charge(int amount);

    int ChargedTotal();

    string Describe();
}

public class CardPayment : IPaymentMethod {
    private readonly string name;
    private int charged = 0;

    public CardPayment(string name) {
        this.name = name;
    }

    public bool Charge(int amount) {
        if (amount <= 0) {
            return false;
        }
        charged += amount;
        return true;
    }

    public int ChargedTotal() {
        return charged;
    }

    public string Describe() {
        return "Card " + name + " charged " + charged;
    }
}

public class GiftCardPayment : IPaymentMethod {
    private readonly string name;
    private int balance;
    private int charged = 0;

    public GiftCardPayment(string name, int balance) {
        this.name = name;
        this.balance = balance;
    }

    public bool Charge(int amount) {
        if (amount <= 0 || balance == 0 || amount > balance) {
            return false;
        }
        balance -= amount;
        charged += amount;
        return true;
    }

    public int ChargedTotal() {
        return charged;
    }

    public string Describe() {
        return "Gift " + name + " remaining " + balance + " charged " + charged;
    }
}

public class PaymentRegister {
    private readonly List<IPaymentMethod> methods = new List<IPaymentMethod>();

    private IPaymentMethod At(int index) {
        if (index < 0 || index >= methods.Count) {
            return null;
        }
        return methods[index];
    }

    public int AddCard(string name) {
        methods.Add(new CardPayment(name));
        return methods.Count - 1;
    }

    public int AddGiftCard(string name, int balance) {
        methods.Add(new GiftCardPayment(name, balance));
        return methods.Count - 1;
    }

    public bool Pay(int index, int amount) {
        IPaymentMethod method = At(index);
        if (method == null) {
            return false;
        }
        return method.Charge(amount);
    }

    public int ChargedTotal(int index) {
        IPaymentMethod method = At(index);
        if (method == null) {
            return -1;
        }
        return method.ChargedTotal();
    }

    public string Describe(int index) {
        IPaymentMethod method = At(index);
        if (method == null) {
            return "UNKNOWN";
        }
        return method.Describe();
    }
}