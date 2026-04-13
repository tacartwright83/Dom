namespace GildedRoseKata;

public static class Logger
{
    public static bool Enabled = false;

    public static void Log(string msg)
    {
        if (Enabled)
            Console.WriteLine("[log] " + msg);
    }
}
