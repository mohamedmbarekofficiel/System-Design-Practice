// Task: add HonorsPolicy as a new IGradingPolicy implementation (Open-Closed).
// - Name() returns "honors".
// - LabelFor(score): 90 or more -> "HIGH HONORS", 75 to 89 -> "HONORS", below 75 -> "STANDARD".
// - Do not modify ScoreReporter, PassFailPolicy, or LetterGradePolicy.

public interface IGradingPolicy {
    string Name();

    string LabelFor(int score);
}

public class PassFailPolicy : IGradingPolicy {
    public string Name() {
        return "pass-fail";
    }

    public string LabelFor(int score) {
        if (score >= 60) {
            return "PASS";
        }
        return "FAIL";
    }
}

public class LetterGradePolicy : IGradingPolicy {
    public string Name() {
        return "letter";
    }

    public string LabelFor(int score) {
        if (score >= 90) {
            return "A";
        }
        if (score >= 80) {
            return "B";
        }
        if (score >= 70) {
            return "C";
        }
        if (score >= 60) {
            return "D";
        }
        return "F";
    }
}

public class HonorsPolicy : IGradingPolicy {
    public string Name() {
        return "honors";
    }

    public string LabelFor(int score) {
        if (score >= 90) {
            return "HIGH HONORS";
        }
        if (score >= 75) {
            return "HONORS";
        }
        return "STANDARD";
    }
}

public class ScoreReporter {
    private readonly List<IGradingPolicy> policies = new List<IGradingPolicy>();

    public ScoreReporter() {
        AddPolicy(new PassFailPolicy());
        AddPolicy(new LetterGradePolicy());
        AddPolicy(new HonorsPolicy());
    }

    public bool AddPolicy(IGradingPolicy policy) {
        if (policy == null || HasPolicy(policy.Name())) {
            return false;
        }
        policies.Add(policy);
        return true;
    }

    private IGradingPolicy FindPolicy(string name) {
        foreach (IGradingPolicy policy in policies) {
            if (policy.Name() == name) {
                return policy;
            }
        }
        return null;
    }

    public bool HasPolicy(string name) {
        return FindPolicy(name) != null;
    }

    public int PolicyCount() {
        return policies.Count;
    }

    public string LabelFor(string policyName, int score) {
        IGradingPolicy policy = FindPolicy(policyName);
        if (policy == null) {
            return "UNKNOWN POLICY";
        }
        return policy.LabelFor(score);
    }

    public string Report(string policyName, string student, int score) {
        string label = LabelFor(policyName, score);
        if (label == "UNKNOWN POLICY") {
            return label;
        }
        return student + ": " + label;
    }
}