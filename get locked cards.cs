using DVObjectManager;
using System;

class Program
{
    static void Main()
    {
        SessionManager manager = new SessionManager();

        manager.Connect(
            "http://docsvi.dc.bib.lv/DocsVision/StorageServer/StorageServerService.asmx",
            "DocsVision@BIB");

        UserSession session = manager.CreateSession();

        Console.WriteLine("Connected");

        var lockManager = session.LockManager;

        var locked = lockManager.LockedResources[false];

        if (locked == null || locked.Count == 0)
        {
            Console.WriteLine("No locked resources");
            return;
        }

        for (int i = 0; i < locked.Count; i++)
        {
            var item = locked[i];

            Console.WriteLine($"ID    : {item.ID}");
            Console.WriteLine($"Name  : {item.Name}");
            Console.WriteLine($"Owner : {item.OwnerName}");
            Console.WriteLine($"Status: {item.LockStatus}");
            Console.WriteLine("--------------------------------");
        }
    }
}
