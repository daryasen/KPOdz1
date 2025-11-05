using System;
using System.Collections.Generic;

namespace FinanceApp.Models
{
    // Доменные модели
    public enum OpType { Inc, Exp }

    public class BankAcc
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Bal { get; set; }

        public BankAcc(int id, string name, decimal bal)
        {
            Id = id; Name = name; Bal = bal;
        }
    }

    public class Cat
    {
        public int Id { get; set; }
        public OpType Type { get; set; }
        public string Name { get; set; }

        public Cat(int id, OpType type, string name)
        {
            Id = id; Type = type; Name = name;
        }
    }

    public class Op
    {
        public int Id { get; set; }
        public OpType Type { get; set; }
        public int AccId { get; set; }
        public decimal Amt { get; set; }
        public DateTime Dt { get; set; }
        public string? Desc { get; set; }
        public int CatId { get; set; }

        public Op(int id, OpType type, int accId, decimal amt, DateTime dt, int catId, string? desc = null)
        {
            Id = id; Type = type; AccId = accId; Amt = amt; Dt = dt; CatId = catId; Desc = desc;
        }
    }
}