// Task: stop Snapshot from inheriting an editing contract it cannot honor (Liskov Substitution).
// - IDocument promises only Text(), Revision(), and Describe().
// - Add an IEditable contract that extends IDocument with Replace(text).
// - EditableDocument implements IEditable; Snapshot implements only IDocument.
// - DocumentLibrary.Replace returns false without mutation for snapshots and invalid indexes.
// All other public behavior stays the same.

public interface IDocument {

    string Text();

    int Revision();

    string Describe();
}

public class EditableDocument : IEditable {
    private readonly string title;
    private string content;
    private int revision = 0;

    public EditableDocument(string title, string content) {
        this.title = title;
        this.content = content;
    }

    public bool Replace(string text) {
        content = text;
        revision++;
        return true;
    }

    public string Text() {
        return content;
    }

    public int Revision() {
        return revision;
    }

    public string Describe() {
        return "Editable " + title + " r" + revision + ": " + content;
    }
}

public class Snapshot : IDocument {
    private readonly string title;
    private readonly string content;

    public Snapshot(string title, string content) {
        this.title = title;
        this.content = content;
    }

    public string Text() {
        return content;
    }

    public int Revision() {
        return 0;
    }

    public string Describe() {
        return "Snapshot " + title + ": " + content;
    }
}

public interface IEditable : IDocument {
    bool Replace(string text);
}

public class DocumentInstance {
    public IDocument Document { get; }
    public IEditable EditableDocument { get; }

    public DocumentInstance(IEditable editable, IDocument document) {
        Document = document;
        EditableDocument = editable ;
    }
}

public class DocumentLibrary {
    private readonly List<DocumentInstance> documents = new List<DocumentInstance>();

    private DocumentInstance At(int index) {
        if (index < 0 || index >= documents.Count) {
            return null;
        }
        return documents[index];
    }

    public int AddEditable(string title, string text) {
        IEditable editableDocument = new EditableDocument(title, text);
        documents.Add(new DocumentInstance(editableDocument, editableDocument));
        return documents.Count - 1;
    }

    public int AddSnapshot(string title, string text) {
        Snapshot snapshot = new Snapshot(title, text);
        documents.Add(new DocumentInstance(null, snapshot));
        return documents.Count - 1;
    }

    public bool Replace(int index, string text) {
        DocumentInstance document = At(index);
        if (document == null || document.EditableDocument == null) {
            return false;
        }
        return document.EditableDocument.Replace(text);
    }

    public string Text(int index) {
        DocumentInstance document = At(index);
        if (document == null) {
            return "UNKNOWN";
        }
        return document.Document.Text();
    }

    public int Revision(int index) {
        DocumentInstance document = At(index);
        if (document == null) {
            return -1;
        }
        return document.Document.Revision();
    }

    public string Describe(int index) {
        DocumentInstance document = At(index);
        if (document == null) {
            return "UNKNOWN";
        }
        return document.Document.Describe();
    }
}