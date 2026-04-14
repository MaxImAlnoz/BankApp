using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BankApp;

namespace BankTests
{
    [TestClass]
    public class BankAccountTests
    {

        [TestMethod]
        public void Deposit_KorrektnoePopolnenie()
        {
            var acc = new BankAccount(500);
            acc.Deposit(100);
            Assert.AreEqual(600.0, acc.GetBalance());
        }

        [TestMethod]
        public void Deposit_DrobnoeZnachenie()
        {
            var acc = new BankAccount(100);
            acc.Deposit(50.5);
            Assert.AreEqual(150.5, acc.GetBalance());
        }

        [TestMethod]
        public void Deposit_BolshayaSumma()
        {
            var acc = new BankAccount(0);
            acc.Deposit(999999);
            Assert.AreEqual(999999.0, acc.GetBalance());
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Deposit_Nol_VyzyvaetOshibku()
        {
            var acc = new BankAccount(500);
            acc.Deposit(0);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Deposit_Otricatelnoe_VyzyvaetOshibku()
        {
            var acc = new BankAccount(500);
            acc.Deposit(-100);
        }


        [TestMethod]
        public void Withdraw_KorrektnoeSnyatie()
        {
            var acc = new BankAccount(500);
            acc.Withdraw(200);
            Assert.AreEqual(300.0, acc.GetBalance());
        }

        [TestMethod]
        public void Withdraw_DrobnoeZnachenie()
        {
            var acc = new BankAccount(100);
            acc.Withdraw(33.5);
            Assert.AreEqual(66.5, acc.GetBalance());
        }

        [TestMethod]
        public void Withdraw_VsySumma()
        {
            var acc = new BankAccount(300);
            acc.Withdraw(300);
            Assert.AreEqual(0.0, acc.GetBalance());
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Withdraw_Nol_VyzyvaetOshibku()
        {
            var acc = new BankAccount(500);
            acc.Withdraw(0);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Withdraw_BolsheChemBalans_VyzyvaetOshibku()
        {
            var acc = new BankAccount(100);
            acc.Withdraw(500);
        }

        [TestMethod]
        public void AddInterest_KorrektnoeNachislenie()
        {
            var acc = new BankAccount(1000);
            acc.AddInterest(10);
            Assert.AreEqual(1100.0, acc.GetBalance());
        }

        [TestMethod]
        public void AddInterest_BolshoyProcent()
        {
            var acc = new BankAccount(200);
            acc.AddInterest(50);
            Assert.AreEqual(300.0, acc.GetBalance());
        }

        [TestMethod]
        public void AddInterest_DrobnyyProcent()
        {
            var acc = new BankAccount(1000);
            acc.AddInterest(5.5);
            Assert.AreEqual(1055.0, acc.GetBalance());
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void AddInterest_Nol_VyzyvaetOshibku()
        {
            var acc = new BankAccount(1000);
            acc.AddInterest(0);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void AddInterest_Otricatelnyy_VyzyvaetOshibku()
        {
            var acc = new BankAccount(1000);
            acc.AddInterest(-5);
        }
        

        [TestMethod]
        public void Export_SozdaetFaylSKontentom()
        {
            string path = "content.txt";
            string content = "Баланс: 1500.0";

            new DataExporter(path).Export(content);

            Assert.IsTrue(File.Exists(path));
            Assert.AreEqual(content, File.ReadAllText(path));
        }

        [TestMethod]
        public void Import_ChitaetFayl()
        {
            string path = "content.txt";
            string content = "Баланс: 2500.0";
            File.WriteAllText(path, content);

            new DataImporter(path).Import(out string result);

            Assert.AreEqual(content, result);
        }

        [TestMethod]
        public void ExportImport_CelyyCikl()
        {
            string path = "content.txt";
            var account = new BankAccount(1000);
            account.AddInterest(10);
            string original = account.GetBalance().ToString();

            new DataExporter(path).Export(original);
            new DataImporter(path).Import(out string result);

            Assert.AreEqual(original, result);
        }
    }
}