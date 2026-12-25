// Task: fix the stale minimum-length bug and split responsibilities (Single Responsibility).
// - Validation policy: owns the configurable minimum name length and the email rule.
// - Member registry: owns the set of registered names and duplicate checks.
// - Audit log: owns the "<name>: <result>" entries, one per attempt.
// - MemberSignup keeps its public API and only coordinates these collaborators.
// Rule order stays NAME_TOO_SHORT, INVALID_EMAIL, DUPLICATE, REGISTERED. Changing the
// minimum must affect every future SignUp call.


public class MemberSignup
{
    private readonly SignUpValidator validator;
    private readonly SignUpAudit auditLog = new SignUpAudit();
    private readonly MembersRegistry members = new MembersRegistry();

    public MemberSignup() : this(new SignUpValidator(), new SignUpAudit(), new MembersRegistry()) { }

    public MemberSignup(SignUpValidator validator, SignUpAudit auditLog, MembersRegistry members)
    {
        this.validator = validator;
        this.auditLog = auditLog;
        this.members = members;
    }

    public string SignUp(string name, string email)
    {
        string result;
        if (!validator.IsValidName(name))
        {
            result = "NAME_TOO_SHORT";
        }
        else if (!validator.IsValidEmail(email))
        {
            result = "INVALID_EMAIL";
        }
        else if (members.IsDuplicate(name))
        {
            result = "DUPLICATE";
        }
        else
        {
            members.AddMember(name);
            result = "REGISTERED";
        }

        auditLog.AddEntry(name, result);
        return result;
    }


    public bool SetMinimumNameLength(int minimum)
    {
        return validator.SetMinimumNameLength(minimum);
    }

    public int MemberCount()
    {
        return members.MemberCount();
    }

    public string[] AuditTrail()
    {
        return auditLog.AuditTrail();
    }
}


public class SignUpValidator
{
    private int minimumNameLength = 3;

    public SignUpValidator() { }

    public bool SetMinimumNameLength(int minimum)
    {
        if (minimum < 1 || minimum > 10) return false;
        minimumNameLength = minimum;
        return true;
    }

    public bool IsValidName(string name)
    {
        return name.Length >= minimumNameLength;
    }

    public bool IsValidEmail(string email)
    {
        int at = email.IndexOf('@');
        return at > 0 && at < email.Length - 1;
    }
}

public class SignUpAudit
{
    private readonly List<string> audit = new List<string>();
    public SignUpAudit() { }
    public void AddEntry(string name, string result)
    {
        audit.Add(name + ": " + result);
    }
    public string[] AuditTrail()
    {
        return audit.ToArray();
    }
}

public class MembersRegistry
{
    private readonly HashSet<string> members = new HashSet<string>();
    public MembersRegistry() { }

    public bool IsDuplicate(string name)
    {
        return members.Contains(name);
    }

    public void AddMember(string name)
    {
        members.Add(name);
    }

    public int MemberCount()
    {
        return members.Count;
    }
}