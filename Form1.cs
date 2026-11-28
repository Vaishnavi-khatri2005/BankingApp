using Microsoft.Data.SqlClient;
namespace BankingApp
{
    public partial class Form1 : Form
    {
        private void TestConnection()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    MessageBox.Show("Database Connected Successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=BankingDB;Integrated Security=True;TrustServerCertificate=True;";
        public Form1()
        {
            InitializeComponent();
            TestConnection();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }


        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = "INSERT INTO Customers (AccountNumber, CustomerName, Balance) VALUES (@AccountNumber, @CustomerName, 0)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@AccountNumber", int.Parse(txtAccount.Text));
                        cmd.Parameters.AddWithValue("@CustomerName", txtName.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Account Created Successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void btnClear_Click(object sender, EventArgs e)
        {

        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {

        }



        private void btnDeposit_Click(object sender, EventArgs e)
        {
            try
            {
                decimal amount = decimal.Parse(txtAmount.Text);

                if (amount <= 0)
                {
                    MessageBox.Show("Enter a positive amount.");
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = "UPDATE Customers SET Balance = Balance + @Amount WHERE AccountNumber = @AccountNumber; " +
                                   "IF @@ROWCOUNT > 0 " +
                                   "INSERT INTO Transactions (AccountNumber, TransactionType, Amount) VALUES (@AccountNumber, 'Deposit', @Amount);";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Amount", amount);
                        cmd.Parameters.AddWithValue("@AccountNumber", int.Parse(txtAccount.Text));

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                            MessageBox.Show("Amount Deposited Successfully!");
                        else
                            MessageBox.Show("Account not found!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = "UPDATE Customers SET Balance = Balance - @Amount WHERE AccountNumber = @AccountNumber AND Balance >= @Amount";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Amount", decimal.Parse(txtAmount.Text));
                        cmd.Parameters.AddWithValue("@AccountNumber", int.Parse(txtAccount.Text));

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                            MessageBox.Show("Withdrawal Successful!");
                        else
                            MessageBox.Show("Account not found or insufficient balance!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void btnBalance_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = "SELECT Balance FROM Customers WHERE AccountNumber = @AccountNumber";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@AccountNumber", int.Parse(txtAccount.Text));

                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            lblBalance.Text = "Current Balance: ₹" + result.ToString();
                        }
                        else
                        {
                            MessageBox.Show("Account not found!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnDeposit_Click_1(object sender, EventArgs e)
        {
            btnDeposit_Click(sender, e);
        }
    }
    
    }
