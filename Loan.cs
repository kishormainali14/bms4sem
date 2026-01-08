using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Identity.Client;

namespace BMS
{
    public partial class Loan : Form
    {
        public Loan()
        {
            InitializeComponent();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Loan ID is not selected");
                return;
            }
            var loanType = comboBox1.SelectedValue;
            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();
                using System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("update [loans] set loan_id=@loan_id,loan_type=@loan_type,amount=@amount,interest_rate=@interest_rate,loan_date=@loan_date,customer_name=@customer_name where loan_id=@loan_id", con);
                {
                    cnn.Parameters.AddWithValue("@Loan_ID", Convert.ToInt32(textBox1.Text));
                    cnn.Parameters.AddWithValue("@loan_type", loanType);
                    cnn.Parameters.AddWithValue("@Amount", textBox3.Text);
                    cnn.Parameters.AddWithValue("@Interest_Rate", textBox5.Text);
                    cnn.Parameters.AddWithValue("@Loan_Date", dateTimePicker3.Value);
                    cnn.Parameters.AddWithValue("@Customer_name", testCustomerElm.SelectedText);
                    cnn.ExecuteNonQuery();
                    cnn.Clone();
                    MessageBox.Show("Record Update Successfully!");
                }
            }
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }


        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
        private List<string> GetCustomerList()
        {
            List<string> customers = new List<string>();

            var query = "SELECT customer_name FROM customers";

            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                     
                {
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        customers.Add(reader["customer_name"].ToString());
                    }
                }
         
            }

            return customers;
        }

        private void Loan_Load(object sender, EventArgs e)
        {


            comboBox1.Items.Clear();
            comboBox1.Items.Add("Business Loan");
            comboBox1.Items.Add("Home Loan");
            comboBox1.Items.Add("Land Loan");
            comboBox1.Items.Add("Vehicle Loan");
            comboBox1.Items.Add("Agricultural Loan");

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;


            testCustomerElm.Items.Clear();

            testCustomerElm.Items.AddRange(GetCustomerList().ToArray());
            testCustomerElm.DropDownStyle = ComboBoxStyle.DropDownList;


            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();
                using (System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("select * from [loans]", con))
                {
                    System.Data.SqlClient.SqlDataAdapter da = new System.Data.SqlClient.SqlDataAdapter(cnn);
                    DataTable table = new DataTable();
                    da.Fill(table);
                    dataGridView1.DataSource = table;
                }
            }
        }

        private void dateTimePicker3_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker3.CustomFormat = "dd/MM/yyyy";
        }

        private void dateTimePicker3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
            {
                dateTimePicker3.CustomFormat = "";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var cusId = textBox1.Text;
            if (string.IsNullOrEmpty(cusId))
            {
                MessageBox.Show("CustomerForm is not selec ted");
                return;
            }


            using (SqlConnection con = new SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();

                // Check if loan_id exists
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM loans WHERE loan_id = @loan_id", con);
                checkCmd.Parameters.AddWithValue("@loan_id", Convert.ToInt32(textBox1.Text));

                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("Loan ID already exists. Use a different ID or update the record.");
                }
                else
                {
                    var loanType = comboBox1.SelectedItem;
                    SqlCommand insertCmd = new SqlCommand("INSERT INTO loans VALUES(@loan_type,@amount,@interest_rate,@loan_date,@customer_name)", con);
                    
                    insertCmd.Parameters.AddWithValue("@loan_type", loanType);
                    insertCmd.Parameters.AddWithValue("@amount", textBox3.Text);
                    insertCmd.Parameters.AddWithValue("@interest_rate", textBox5.Text);
                    insertCmd.Parameters.AddWithValue("@loan_date", dateTimePicker3.Value);
                    insertCmd.Parameters.AddWithValue("@customer_name", testCustomerElm.SelectedItem);

                    insertCmd.ExecuteNonQuery();
                    MessageBox.Show("Record Saved Successfully!");
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();
                using (System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("select * from [loans]", con))
                {
                    System.Data.SqlClient.SqlDataAdapter da = new System.Data.SqlClient.SqlDataAdapter(cnn);
                    DataTable table = new DataTable();
                    da.Fill(table);
                    dataGridView1.DataSource = table;
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Loan ID is not selected");
                return;
            }
            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();
                using System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("delete loans where  loan_id=@loan_id", con);
                {
                    cnn.Parameters.AddWithValue("@Loan_ID", Convert.ToInt32(textBox1.Text));
                    cnn.ExecuteNonQuery();
                    cnn.Clone();
                    MessageBox.Show("Record Deleted Successfully!");
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            {
                comboBox1.Items.Clear();
                comboBox1.Items.Add("Business Loan");
                comboBox1.Items.Add("Home Loan");
                comboBox1.Items.Add("Land Loan");
                comboBox1.Items.Add("Vehicle Loan");
                comboBox1.Items.Add("Agricultural Loan");

                comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

                // Load DataGridView
                using (SqlConnection con = new SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM loans", con);
                    DataTable table = new DataTable();
                    da.Fill(table);
                    dataGridView1.DataSource = table;
                }
            }
        }

        private void testCustomerElm_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}



 

/*public class CustomerDto
{
    public int Id { get; set; }
    public string Name { get; set; }
}*/