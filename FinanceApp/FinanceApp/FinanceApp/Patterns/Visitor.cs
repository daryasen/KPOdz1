using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using FinanceApp.Models;
using YamlDotNet.Serialization;

namespace FinanceApp.Patterns
{
    // Посетитель (Behavioral Pattern)
    public interface IExpVis
    {
        void Visit(List<BankAcc> accs, List<Cat> cats, List<Op> ops);
        string GetResult();
    }

    public class JsonExpVis : IExpVis
    {
        private string _res = "";

        public void Visit(List<BankAcc> accs, List<Cat> cats, List<Op> ops)
        {
            var data = new ImpData { Accs = accs, Cats = cats, Ops = ops };
            _res = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        }

        public string GetResult() => _res;
    }

    public class YamlExpVis : IExpVis
    {
        private string _res = "";

        public void Visit(List<BankAcc> accs, List<Cat> cats, List<Op> ops)
        {
            var data = new ImpData { Accs = accs, Cats = cats, Ops = ops };
            var ser = new SerializerBuilder().Build();
            _res = ser.Serialize(data);
        }

        public string GetResult() => _res;
    }

    public class CsvExpVis : IExpVis
    {
        private string _res = "";

        public void Visit(List<BankAcc> accs, List<Cat> cats, List<Op> ops)
        {
            var sb = new StringBuilder();

            sb.AppendLine("ACCS");
            foreach (var acc in accs)
                sb.AppendLine($"{acc.Id},{acc.Name},{acc.Bal}");

            sb.AppendLine("CATS");
            foreach (var cat in cats)
                sb.AppendLine($"{cat.Id},{cat.Type},{cat.Name}");

            sb.AppendLine("OPS");
            foreach (var op in ops)
                sb.AppendLine($"{op.Id},{op.Type},{op.AccId},{op.Amt},{op.Dt},{op.CatId}");

            _res = sb.ToString();
        }

        public string GetResult() => _res;
    }

    public class ExpSvc
    {
        private readonly IRepo _repo;

        public ExpSvc(IRepo repo) => _repo = repo;

        public void Exp(string path, IExpVis vis)
        {
            vis.Visit(_repo.GetAllAccs(), _repo.GetAllCats(), _repo.GetAllOps());
            File.WriteAllText(path, vis.GetResult());
        }
    }
}