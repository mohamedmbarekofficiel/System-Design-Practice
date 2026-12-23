// Task: make Apply() extensible without editing it (Open-Closed).
// - Introduce an ITextStep contract with one method: Apply(text) -> text.
// - Implement one step class per transformation: uppercase, prefix, reverse.
// - Add AddStep(step) as the single extension point; the three add helpers delegate to it.
// - Apply() loops over the steps in insertion order with no kind checks or type checks.
// Keep the public TextPipeline API unchanged.

public interface ITextStep {
    string Apply(string text);
}   


public class UppercaseStep : ITextStep {
    public string Apply(string text) {
        return text.ToUpper();
    }
}

public class PrefixStep : ITextStep {
    private readonly string prefix;

    public PrefixStep(string prefix) {
        this.prefix = prefix;
    }

    public string Apply(string text) {
        return prefix + text;
    }
}

public class ReverseStep : ITextStep {
    public string Apply(string text) {
        char[] charArray = text.ToCharArray();
        Array.Reverse(charArray);
        return new string(charArray);
    }
}

public class TextPipeline {
    private readonly List<ITextStep> kinds = new List<ITextStep>();
    private readonly List<string> values = new List<string>();

    public bool AddStep(ITextStep step, string prefix = "") {
        kinds.Add(step);
        values.Add(prefix);
        return true;
    }

    public bool AddUppercase() {
        UppercaseStep step = new UppercaseStep();
        return AddStep(step);
    }

    public bool AddPrefix(string prefix) {
        PrefixStep step = new PrefixStep(prefix);
        return AddStep(step, prefix);
    }

    public bool AddReverse() {
        ReverseStep step = new ReverseStep();
        return AddStep(step);
    }

    public int StepCount() {
        return kinds.Count;
    }

    public string Apply(string text) {
        string result = text;
        for (int i = 0; i < kinds.Count; i++) {
            result = kinds[i].Apply(result);
        }
        return result;
    }
}