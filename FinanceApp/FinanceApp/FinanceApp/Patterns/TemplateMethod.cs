using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using FinanceApp.Models;
using YamlDotNet.Serialization;

namespace FinanceApp.Patterns
{
    // Шаблонный метод (Behavioral Pattern)
    public abstract class ImpBase
    {
        protected IRepo _repo;
        protected IFact _fact;

        public ImpBase(IRepo repo, IFact fact)
        {
            _repo = repo; _fact = fact;
        }

        public void Import(string path)
        {
            var txt = File.ReadAllText(path);
            var data = Parse(txt);
            Save(data);
        }

        protected abstract ImpData Parse(string txt);

        private void Save(ImpData data)
        {
            foreach (var acc in data.Accs)
                _repo.AddAcc(acc);
            foreach (var cat in data.Cats)
                _repo.AddCat(cat);
            foreach (var op in data.Ops)
                _repo.AddOp(op);
        }
    }

    public class ImpData
    {
        public List<BankAcc> Accs { get; set; } = new();
        public List<Cat> Cats { get; set; } = new();
        public List<Op> Ops { get; set; } = new();
    }

    public class JsonImp : ImpBase
    {
        public JsonImp(IRepo repo, IFact fact) : base(repo, fact) { }

        protected override ImpData Parse(string txt)
        {
            return JsonSerializer.Deserialize<ImpData>(txt) ?? new ImpData();
        }
    }

    public class YamlImp : ImpBase
    {
        public YamlImp(IRepo repo, IFact fact) : base(repo, fact) { }

        protected override ImpData Parse(string txt)
        {
            var des = new DeserializerBuilder().Build();
            return des.Deserialize<ImpData>(txt);
        }
    }

    public class CsvImp : ImpBase
    {
        public CsvImp(IRepo repo, IFact fact) : base(repo, fact) { }

        protected override ImpData Parse(string txt)
        {
            var lines = txt.Split('\n');
            var data = new ImpData();

            var mode = "";
            foreach (var line in lines)
            {
                if (line.StartsWith("ACCS")) { mode = "acc"; continue; }
                if (line.StartsWith("CATS")) { mode = "cat"; continue; }
                if (line.StartsWith("OPS")) { mode = "op"; continue; }

                var parts = line.Split(',');
                if (parts.Length < 2) continue;

                try
                {
                    if (mode == "acc")
                        data.Accs.Add(new BankAcc(int.Parse(parts[0]), parts[1], decimal.Parse(parts[2])));
                    else if (mode == "cat")
                        data.Cats.Add(new Cat(int.Parse(parts[0]), Enum.Parse<OpType>(parts[1]), parts[2]));
                    else if (mode == "op")
                        data.Ops.Add(new Op(int.Parse(parts[0]), Enum.Parse<OpType>(parts[1]),
                            int.Parse(parts[2]), decimal.Parse(parts[3]), DateTime.Parse(parts[4]), int.Parse(parts[5])));
                }
                catch { }
            }
            return data;
        }
    }
}