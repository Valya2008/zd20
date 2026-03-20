using System;
using System.Windows.Forms;
using zd20;

namespace zd20
{
    public partial class Form1 : Form
    {
        BankAccount myAccount;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAccountNumber.Text))
            {
                MessageBox.Show("Введите номер счета!");
                return;
            }

            myAccount = new BankAccount();
            myAccount.accountNumber = txtAccountNumber.Text;

            lblHistory.Text = $"Счет {myAccount.accountNumber} открыт. Баланс: {myAccount.balance}\n";
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            if (myAccount == null) { MessageBox.Show("Сначала создайте счет!"); return; }

            if (double.TryParse(txtAmount.Text, out double amount))
            {
                string message = myAccount.Deposit(amount);
                lblHistory.Text += message + "\n";
            }
            else
            {
                MessageBox.Show("Введите корректную сумму!");
            }
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            if (myAccount == null) { MessageBox.Show("Сначала создайте счет!"); return; }

            if (double.TryParse(txtAmount.Text, out double amount))
            {
                string message = myAccount.Withdraw(amount);
                lblHistory.Text += message + "\n";
            }
            else
            {
                MessageBox.Show("Введите корректную сумму!");
            }
        }
    }
}