using System.Windows;
using BankApp;

namespace BankWpf
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var exporter = new DataExporter("content.txt");
            var account = new BankAccount(1000.0);
            account.AddInterest(10);
            exporter.Export(account.GetBalance().ToString());

            var importer = new DataImporter("content.txt");
            importer.Import(out string line);
            BalanceTextBlock.Text = line + " руб.";
        }
    }
}