using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BMS
{
    public partial class adduser : Form
    {
        public adduser()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void adduser_Load(object sender, EventArgs e)
        { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var username= textBox1.Text;
            var password= textBox2.Text;
            var confirmPassword= textBox4.Text;

            if(password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match!");
                return;
            }

            var sqlQuery="INSERT INTO Users (Username, Password) VALUES (@Username, @Password)";

            using (System.Data.SqlClient.SqlConnection connection = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                using(var command=new System.Data.SqlClient.SqlCommand(sqlQuery, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Password", password);
                    connection.Open();
                    command.ExecuteNonQuery();
                    connection.Close();
                    MessageBox.Show("User added successfully!");
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

