public class Email {
    private readonly string to;
    private readonly string subject;
    private readonly List<string> cc;
    private readonly List<string> bcc;
    private readonly string body;
    private readonly string priority;
    private readonly List<string> attachments;

    public Email(EmailBuilder builder) {
        to = builder.To;
        subject = builder.Subject;
        cc = new List<string>(builder.CcList);
        bcc = new List<string>(builder.BccList);
        body = builder.BodyText;
        priority = builder.PriorityLevel;
        attachments = new List<string>(builder.AttachmentList);
    }

    public string Render() {
        return "Email{to='" + to
             + "', subject='" + subject
             + "', cc=[" + string.Join(", ", cc)
             + "], bcc=[" + string.Join(", ", bcc)
             + "], body='" + body
             + "', priority='" + priority
             + "', attachments=[" + string.Join(", ", attachments) + "]}";
    }
}

// Implement the complete EmailBuilder class here.
public class EmailBuilder
{
    public string To;
    public string Subject;
    public List<string> CcList = new List<string>();
    public List<string> BccList = new List<string>();
    public string BodyText = string.Empty;
    public string PriorityLevel = "normal";
    public List<string> AttachmentList = new List<string>();

    public Email Build()
    {
        return new Email(this);
    }

    public EmailBuilder(string to, string subject)
    {
        To = to;
        Subject = subject;
    }

    public EmailBuilder AddBcc(string address)
    {
        BccList.Add(address);
        return this;
    }

    public EmailBuilder AddCc(string address)
    {
        CcList.Add(address);
        return this;
    }

    public EmailBuilder AddAttachment(string name)
    {
        AttachmentList.Add(name);
        return this;
    }

    public EmailBuilder SetBody(string text)
    {
        BodyText = text;
        return this;
    }

    public EmailBuilder SetPriority(string prio)
    {
        PriorityLevel = prio;
        return this;
    }
    
}
public class EmailComposer {
    private EmailBuilder draft = null;
    private readonly List<Email> built = new List<Email>();

    public EmailComposer() {
    }

    public bool Start(string to, string subject) {
        if (to.Length == 0 || subject.Length == 0) {
            return false;
        }
        draft = new EmailBuilder(to, subject);
        return true;
    }

    public bool Cc(string address) {
        if (draft == null) {
            return false;
        }
        draft.AddCc(address);
        return true;
    }

    public bool Bcc(string address) {
        if (draft == null) {
            return false;
        }
        draft.AddBcc(address);
        return true;
    }

    public bool Body(string text) {
        if (draft == null) {
            return false;
        }
        draft.SetBody(text);
        return true;
    }

    public bool Priority(string level) {
        if (draft == null) {
            return false;
        }
        if (level != "low" && level != "normal" && level != "high") {
            return false;
        }
        draft.SetPriority(level);
        return true;
    }

    public bool Attachment(string name) {
        if (draft == null) {
            return false;
        }
        draft.AddAttachment(name);
        return true;
    }

    public string Build() {
        if (draft == null) {
            return "ERROR: no draft";
        }
        Email email = draft.Build();
        built.Add(email);
        return email.Render();
    }

    public string Rendered(int index) {
        if (index < 0 || index >= built.Count) {
            return "ERROR: no such email";
        }
        return built[index].Render();
    }

    public int BuildCount() {
        return built.Count;
    }
}