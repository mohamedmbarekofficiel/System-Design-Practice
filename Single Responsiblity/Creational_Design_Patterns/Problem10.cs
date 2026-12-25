// Implement interface IWidget with string Render() and IWidget Clone()
public interface IWidget {
    public string Render();
    public IWidget Clone();
}
// Provided classes. Complete only the clone() bodies marked TODO.
public class Label : IWidget {
    private string text;

    public Label(string text) {
        this.text = text;
    }

    public void SetText(string value) {
        text = value;
    }

    public string Render() {
        return "Label(" + text + ")";
    }

    public IWidget Clone() {
        // TODO: Return a new Label with the same text.
        return new Label(text);
    }
    
}

public class Button : IWidget {
    private string caption;

    public Button(string caption) {
        this.caption = caption;
    }

    public string Render() {
        return "Button[" + caption + "]";
    }

    public IWidget Clone() {
        // TODO: Return a new Button with the same caption.
        return new Button(caption);
    }

}

public class Panel : IWidget {
    private string title;
    private List<IWidget> children = new List<IWidget>();

    public Panel(string title) {
        this.title = title;
    }

    public void Add(IWidget child) {
        children.Add(child);
    }

    public int ChildCount() {
        return children.Count;
    }

    public IWidget Child(int index) {
        return children[index];
    }

    public string Render() {
        List<string> parts = new List<string>();
        foreach (IWidget child in children) {
            parts.Add(child.Render());
        }
        return "Panel<" + title + ">{" + string.Join(", ", parts) + "}";
    }

    public IWidget Clone() {
        // TODO: Return a new Panel with the same title whose children are clones of these children,
        // obtained through the IWidget contract without checking what kind each child is.
        Panel panelClone = new Panel(title);
        foreach(IWidget item in children)
        {
            panelClone.Add(item.Clone());
        }
        return panelClone;
    }
}

// Provided judge-facing facade. Do not modify.
public class WidgetPalette {
    private Dictionary<string, IWidget> widgets = new Dictionary<string, IWidget>();

    public WidgetPalette() {
    }

    private bool Store(string name, IWidget widget) {
        if (name == "" || widget == null || widgets.ContainsKey(name)) {
            return false;
        }
        widgets[name] = widget;
        return true;
    }

    private IWidget Find(string name) {
        IWidget widget;
        return widgets.TryGetValue(name, out widget) ? widget : null;
    }

    public bool CreateLabel(string name, string text) {
        return Store(name, new Label(text));
    }

    public bool CreateButton(string name, string caption) {
        return Store(name, new Button(caption));
    }

    public bool CreatePanel(string name, string title) {
        return Store(name, new Panel(title));
    }

    public bool AddToPanel(string panel, string child) {
        Panel parent = Find(panel) as Panel;
        IWidget widget = Find(child);
        if (parent == null || widget == null || ReferenceEquals(parent, widget)) {
            return false;
        }
        parent.Add(widget);
        return true;
    }

    public bool CopyWidget(string source, string target) {
        IWidget widget = Find(source);
        if (widget == null || widgets.ContainsKey(target)) {
            return false;
        }
        return Store(target, widget.Clone());
    }

    public bool SetLabelText(string name, string text) {
        Label label = Find(name) as Label;
        if (label == null) {
            return false;
        }
        label.SetText(text);
        return true;
    }

    public bool SetPanelLabelText(string panel, int index, string text) {
        Panel parent = Find(panel) as Panel;
        if (parent == null || index < 0 || index >= parent.ChildCount()) {
            return false;
        }
        Label label = parent.Child(index) as Label;
        if (label == null) {
            return false;
        }
        label.SetText(text);
        return true;
    }

    public string Render(string name) {
        IWidget widget = Find(name);
        return widget == null ? "MISSING" : widget.Render();
    }

    public int WidgetCount() {
        return widgets.Count;
    }
}

/**
 * Your WidgetPalette object will be instantiated and called as such:
 * WidgetPalette obj = new WidgetPalette();
 * bool param_1 = obj.CreateLabel(name, text);
 * bool param_2 = obj.CreateButton(name, caption);
 * bool param_3 = obj.CreatePanel(name, title);
 * bool param_4 = obj.AddToPanel(panel, child);
 * bool param_5 = obj.CopyWidget(source, target);
 * bool param_6 = obj.SetLabelText(name, text);
 * bool param_7 = obj.SetPanelLabelText(panel, index, text);
 * string param_8 = obj.Render(name);
 * int param_9 = obj.WidgetCount();
 */