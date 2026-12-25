// Task: undo the over-splitting without changing behavior (Single Responsibility).
// - Merge MutableNumber and the three Action classes into one Counter class that owns
//   the value and its increment, decrement, reset, and read operations.
// - Keep CounterFormatter separate: label and rendering are a presentation concern.
// - CounterPanel keeps its public API and delegates to Counter and CounterFormatter.

public class Counter {
    private int value = 0;

    public int Increment() {
        value++;
        return value;
    }

    public int Decrement() {
        value--;
        return value;
    }

    public int Reset() {
        value = 0;
        return value;
    }

    public int Value() {
        return value;
    }
}


public class CounterFormatter {
    private string label = "Count";

    public bool SetLabel(string value) {
        if (value.Length == 0) return false;
        label = value;
        return true;
    }

    public string Format(int value) {
        return label + ": " + value;
    }
}

public class CounterPanel {
    private readonly Counter counter = new Counter();    
    private readonly CounterFormatter formatter = new CounterFormatter();


    public int Increment() {
        return counter.Increment();
    }

    public int Decrement() {
        return counter.Decrement();
    }

    public int Reset() {
        return counter.Reset();
    }

    public int Value() {
        return counter.Value();
    }

    public bool SetLabel(string label) {
        return formatter.SetLabel(label);
    }

    public string Render() {
        return formatter.Format(counter.Value());
    }
}