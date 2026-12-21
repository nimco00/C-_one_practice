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

namespace Home_asigment
{
    public partial class Form1 : Form
    {
        
        public Form1()
        {
            InitializeComponent();
        }
        string constring = "Data Source=HP\\SQLEXPRESS;" +
                         "Initial Catalog=SCHOOLDB;;" +
                         "Integrated Security=True;";

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
       
        private void btnAdd_Click(object sender, EventArgs e)
        {
            SqlConnection cnn = new SqlConnection(constring);

            cnn.Open();

            string query = "INSERT INTO students (fullname, dada, telephone) " +
                           "VALUES (@fullname, @dada, @telephone)";

            SqlCommand cmd = new SqlCommand(query, cnn);

            cmd.Parameters.AddWithValue("@fullname", txtFullName.Text);
            cmd.Parameters.AddWithValue("@dada", txtage.Text);
            cmd.Parameters.AddWithValue("@telephone", txtphonenumber.Text);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Waa la xareeyay xogtaan");

            cnn.Close();


        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            SqlConnection cnn = new SqlConnection(constring);

            string query = "SELECT * FROM students";

            SqlDataAdapter da = new SqlDataAdapter(query, cnn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }
    }
}
