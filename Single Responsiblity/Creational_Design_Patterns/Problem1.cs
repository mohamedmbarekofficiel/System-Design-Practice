// Product contracts, concrete products, and the test-facing client are pre-implemented.
// Do not change them; complete only the factory types marked below.

public interface IComputeService {
    string ProviderName();

    string Launch(string instanceType);
}

public interface IStorageService {
    string ProviderName();

    string CreateBucket(string bucketName);
}

public interface IDatabaseService {
    string ProviderName();

    string Provision(string engine, string size);
}

public class AwsCompute : IComputeService {
    public string ProviderName() {
        return "aws";
    }

    public string Launch(string instanceType) {
        return "Launching EC2 instance: " + instanceType;
    }
}

public class GcpCompute : IComputeService {
    public string ProviderName() {
        return "gcp";
    }

    public string Launch(string instanceType) {
        return "Launching GCE instance: " + instanceType;
    }
}

public class AwsStorage : IStorageService {
    public string ProviderName() {
        return "aws";
    }

    public string CreateBucket(string bucketName) {
        return "Creating S3 bucket: " + bucketName;
    }
}

public class GcpStorage : IStorageService {
    public string ProviderName() {
        return "gcp";
    }

    public string CreateBucket(string bucketName) {
        return "Creating GCS bucket: " + bucketName;
    }
}

public class AwsDatabase : IDatabaseService {
    public string ProviderName() {
        return "aws";
    }

    public string Provision(string engine, string size) {
        return "Provisioning RDS: " + engine + ", " + size;
    }
}

public class GcpDatabase : IDatabaseService {
    public string ProviderName() {
        return "gcp";
    }

    public string Provision(string engine, string size) {
        return "Provisioning Cloud SQL: " + engine + ", " + size;
    }
}

// Implement the ICloudFactory interface here.
public interface ICloudFactory {
    string ProviderName();
    IComputeService CreateCompute();
    IStorageService CreateStorage();
    IDatabaseService CreateDatabase();
}

// Implement the AwsCloudFactory class here.
public class AwsCloudFactory : ICloudFactory{
    public string ProviderName(){
        return "aws";
    }

    public IComputeService CreateCompute(){
        return new AwsCompute();
    }

    public IStorageService CreateStorage(){
        return new AwsStorage();
    }

    public IDatabaseService CreateDatabase(){
        return new AwsDatabase();
    }
}

// Implement the GcpCloudFactory class here.
public class GcpCloudFactory : ICloudFactory{
    public string ProviderName(){
        return "gcp";
    }

    public IComputeService CreateCompute(){
        return new GcpCompute();
    }

    public IStorageService CreateStorage(){
        return new GcpStorage();
    }

    public IDatabaseService CreateDatabase(){
        return new GcpDatabase();
    }
}

// ResourceRequest and CloudDeployment are pre-implemented. Do not change them.
public class ResourceRequest {
    public int Slot;
    public string First;
    public string Second;

    public ResourceRequest(int slot, string first, string second) {
        Slot = slot;
        First = first;
        Second = second;
    }
}

public class CloudDeployment {
    private const int MaxResources = 6;

    private string provider;
    private IComputeService compute;
    private IStorageService storage;
    private IDatabaseService database;
    private List<ResourceRequest> requests = new List<ResourceRequest>();

    public CloudDeployment() {
        UseFactory(new AwsCloudFactory());
    }

    private ICloudFactory FactoryFor(string name) {
        if (name == "aws") {
            return new AwsCloudFactory();
        }
        if (name == "gcp") {
            return new GcpCloudFactory();
        }
        return null;
    }

    private void UseFactory(ICloudFactory factory) {
        provider = factory.ProviderName();
        compute = factory.CreateCompute();
        storage = factory.CreateStorage();
        database = factory.CreateDatabase();
    }

    private bool Record(int slot, string first, string second) {
        if (requests.Count >= MaxResources) {
            return false;
        }
        requests.Add(new ResourceRequest(slot, first, second));
        return true;
    }

    public bool SetProvider(string name) {
        ICloudFactory factory = FactoryFor(name);
        if (factory == null || requests.Count > 0) {
            return false;
        }
        UseFactory(factory);
        return true;
    }

    public string CurrentProvider() {
        return provider;
    }

    public bool AddCompute(string instanceType) {
        return Record(0, instanceType, "");
    }

    public bool AddStorage(string bucketName) {
        return Record(1, bucketName, "");
    }

    public bool AddDatabase(string engine, string size) {
        return Record(2, engine, size);
    }

    public string[] Deploy() {
        if (requests.Count == 0) {
            return new string[] { "NOTHING TO DEPLOY" };
        }
        string[] lines = new string[requests.Count];
        for (int i = 0; i < requests.Count; i++) {
            ResourceRequest r = requests[i];
            if (r.Slot == 0) {
                lines[i] = compute.Launch(r.First);
            } else if (r.Slot == 1) {
                lines[i] = storage.CreateBucket(r.First);
            } else {
                lines[i] = database.Provision(r.First, r.Second);
            }
        }
        return lines;
    }

    public string PartsReport() {
        return "compute=" + compute.ProviderName()
               + ", storage=" + storage.ProviderName()
               + ", database=" + database.ProviderName();
    }

    public bool Reset() {
        if (requests.Count == 0) {
            return false;
        }
        requests = new List<ResourceRequest>();
        return true;
    }

    public int ResourceCount() {
        return requests.Count;
    }
}