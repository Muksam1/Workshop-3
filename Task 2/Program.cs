using System;

class NullOperations
{
    public void PerformNullChecks()
    {
        string username = null;

        // Ternary Operator
        Console.WriteLine(username == null ? "Username is not available" : username);

        // Null-Coalescing Operator
        Console.WriteLine(username ?? "Username is not available (using ??)");

        // Null-Coalescing Assignment Operator
        username ??= "GuestUser";
        Console.WriteLine("Updated username: " + username);
    }
}

class Program
{
    static void Main()
    {
        NullOperations n = new NullOperations();
        n.PerformNullChecks();
    }
}
