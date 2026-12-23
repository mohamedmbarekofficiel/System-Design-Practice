// Task: replace the fat IOfficeDevice interface with per-capability contracts, keeping behavior identical (Interface Segregation).
// - One interface per capability: printing (PrintDocument), scanning (ScanPage), faxing (SendFax).
// - BasicPrinter implements only printing, FlatbedScanner only scanning, AllInOne all three.
// - Remove every "UNSUPPORTED" placeholder method and support flag from the device classes.
// - DeviceHub records which capabilities each device has (for example, a small entry holding the
//   optional printer, scanner, and faxer) and keeps its public API, including "UNSUPPORTED"
//   for unsupported operations and invalid indexes.

public interface IPrinter {
    string PrintDocument(string document);
} 

public interface IScanner {
    string ScanPage();
}

public interface IFax {
    string SendFax(string number);
}

public class BasicPrinter : IPrinter {

    public string PrintDocument(string document) {
        return "PRINTED: " + document;
    }
}

public class FlatbedScanner : IScanner {

    public string ScanPage() {
        return "SCANNED";
    }
}


public class AllInOne : IScanner, IPrinter, IFax {

    public string PrintDocument(string document) {
        return "PRINTED: " + document;
    }

    public string ScanPage() {
        return "SCANNED";
    }

    public string SendFax(string number) {
        return "FAXED TO " + number;
    }
}

public class DeviceInstance {
    public IPrinter Printer { get; set; }
    public IScanner Scanner { get; set; }
    public IFax Faxer { get; set; }

    public DeviceInstance(IPrinter printer, IScanner scanner, IFax faxer) {
        Printer = printer;
        Scanner = scanner;
        Faxer = faxer;
    }
}

public class DeviceHub {
    private readonly List<DeviceInstance> devices = new List<DeviceInstance>();

    private DeviceInstance At(int index) {
        if (index < 0 || index >= devices.Count) {
            return null;
        }
        return devices[index];
    }

    public int AddPrinter() {
        BasicPrinter printerInstance = new BasicPrinter();
        devices.Add(new DeviceInstance(printerInstance, null, null));
        return devices.Count - 1;
    }

    public int AddScanner() {
        FlatbedScanner scannerInstance = new FlatbedScanner();
        devices.Add(new DeviceInstance(null, scannerInstance, null));   
        return devices.Count - 1;
    }

    public int AddAllInOne() {
        AllInOne allInOneInstance = new AllInOne();
        devices.Add(new DeviceInstance(allInOneInstance, allInOneInstance, allInOneInstance));
        return devices.Count - 1;
    }

    public bool CanPrint(int index) {
        DeviceInstance device = At(index);
        return (device != null && device.Printer != null);
    }

    public bool CanScan(int index) {
        DeviceInstance device = At(index);
        return (device != null && device.Scanner != null);
    }

    public bool CanFax(int index) {
        DeviceInstance device = At(index);
        return (device != null && device.Faxer != null);
    }

    public string PrintDoc(int index, string document) {
        DeviceInstance device = At(index);
        if (device == null || device.Printer == null) {
            return "UNSUPPORTED";
        }
        return device.Printer.PrintDocument(document);
    }

    public string Scan(int index) {
        DeviceInstance device = At(index);
        if (device == null || device.Scanner == null) {
            return "UNSUPPORTED";
        }
        return device.Scanner.ScanPage();
    }

    public string Fax(int index, string number) {
        DeviceInstance device = At(index);
        if (device == null || device.Faxer == null) {
            return "UNSUPPORTED";
        }
        return device.Faxer.SendFax(number);
    }
}