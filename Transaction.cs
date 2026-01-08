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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BMS
{
    public partial class Transaction : Form
    {
        public Transaction()
        {
            InitializeComponent();
        }

        private void Transaction_Load(object sender, EventArgs e)
        {
            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();
                using (System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("select * from [transaction]", con))
                {
                    System.Data.SqlClient.SqlDataAdapter da = new System.Data.SqlClient.SqlDataAdapter(cnn);
                    DataTable table = new DataTable();
                    da.Fill(table);
                    dataGridView1.DataSource = table;
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker2.CustomFormat = "dd/MM/yyyy";
        }

        private void dateTimePicker2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
            {
                dateTimePicker2.CustomFormat = "";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();
                using (System.Data.SqlClient.SqlCommand checkCmd = new System.Data.SqlClient.SqlCommand("SELECT COUNT(*) FROM [transaction] WHERE TID = @TID", con))
                {
                    checkCmd.Parameters.AddWithValue("@TID", Convert.ToInt32(textBox1.Text));
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("transaction ID already exists. Please use a different ID.");
                        return;
                    }
                }
                using System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("insert into [transaction] values(@tid,@transaction_type,@amount,@transaction_date,@account_id)", con);
                {
                    cnn.Parameters.AddWithValue("@TID", Convert.ToInt32(textBox1.Text));
                    cnn.Parameters.AddWithValue("@Transaction_Type", textBox2.Text);
                    cnn.Parameters.AddWithValue("@Amount", textBox3.Text);
                    cnn.Parameters.AddWithValue("@Transaction_Date", dateTimePicker2.Value);
                    cnn.Parameters.AddWithValue("@Account_id", textBox5.Text);
                    cnn.ExecuteNonQuery();
                    cnn.Clone();
                    MessageBox.Show("Record Saved Successfully!");
                }
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();
                using (System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("select * from [transaction]", con))
                {
                    System.Data.SqlClient.SqlDataAdapter da = new System.Data.SqlClient.SqlDataAdapter(cnn);
                    DataTable table = new DataTable();
                    da.Fill(table);
                    dataGridView1.DataSource = table;
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Validate TID first
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("TID is not selected");
                return;
            }

            int tid = Convert.ToInt32(textBox1.Text);

            using (SqlConnection con = new SqlConnection(
                @"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();

                using (SqlCommand cnn = new SqlCommand(
                    "UPDATE [transaction] SET transaction_type=@transaction_type, amount=@amount, transaction_date=@transaction_date, account_id=@account_id WHERE tid=@tid",
                    con))
                {
                    cnn.Parameters.AddWithValue("@tid", tid);
                    cnn.Parameters.AddWithValue("@transaction_type", textBox2.Text);
                    cnn.Parameters.AddWithValue("@amount", textBox3.Text);
                    cnn.Parameters.AddWithValue("@transaction_date", dateTimePicker2.Value);
                    cnn.Parameters.AddWithValue("@account_id", textBox5.Text);

                    cnn.ExecuteNonQuery();
                    MessageBox.Show("Record updated successfully!");
                }
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("TID is not selected");
                return;
            }

            int tid = Convert.ToInt32(textBox1.Text);
            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();
                using System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("delete [transaction] where tid=@tid", con);
                {
                    cnn.Parameters.AddWithValue("@TID", Convert.ToInt32(textBox1.Text));
                    cnn.ExecuteNonQuery();
                    cnn.Clone();
                    MessageBox.Show("Record deleted Successfully!");
                }
            }
        }
    }
}
