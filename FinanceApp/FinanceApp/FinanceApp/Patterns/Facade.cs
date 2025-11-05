using System;
using System.Collections.Generic;
using System.Linq;
using FinanceApp.Models;

namespace FinanceApp.Patterns
{
    // Фасад (Structural Pattern)
    public class AccFacade
    {
        private readonly IRepo _repo;
        private readonly IFact _fact;

        public AccFacade(IRepo repo, IFact fact)
        {
            _repo = repo; _fact = fact;
        }

        public BankAcc Create(int id, string name, decimal bal)
        {
            var acc = _fact.CreateAcc(id, name, bal);
            _repo.AddAcc(acc);
            return acc;
        }

        public void Update(int id, string? name = null, decimal? bal = null)
        {
            var acc = _repo.GetAcc(id);
            if (acc == null) throw new Exception("Acc not found");
            if (name != null) acc.Name = name;
            if (bal.HasValue) acc.Bal = bal.Value;
        }

        public BankAcc? Get(int id) => _repo.GetAcc(id);
        public List<BankAcc> GetAll() => _repo.GetAllAccs();
        public void Del(int id) => _repo.DelAcc(id);
    }

    public class CatFacade
    {
        private readonly IRepo _repo;
        private readonly IFact _fact;

        public CatFacade(IRepo repo, IFact fact)
        {
            _repo = repo; _fact = fact;
        }

        public Cat Create(int id, OpType type, string name)
        {
            var cat = _fact.CreateCat(id, type, name);
            _repo.AddCat(cat);
            return cat;
        }

        public void Update(int id, string? name = null)
        {
            var cat = _repo.GetCat(id);
            if (cat == null) throw new Exception("Cat not found");
            if (name != null) cat.Name = name;
        }

        public Cat? Get(int id) => _repo.GetCat(id);
        public List<Cat> GetAll() => _repo.GetAllCats();
        public void Del(int id) => _repo.DelCat(id);
    }

    public class OpFacade
    {
        private readonly IRepo _repo;
        private readonly IFact _fact;

        public OpFacade(IRepo repo, IFact fact)
        {
            _repo = repo; _fact = fact;
        }

        public Op Create(int id, OpType type, int accId, decimal amt, DateTime dt, int catId, string? desc = null)
        {
            var op = _fact.CreateOp(id, type, accId, amt, dt, catId, desc);
            _repo.AddOp(op);

            var acc = _repo.GetAcc(accId);
            if (acc != null)
                acc.Bal += (type == OpType.Inc ? amt : -amt);

            return op;
        }

        public Op? Get(int id) => _repo.GetOp(id);
        public List<Op> GetAll() => _repo.GetAllOps();
        public void Del(int id) => _repo.DelOp(id);
    }

    public class AnalFacade
    {
        private readonly IRepo _repo;

        public AnalFacade(IRepo repo) => _repo = repo;

        public decimal CalcDiff(DateTime from, DateTime to)
        {
            var ops = _repo.GetAllOps().Where(o => o.Dt >= from && o.Dt <= to);
            var inc = ops.Where(o => o.Type == OpType.Inc).Sum(o => o.Amt);
            var exp = ops.Where(o => o.Type == OpType.Exp).Sum(o => o.Amt);
            return inc - exp;
        }

        public Dictionary<string, decimal> GrpByCat(OpType type)
        {
            var ops = _repo.GetAllOps().Where(o => o.Type == type);
            var result = new Dictionary<string, decimal>();

            foreach (var op in ops)
            {
                var cat = _repo.GetCat(op.CatId);
                if (cat != null)
                {
                    if (!result.ContainsKey(cat.Name)) result[cat.Name] = 0;
                    result[cat.Name] += op.Amt;
                }
            }
            return result;
        }

        public void RecalcBal()
        {
            foreach (var acc in _repo.GetAllAccs())
            {
                var ops = _repo.GetAllOps().Where(o => o.AccId == acc.Id);
                decimal bal = 0;
                foreach (var op in ops)
                    bal += (op.Type == OpType.Inc ? op.Amt : -op.Amt);
                acc.Bal = bal;
            }
        }
    }
}