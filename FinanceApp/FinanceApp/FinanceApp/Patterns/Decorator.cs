using System;
using System.Diagnostics;

namespace FinanceApp.Patterns
{
    // Декоратор (Structural Pattern) - для измерения времени
    public class TimerCmd : ICmd
    {
        private readonly ICmd _cmd;
        private readonly string _name;

        public TimerCmd(ICmd cmd, string name)
        {
            _cmd = cmd; _name = name;
        }

        public void Exec()
        {
            var sw = Stopwatch.StartNew();
            _cmd.Exec();
            sw.Stop();
            Console.WriteLine($"[{_name}] Time: {sw.ElapsedMilliseconds}ms");
        }
    }
}