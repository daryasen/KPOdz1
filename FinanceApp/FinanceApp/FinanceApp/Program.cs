using System;
using System.IO;
using Microsoft.Extensions.DependencyInjection;
using FinanceApp.Models;
using FinanceApp.Patterns;

namespace FinanceApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // DI контейнер (соблюдение принципа Dependency Inversion)
            var sc = new ServiceCollection();

            // Регистрация сервисов (Single Responsibility)
            sc.AddSingleton<IRepo, CacheRepo>();
            sc.AddSingleton<IFact, DomainFact>();
            sc.AddSingleton<AccFacade>();
            sc.AddSingleton<CatFacade>();
            sc.AddSingleton<OpFacade>();
            sc.AddSingleton<AnalFacade>();
            sc.AddSingleton<ExpSvc>();

            var sp = sc.BuildServiceProvider();
            // Получение фасадов
            var accF = sp.GetRequiredService<AccFacade>();
            var catF = sp.GetRequiredService<CatFacade>();
            var opF = sp.GetRequiredService<OpFacade>();
            var analF = sp.GetRequiredService<AnalFacade>();
            var expS = sp.GetRequiredService<ExpSvc>();
            var repo = sp.GetRequiredService<IRepo>();
            var fact = sp.GetRequiredService<IFact>();

            // 1. Создание счетов через команды с декоратором
            Console.WriteLine("1. Создание счетов:");
            var cmd1 = new CreateAccCmd(accF, 1, "Основной", 10000);
            var timedCmd1 = new TimerCmd(cmd1, "CreateAcc#1");
            timedCmd1.Exec();

            var cmd2 = new CreateAccCmd(accF, 2, "Сберег", 50000);
            var timedCmd2 = new TimerCmd(cmd2, "CreateAcc#2");
            timedCmd2.Exec();

            // 2. Создание категорий
            Console.WriteLine("\n2. Создание категорий:");
            catF.Create(1, OpType.Exp, "Кафе");
            catF.Create(2, OpType.Exp, "Здоровье");
            catF.Create(3, OpType.Inc, "Зарплата");
            catF.Create(4, OpType.Inc, "Кэшбэк");
            Console.WriteLine("Созданы категории");

            // 3. Создание операций
            Console.WriteLine("\n3. Создание операций:");
            var opCmd1 = new CreateOpCmd(opF, 1, OpType.Inc, 1, 50000, DateTime.Now.AddDays(-10), 3, "ЗП Oct");
            new TimerCmd(opCmd1, "CreateOp#1").Exec();

            var opCmd2 = new CreateOpCmd(opF, 2, OpType.Exp, 1, 500, DateTime.Now.AddDays(-5), 1, "Кофе");
            new TimerCmd(opCmd2, "CreateOp#2").Exec();

            var opCmd3 = new CreateOpCmd(opF, 3, OpType.Exp, 1, 2000, DateTime.Now.AddDays(-3), 2, "Аптека");
            new TimerCmd(opCmd3, "CreateOp#3").Exec();

            var opCmd4 = new CreateOpCmd(opF, 4, OpType.Inc, 2, 1000, DateTime.Now.AddDays(-2), 4, "Кэшбэк");
            new TimerCmd(opCmd4, "CreateOp#4").Exec();

            // 4. Просмотр балансов
            Console.WriteLine("\n4. Текущие балансы:");
            foreach (var acc in accF.GetAll())
                Console.WriteLine($"  {acc.Name}: {acc.Bal}");

            // 5. Аналитика
            Console.WriteLine("\n5. Аналитика:");
            var analCmd = new AnalCmd(analF, DateTime.Now.AddDays(-30), DateTime.Now);
            new TimerCmd(analCmd, "Analytics").Exec();

            Console.WriteLine("\nГруппировка расходов:");
            var expGrp = analF.GrpByCat(OpType.Exp);
            foreach (var kvp in expGrp)
                Console.WriteLine($"  {kvp.Key}: {kvp.Value}");

            Console.WriteLine("\nГруппировка доходов:");
            var incGrp = analF.GrpByCat(OpType.Inc);
            foreach (var kvp in incGrp)
                Console.WriteLine($"  {kvp.Key}: {kvp.Value}");

            // 6. Экспорт данных (Visitor)
            Console.WriteLine("\n6. Экспорт данных:");
            expS.Exp("data.json", new JsonExpVis());
            Console.WriteLine("Экспорт в JSON: data.json");

            expS.Exp("data.yaml", new YamlExpVis());
            Console.WriteLine("Экспорт в YAML: data.yaml");

            expS.Exp("data.csv", new CsvExpVis());
            Console.WriteLine("Экспорт в CSV: data.csv");

            // 7. Тест импорта (Template Method)
            Console.WriteLine("\n7. Тест импорта:");
            repo.Clear();
            Console.WriteLine("Кэш очищен");

            var jsonImp = new JsonImp(repo, fact);
            jsonImp.Import("data.json");
            Console.WriteLine($"Импорт из JSON: {repo.GetAllAccs().Count} счетов, {repo.GetAllOps().Count} операций");

            // 8. Пересчет баланса
            Console.WriteLine("\n8. Пересчет баланса:");
            analF.RecalcBal();
            Console.WriteLine("Балансы пересчитаны");
            foreach (var acc in accF.GetAll())
                Console.WriteLine($"  {acc.Name}: {acc.Bal}");

            // 9. Редактирование
            Console.WriteLine("\n9. Редактирование счета:");
            accF.Update(1, name: "Основной (обновлен)");
            var acc1 = accF.Get(1);
            Console.WriteLine($"  Счет #1: {acc1?.Name}");

            // 10. Удаление
            Console.WriteLine("\n10. Удаление операции:");
            opF.Del(2);
            Console.WriteLine($"  Операций осталось: {opF.GetAll().Count}");

            Console.WriteLine("\nФайлы созданы:");
            Console.WriteLine("  - data.json");
            Console.WriteLine("  - data.yaml");
            Console.WriteLine("  - data.csv");
        }
    }
}