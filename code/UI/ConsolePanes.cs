namespace Messenger.UI;

using System;

/// <summary>
/// Простой журнал вызовов в stderr — упрощённый аналог ConsolePanes из
/// эталонного проекта (team5_var10_football), без разделения экрана на
/// панели: там это оправдано полноэкранным TUI, здесь достаточно, чтобы
/// в терминале было видно, какие методы вызываются по ходу работы.
/// </summary>
public static class ConsolePanes
{
    public static void log(string line)
    {
        Console.Error.WriteLine(line);
    }
}
