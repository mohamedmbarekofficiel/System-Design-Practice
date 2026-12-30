// Product contracts, concrete products, and the test-facing client are pre-implemented.
// Do not change them; complete only the factory types marked below.

public interface IThemeColor {
    string ThemeName();

    string Apply();
}

public interface IThemeFont {
    string ThemeName();

    string Render();
}

public class LightColor : IThemeColor {
    public string ThemeName() {
        return "light";
    }

    public string Apply() {
        return "Applying light color: #FFFFFF background, #000000 text";
    }
}

public class DarkColor : IThemeColor {
    public string ThemeName() {
        return "dark";
    }

    public string Apply() {
        return "Applying dark color: #1E1E1E background, #FFFFFF text";
    }
}

public class LightFont : IThemeFont {
    public string ThemeName() {
        return "light";
    }

    public string Render() {
        return "Rendering light theme font: Arial, 14px";
    }
}

public class DarkFont : IThemeFont {
    public string ThemeName() {
        return "dark";
    }

    public string Render() {
        return "Rendering dark theme font: Consolas, 14px";
    }
}

// Implement the IThemeFactory interface here.
public interface IThemeFactory
{
    public string ThemeName();
    public IThemeColor CreateColor();
    public IThemeFont CreateFont();
}

// Implement the LightThemeFactory class here.
public class LightThemeFactory : IThemeFactory
{
    public LightFont lightFont = new LightFont();
    public LightColor lightColor = new LightColor();

    public string ThemeName()
    {
        return lightFont.ThemeName();
    }

    public IThemeColor CreateColor()
    {
        return lightColor;
    }

    public IThemeFont CreateFont()
    {
        return lightFont;
    }
}

// Implement the DarkThemeFactory class here.
public class DarkThemeFactory : IThemeFactory
{
    public DarkFont darkFont = new DarkFont();
    public DarkColor darkColor = new DarkColor();

    public string ThemeName()
    {
        return darkFont.ThemeName();
    }

    public IThemeColor CreateColor()
    {
        return darkColor;
    }

    public IThemeFont CreateFont()
    {
        return darkFont;
    }
}

// ThemeManager is pre-implemented. Do not change it.
public class ThemeManager {
    private string theme;
    private IThemeColor color;
    private IThemeFont font;    private int switches = 0;

    public ThemeManager() {
        UseFactory(new LightThemeFactory());
    }

    private IThemeFactory FactoryFor(string name) {
        if (name == "light") {
            return new LightThemeFactory();
        }
        if (name == "dark") {
            return new DarkThemeFactory();
        }
        return null;
    }

    private void UseFactory(IThemeFactory factory) {
        theme = factory.ThemeName();
        color = factory.CreateColor();
        font = factory.CreateFont();
    }

    public bool SetTheme(string name) {
        IThemeFactory factory = FactoryFor(name);
        if (factory == null) {
            return false;
        }
        UseFactory(factory);
        switches++;
        return true;
    }

    public string CurrentTheme() {
        return theme;
    }

    public string ColorLine() {
        return color.Apply();
    }

    public string FontLine() {
        return font.Render();
    }

    public string PartsReport() {
        return "color=" + color.ThemeName() + ", font=" + font.ThemeName();
    }

    public int SwitchCount() {
        return switches;
    }
}