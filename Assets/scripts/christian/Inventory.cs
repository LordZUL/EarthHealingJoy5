using System.Collections.Generic;

// Static: survives scene changes. Don't attach to any object.
public static class Inventory
{
    public static int moldCount;
    public static int wireCount;

    public static bool newPage;
    public static readonly HashSet<string> collected = new HashSet<string>();
}
