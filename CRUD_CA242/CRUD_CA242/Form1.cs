using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD_CA242
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //c*reate variable to store constring
        string constring = "Data Source=HP\\SQLEXPRESS;" +
                          "Initial Catalog=Universitu;" +
                          "Integrated Security=True;";

        private void btnRead_Click(object sender, EventArgs e)
        {
            try
            {
                // Prepare SQL connection
                SqlConnection cnn = new SqlConnection(constring);
                // Prepare query
                string query = "Select * from Studenti";

                // Load data source to SQL DataAdapter
                SqlDataAdapter da = new SqlDataAdapter(query, cnn);

                // Create DataTable
                //DataTable dt = new DataTable();
                DataSet ds = new DataSet();

                // Fill DataTable
                //fill Dataset Data  Using fill method
                da.Fill(ds);

                // Display data in DataGridView
                dataGridView1.DataSource = ds.Tables[0];
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
            
            }
            
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                // Prepare connection
                SqlConnection cnn = new SqlConnection(constring);

                cnn.Open();

                // Prepare query
                string query = "insert into Studenti VALUES(@stdid, @fullname, @Age, @mobile)";

                // Create object SqlCommand
                SqlCommand cmd = new SqlCommand(query, cnn);

                // Reading data from user to cmd parameter
                cmd.Parameters.AddWithValue("@stdid", txtId.Text);
                cmd.Parameters.AddWithValue("@fullname", txtFullName.Text);
                cmd.Parameters.AddWithValue("@Age", txtAge.Text);
                cmd.Parameters.AddWithValue("@mobile", txtMobile.Text);

                // Run CMD using ExecuteNonQuery method
                cmd.ExecuteNonQuery();

                // Display result message
                MessageBox.Show("Waa la xareeyay xogtaan");

                cnn.Close();
            }
            catch (Exception ex) { 
                MessageBox.Show(ex.Message);
           
            }
         
        }

        private void btnUpdte_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection cnn = new SqlConnection(constring);
                cnn.Open();


                string query = "UPDATE  Studenti set  " +
                       "fullname = @fullname, " +
                        "Age =@Age," +
                         "@mobile= @mobile" +
                        "  where StsID= @StsID";
                SqlCommand cmd = new SqlCommand(query, cnn);

                cmd.Parameters.AddWithValue("@StsID", int.Parse( txtId.Text));
                cmd.Parameters.AddWithValue("@fullname", txtFullName.Text);
                cmd.Parameters.AddWithValue("@Age", double.Parse(txtAge.Text));
                cmd.Parameters.AddWithValue("@mobile", txtMobile.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Waa la cusbooneysiiyay xogtaan");

                cnn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection cnn = new SqlConnection(constring);
                cnn.Open();

                string query = "DELETE FROM Studenti WHERE StsID = @StsID";
                SqlCommand cmd = new SqlCommand(query, cnn);

                cmd.Parameters.AddWithValue("@StsID", txtId.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Waa la tirtiray xogtaan");

                cnn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}


























































