using System;
using System.IO;

namespace BankApp
{
    public class BankAccount
    {
        private double _balance;

        public BankAccount(double balance) => _balance = balance;

        public double GetBalance() => _balance;

        public void Deposit(double amount)
        {
            if (amount <= 0) throw new ArgumentException("Сумма пополнения должна быть > 0.");
            _balance += amount;
        }

        public void Withdraw(double amount)
        {
            if (amount <= 0) throw new ArgumentException("Сумма снятия должна быть > 0.");
            if (amount > _balance) throw new ArgumentException("Недостаточно средств на счёте.");
            _balance -= amount;
        }

        public void AddInterest(double percent)
        {
            if (percent <= 0) throw new ArgumentException("Процент должен быть > 0.");
            _balance += _balance * percent / 100.0;
        }
    }

    public class DataExporter
    {
        private readonly string _filePath;

        public DataExporter(string filePath) => _filePath = filePath;

        public void Export(string content)
        {
            File.WriteAllText(_filePath, content);
        }
    }

    public class DataImporter
    {
        private readonly string _filePath;

        public DataImporter(string filePath) => _filePath = filePath;

        public void Import(out string line)
        {
            if (!File.Exists(_filePath))
                throw new FileNotFoundException($"Файл не найден: {_filePath}");
            line = File.ReadAllText(_filePath);
        }
    }
}