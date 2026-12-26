using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bankk
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //prepare sql connection string
        string connectionString = ("Data Source=HP\\SQLEXPRESS;Initial Catalog=BANKK;Integrated Security=True");

        private void txtAccountName_TextChanged(object sender, EventArgs e)
        {

        }


        private void btnSve_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAccountName.Text))
            {
                MessageBox.Show("Fadlan geli magaca koontada (Account Name).", "Digniin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtDeposit.Text, out decimal deposit) || deposit <= 0)
            {
                MessageBox.Show("Deposit waa inuu ahaadaa tiro ka weyn 0.", "Digniin", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string dateText = txtDateCreated.Text.Trim();
                    string query;
                    SqlCommand cmd;

                    if (string.IsNullOrEmpty(dateText))
                    {
                        query = "INSERT INTO Accounts (FullName, Deposit, DateOfCreateAccount) VALUES (@FullName, @Deposit, GETDATE())";
                        cmd = new SqlCommand(query, con);
                    }
                    else
                    {
                        query = "INSERT INTO Accounts (FullName, Deposit, DateOfCreateAccount) VALUES (@FullName, @Deposit, @DateCreated)";
                        cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@DateCreated", dateText);
                    }

                    cmd.Parameters.AddWithValue("@FullName", txtAccountName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Deposit", deposit);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Xogta si guul ah ayaa loo kaydiyay!", "Guul", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Khalad: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {


            if (!int.TryParse(txtAcountId.Text.Trim(), out int accountId))
            {
                MessageBox.Show("Fadlan guji safka aad rabto inaad Update garayso (ama geli AccountID sax ah).", "Digniin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAccountName.Text))
            {
                MessageBox.Show("Fadlan geli magaca koontada.", "Digniin", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(txtDeposit.Text, out decimal deposit) || deposit <= 0)
            {
                MessageBox.Show("Deposit waa inuu ahaadaa tiro ka weyn 0.", "Digniin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "UPDATE Accounts SET FullName = @FullName, Deposit = @Deposit, DateOfCreateAccount = GETDATE() WHERE AccountID = @AccountID";
                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@AccountID", accountId);
                    cmd.Parameters.AddWithValue("@FullName", txtAccountName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Deposit", deposit);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                        MessageBox.Show("Xogta si guul ah ayaa loo cusboonaysiiyay!", "Guul", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show("AccountID-kaas kuma jiro table-ka Accounts.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Khalad: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtAcountId.Text.Trim(), out int accountId))
            {
                MessageBox.Show("Fadlan guji safka aad rabto inaad tirtirto (ama geli AccountID sax ah).", "Digniin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "DELETE FROM Accounts WHERE AccountID = @AccountID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@AccountID", accountId);

                    int results = cmd.ExecuteNonQuery();

                    if (results > 0)
                        MessageBox.Show("Waa la tirtiray!", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show("AccountID-kaas kuma jiro table-ka Accounts.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Khalad: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            txtAcountId.Clear();
            txtAccountName.Clear();
            txtDateCreated.Clear();
            txtDeposit.Clear();
           

        }

        private void btnTotalCount_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT COUNT(*) FROM Accounts";
                    SqlCommand cmd = new SqlCommand(query, con);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    // Ku beddel lblTotalAccount magaca saxda ah ee Label-ka cawlan
                    lbltotalacount.Text = count.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Khalad: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
            ClearFields();
        }
        private void LoadData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT AccountID, FullName AS 'Account Name', Deposit, DateOfCreateAccount AS 'Date Created' FROM Accounts";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Khalad ayaa dhacay: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ClearFields()
        {
            txtAcountId.Clear();
            txtAccountName.Clear();
            txtDeposit.Clear();
            txtDateCreated.Clear();
            txtAccountName.Focus();
        }

        private void btnRead_Click_1(object sender, EventArgs e)
        {
            try
            {
                //prepare the query
                string query = "SELECT AccountID, FullName, Deposit, DateOfCreateAccountFROM Accounts;";

                //load query result to sqldata adapter
                SqlDataAdapter da = new SqlDataAdapter(query, connectionString);

                //prepare dataset to store results
                DataSet ds = new DataSet();

                //fill data into dataset using fill method
                da.Fill(ds);

                //Display data using data grid view
                dataGridView1.DataSource = ds.Tables[0];

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
