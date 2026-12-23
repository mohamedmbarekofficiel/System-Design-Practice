public sealed class Counter {
    // TODO: Turn this class into a thread-safe singleton.
    // Hint: Use Lazy<T> or a static readonly field, and seal the class.
    private static readonly object stateLock = new object();
    private static volatile Counter instance = null;
    private int count = 0;

    public static Counter GetInstance()
    {
        if (instance == null)
        {
            lock (stateLock)
            {
                if (instance == null)
                {
                    instance = new Counter();
                }
            }
        }

        return instance;
    }

    public int Increment()
    {
        // TODO: Add one to the count and return the new value. Make it thread-safe.
        lock (stateLock)
        {   count++;
            return count;
        }
    }

    public int GetCount() {
        // TODO: Return the current count.
        lock (stateLock)
        {
            return count;
        }
    }

    public void Reset() {
        // TODO: Set the count back to 0 without replacing the singleton.
        lock (stateLock)
        {
            count = 0;
        }
    }
}

public class CounterGate {
    private readonly Counter counterA;
    private readonly Counter counterB;

    public CounterGate() {
        Counter.GetInstance().Reset();
        counterA = Counter.GetInstance();
        counterB = Counter.GetInstance();
    }

    public bool SameInstance() {
        return ReferenceEquals(counterA, counterB);
    }

    public int IncrementA() {
        return counterA.Increment();
    }

    public int IncrementB() {
        return counterB.Increment();
    }

    public int ReadA() {
        return counterA.GetCount();
    }

    public int ReadB() {
        return counterB.GetCount();
    }
}