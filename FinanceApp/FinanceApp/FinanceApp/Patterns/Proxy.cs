using System.Collections.Generic;
using System.Linq;
using FinanceApp.Models;

namespace FinanceApp.Patterns
{
    // Прокси (Structural Pattern) - in-memory кэш
    public interface IRepo
    {
        void AddAcc(BankAcc acc);
        void AddCat(Cat cat);
        void AddOp(Op op);
        BankAcc? GetAcc(int id);
        Cat? GetCat(int id);
        Op? GetOp(int id);
        List<BankAcc> GetAllAccs();
        List<Cat> GetAllCats();
        List<Op> GetAllOps();
        void DelAcc(int id);
        void DelCat(int id);
        void DelOp(int id);
        void Clear();
    }

    public class CacheRepo : IRepo
    {
        private Dictionary<int, BankAcc> _accs = new();
        private Dictionary<int, Cat> _cats = new();
        private Dictionary<int, Op> _ops = new();

        public void AddAcc(BankAcc acc) => _accs[acc.Id] = acc;
        public void AddCat(Cat cat) => _cats[cat.Id] = cat;
        public void AddOp(Op op) => _ops[op.Id] = op;
        public BankAcc? GetAcc(int id) => _accs.GetValueOrDefault(id);
        public Cat? GetCat(int id) => _cats.GetValueOrDefault(id);
        public Op? GetOp(int id) => _ops.GetValueOrDefault(id);
        public List<BankAcc> GetAllAccs() => _accs.Values.ToList();
        public List<Cat> GetAllCats() => _cats.Values.ToList();
        public List<Op> GetAllOps() => _ops.Values.ToList();
        public void DelAcc(int id) => _accs.Remove(id);
        public void DelCat(int id) => _cats.Remove(id);
        public void DelOp(int id) => _ops.Remove(id);
        public void Clear() { _accs.Clear(); _cats.Clear(); _ops.Clear(); }
    }
}