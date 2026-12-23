// Task: split ILifecyclePlugin into focused lifecycle contracts, keeping PluginHost's behavior identical (Interface Segregation).
// - Keep a small base contract for PluginName().
// - One interface per moment: start (OnStart), request (OnRequest(path)), stop (OnStop).
// - LoggerPlugin implements start + stop, CachePlugin start + request, MetricsPlugin request + stop.
// - Remove the empty-string placeholder hooks.
// - PluginHost fires only the plugins that implement a hook, in install order, and derives
//   HooksFor(index) from the implemented contracts instead of from empty results.

public interface IPlugin {
    string PluginName();
}

public interface IStartHook {
    string OnStart();
}

public interface IStopHook {
    string OnStop();
}

public interface IRequestHook {
    string OnRequest(string path);
}


public class LoggerPlugin : IPlugin, IStartHook, IStopHook {
    public string PluginName() {
        return "logger";
    }

    public string OnStart() {
        return "logger started";
    }

    public string OnStop() {
        return "logger stopped";
    }
}

public class CachePlugin : IPlugin, IStartHook, IRequestHook {
    public string PluginName() {
        return "cache";
    }

    public string OnStart() {
        return "cache warmed";
    }

    public string OnRequest(string path) {
        return "cache checked " + path;
    }

}

public class MetricsPlugin : IPlugin, IRequestHook, IStopHook {
    public string PluginName() {
        return "metrics";
    }

    public string OnRequest(string path) {
        return "metrics counted " + path;
    }

    public string OnStop() {
        return "metrics flushed";
    }
}

public class PluginHost {
    private readonly List<IPlugin> plugins;

    public PluginHost() {
        plugins = new List<IPlugin>();
    }

    private IPlugin At(int index) {
        if (index < 0 || index >= plugins.Count) {
            return null;
        }
        return plugins[index];
    }

    public int AddLogger() {
        plugins.Add(new LoggerPlugin());
        return plugins.Count - 1;
    }

    public int AddCache() {
        plugins.Add(new CachePlugin());
        return plugins.Count - 1;
    }

    public int AddMetrics() {
        plugins.Add(new MetricsPlugin());
        return plugins.Count - 1;
    }

    public int PluginCount() {
        return plugins.Count;
    }

    public string PluginName(int index) {
        IPlugin plugin = At(index);
        if (plugin == null) {
            return "UNKNOWN";
        }
        return plugin.PluginName();
    }

    public string HooksFor(int index) {
        IPlugin plugin = At(index);
        if (plugin == null) {
            return "UNKNOWN";
        }

        List<string> hooks = new List<string>();
        if (plugin is IStartHook) {
            hooks.Add("start");
        }
        if (plugin is IRequestHook) {
            hooks.Add("request");
        }
        if (plugin is IStopHook) {
            hooks.Add("stop");
        }
        return string.Join(",", hooks);
    }

    public string[] FireStart() {
        List<string> output = new List<string>();
        foreach (IPlugin plugin in plugins) {
            IStartHook hook = plugin as IStartHook;
            if (hook != null) {
                output.Add(hook.OnStart());
            }
        }
        return output.ToArray();
    }

    public string[] FireRequest(string path) {
        List<string> output = new List<string>();
        foreach (IPlugin plugin in plugins) {
            IRequestHook hook = plugin as IRequestHook; 
            if (hook != null) {
                output.Add(hook.OnRequest(path));
            }
        }
        return output.ToArray();
    }

    public string[] FireStop() {
        List<string> output = new List<string>();
        foreach (IPlugin plugin in plugins) {
            IStopHook hook = plugin as IStopHook;
            if (hook != null) {
                output.Add(hook.OnStop());
            }
        }
        return output.ToArray();
    }

}

/**
 * Your PluginHost object will be instantiated and called as such:
 * PluginHost obj = new PluginHost();
 * int param_1 = obj.AddLogger();
 * int param_2 = obj.AddCache();
 * int param_3 = obj.AddMetrics();
 * int param_4 = obj.PluginCount();
 * string param_5 = obj.PluginName(index);
 * string param_6 = obj.HooksFor(index);
 * string[] param_7 = obj.FireStart();
 * string[] param_8 = obj.FireRequest(path);
 * string[] param_9 = obj.FireStop();
 */