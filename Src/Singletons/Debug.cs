using System;
using System.Text;
using System.Threading;
using Godot;

namespace SpaceRoguelike;

public static class Debug
{
    private static readonly bool IS_DEBUG = OS.IsDebugBuild();

    private static readonly ThreadLocal<StringBuilder> SB = new (() => new StringBuilder());

    private static string GetLogString(string message)
    {
        var (secs, usecs) = Math.DivRem(Time.Singleton.GetTicksUsec(), 1_000_000);
        SB.Value!
            .Append(secs)
            .Append('.')
            .Append(usecs.ToString("D6"))
            .Append(" [")
            .Append(Thread.CurrentThread.ManagedThreadId)
            .Append("] - ")
            .Append(message);
        var finalMessage = SB.ToString()!;
        SB.Value.Clear();
        return finalMessage;
    }
    
    public static void Log(string message)
    {
        var logString = GetLogString(message);
        if (IS_DEBUG)
        {
            GD.Print(logString);
        }
        else
        {
            GD.Print("Debug disabled");
        }
    }
    
    public static void Err(string message)
    {
        var logString = GetLogString(message);
        if (IS_DEBUG)
        {
            GD.PrintErr(logString);
        }
        else
        {
            GD.PrintErr("Debug disabled");
        }
    }
}