using System;

namespace FinanceApp.Patterns
{
    // Команда (Behavioral Pattern)
    public interface ICmd
    {
        void Exec();
    }

    public class CreateAccCmd : ICmd
    {
        private readonly AccFacade _fac;
        private readonly int _id;
        private readonly string _name;
        private readonly decimal _bal;

        public CreateAccCmd(AccFacade fac, int id, string name, decimal bal)
        {
            _fac = fac; _id = id; _name = name; _bal = bal;
        }

        public void Exec() => _fac.Create(_id, _name, _bal);
    }

    public class CreateOpCmd : ICmd
    {
        private readonly OpFacade _fac;
        private readonly int _id;
        private readonly Models.OpType _type;
        private readonly int _accId;
        private readonly decimal _amt;
        private readonly DateTime _dt;
        private readonly int _catId;
        private readonly string? _desc;

        public CreateOpCmd(OpFacade fac, int id, Models.OpType type, int accId, decimal amt, DateTime dt, int catId, string? desc = null)
        {
            _fac = fac; _id = id; _type = type; _accId = accId; _amt = amt; _dt = dt; _catId = catId; _desc = desc;
        }

        public void Exec() => _fac.Create(_id, _type, _accId, _amt, _dt, _catId, _desc);
    }

    public class AnalCmd : ICmd
    {
        private readonly AnalFacade _fac;
        private readonly DateTime _from, _to;

        public AnalCmd(AnalFacade fac, DateTime from, DateTime to)
        {
            _fac = fac; _from = from; _to = to;
        }

        public void Exec()
        {
            var diff = _fac.CalcDiff(_from, _to);
            Console.WriteLine($"Diff: {diff}");
        }
    }
}