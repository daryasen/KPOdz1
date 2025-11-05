using System;
using FinanceApp.Models;

namespace FinanceApp.Patterns
{
    // Фабрика (Creational Pattern)
    public interface IFact
    {
        BankAcc CreateAcc(int id, string name, decimal bal);
        Cat CreateCat(int id, OpType type, string name);
        Op CreateOp(int id, OpType type, int accId, decimal amt, DateTime dt, int catId, string? desc = null);
    }

    public class DomainFact : IFact
    {
        public BankAcc CreateAcc(int id, string name, decimal bal)
        {
            if (bal < 0) throw new ArgumentException("Bal < 0");
            return new BankAcc(id, name, bal);
        }

        public Cat CreateCat(int id, OpType type, string name)
        {
            if (string.IsNullOrEmpty(name)) throw new ArgumentException("Name empty");
            return new Cat(id, type, name);
        }

        public Op CreateOp(int id, OpType type, int accId, decimal amt, DateTime dt, int catId, string? desc = null)
        {
            if (amt <= 0) throw new ArgumentException("Amt <= 0");
            return new Op(id, type, accId, amt, dt, catId, desc);
        }
    }
}