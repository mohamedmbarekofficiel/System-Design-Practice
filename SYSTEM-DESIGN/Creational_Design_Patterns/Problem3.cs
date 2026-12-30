// Plugin products are pre-implemented. Do not change them.
public interface IWorkPlugin {
    string Name();

    string Initialize();

    string Execute(string text);
}

public class LoggerPlugin : IWorkPlugin {
    public string Name() {
        return "Logger";
    }

    public string Initialize() {
        return "[Logger] Initialized.";
    }

    public string Execute(string text) {
        return "[Logger] Logging: " + text;
    }
}

public class ValidatorPlugin : IWorkPlugin {
    public string Name() {
        return "Validator";
    }

    public string Initialize() {
        return "[Validator] Initialized.";
    }

    public string Execute(string text) {
        string verdict = text.Length > 0 ? "valid" : "invalid";
        return "[Validator] Input \"" + text + "\" is " + verdict + ".";
    }
}

public class TransformerPlugin : IWorkPlugin {
    public string Name() {
        return "Transformer";
    }

    public string Initialize() {
        return "[Transformer] Initialized.";
    }

    public string Execute(string text) {
        return "[Transformer] Result: " + text.ToUpperInvariant();
    }
}

// Implement the PluginCreator abstract class here.
public abstract class PluginCreator
{
    private int built = 0;
    private int runs = 0;
    private bool ready = false;
    private IWorkPlugin instance = null;

    public abstract string Label();

    protected abstract IWorkPlugin CreatePlugin();

    public List<string> Run(string text)
    {
        if (instance == null)
        {
            instance = CreatePlugin();
            built++;
        }
        List<string> lines = new List<string>();
        if (!ready)
        {
            lines.Add(instance.Initialize());
            ready = true;
        }
        lines.Add(instance.Execute(text));
        lines.Add("Plugin \"" + instance.Name() + "\" executed.");
        runs++;
        return lines;
    }


    public int Runs()
    {
        return runs;
    }

    public int BuiltCount()
    {
        return built;
    }
} 

// Implement the LoggerCreator class here.
public class LoggerCreator : PluginCreator
{
    LoggerPlugin logger = new LoggerPlugin();

    public override string Label()
    {
        return logger.Name();
    } 

    protected override IWorkPlugin CreatePlugin()
    {
        return logger;
    }
}

// Implement the ValidatorCreator class here.
public class ValidatorCreator : PluginCreator
{
    ValidatorPlugin validator = new ValidatorPlugin();

    public override string Label()
    {
        return validator.Name();
    } 

    protected override IWorkPlugin CreatePlugin()
    {
        return validator;
    }
}

// Implement the TransformerCreator class here.
public class TransformerCreator : PluginCreator
{
    TransformerPlugin transformer = new TransformerPlugin();

    public override string Label()
    {
        return transformer.Name();
    } 

    protected override IWorkPlugin CreatePlugin()
    {
        return transformer;
    }
}

// PluginHost is pre-implemented. Do not change it.
public class PluginHost {
    private readonly List<string> names = new List<string>();
    private readonly List<PluginCreator> creators = new List<PluginCreator>();

    public PluginHost() {
    }

    private int Find(string name) {
        for (int i = 0; i < names.Count; i++) {
            if (names[i] == name) {
                return i;
            }
        }
        return -1;
    }

    private PluginCreator MakeCreator(string kind) {
        if (kind == "logger") {
            return new LoggerCreator();
        }
        if (kind == "validator") {
            return new ValidatorCreator();
        }
        if (kind == "transformer") {
            return new TransformerCreator();
        }
        return null;
    }

    public bool RegisterPlugin(string name, string kind) {
        PluginCreator creator = MakeCreator(kind);
        if (creator == null || Find(name) >= 0) {
            return false;
        }
        names.Add(name);
        creators.Add(creator);
        return true;
    }

    public string[] RegisteredNames() {
        return names.ToArray();
    }

    public string LabelOf(string name) {
        int at = Find(name);
        return at < 0 ? "none" : creators[at].Label();
    }

    public string[] Run(string name, string text) {
        int at = Find(name);
        if (at < 0) {
            return new string[] { "Unknown plugin: " + name };
        }
        return creators[at].Run(text).ToArray();
    }

    public int RunCount(string name) {
        int at = Find(name);
        return at < 0 ? -1 : creators[at].Runs();
    }

    public int PluginsCreated() {
        int total = 0;
        foreach (PluginCreator creator in creators) {
            total += creator.BuiltCount();
        }
        return total;
    }
}

/**
 * Your PluginHost object will be instantiated and called as such:
 * PluginHost obj = new PluginHost();
 * bool param_1 = obj.RegisterPlugin(name, kind);
 * string[] param_2 = obj.RegisteredNames();
 * string param_3 = obj.LabelOf(name);
 * string[] param_4 = obj.Run(name, text);
 * int param_5 = obj.RunCount(name);
 * int param_6 = obj.PluginsCreated();
 */