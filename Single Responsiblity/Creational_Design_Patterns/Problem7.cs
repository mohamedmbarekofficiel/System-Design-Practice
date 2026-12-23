public sealed class AppConfig {
    // TODO: Turn this class into a thread-safe singleton.
    // Hint: Use Lazy<T> or a static readonly field, and seal the class.
    private static readonly object x = new object();
    private volatile static AppConfig instance = null;
    private readonly Dictionary<string, string> settings = new Dictionary<string, string>();

    public static AppConfig GetInstance()
    {
        if (instance == null)
        {
            lock (x)
            {
                if (instance == null)
                {
                    instance = new AppConfig();
                }
            }
        }

        return instance;
    }

    public bool Set(string key, string value)
    {
        // TODO: Store the value. Return true when the key is new and false when it replaced a value.
        // The new-key check and the write must run under one lock.
        if (instance != null)
        {
            lock (x)
            {
                if (!settings.ContainsKey(key))
                {
                    settings.Add(key, value);
                    return true;
                }

                settings[key] = value;
            }
        }
        return false;
    }

    public string Get(string key)
    {
        // TODO: Return the stored value, or "MISSING" when the key is absent.
        if (instance != null)
        {
            lock (x)
            {
                if (settings.ContainsKey(key))
                {
                    return settings[key];
                }

                return "MISSING";
            }

        }
        return "";
    }

    public int Size() {
        // TODO: Return the number of stored keys.
        if (instance != null)
        {
            lock (x)
            {
                return settings.Keys.Count;
            }
        }
        return 0;
    }

    public void Reset()
    {
        // TODO: Remove every key without replacing the singleton.
        if (instance != null)
        {
            lock (x)
            {
                settings.Clear();
            }

        }
    }
}

public class ConfigGate {
    private readonly AppConfig configA;
    private readonly AppConfig configB;

    public ConfigGate() {
        AppConfig.GetInstance().Reset();
        configA = AppConfig.GetInstance();
        configB = AppConfig.GetInstance();
    }

    public bool SameInstance() {
        return ReferenceEquals(configA, configB);
    }

    public bool SetA(string key, string value) {
        return configA.Set(key, value);
    }

    public bool SetB(string key, string value) {
        return configB.Set(key, value);
    }

    public string GetA(string key) {
        return configA.Get(key);
    }

    public string GetB(string key) {
        return configB.Get(key);
    }

    public int Size() {
        return configA.Size();
    }
}