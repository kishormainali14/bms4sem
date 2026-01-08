namespace BMS
{
    public partial class home : Form
    {
        public home()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Customer_Click(object sender, EventArgs e)
        {
            CustomerForm customerForm = new CustomerForm();
            customerForm.Show();
        }

        private void home_Load(object sender, EventArgs e)
        {

        }
        private void btnManageUsers_Click(object sender, EventArgs e)
        {
            using (var f = new UserManagementForm())
            {
                f.ShowDialog();   // modal; home stays open in background
            }
        }

        private void btnManageUsers_Click_1(object sender, EventArgs e)
        {
            adduser a = new adduser();
            a.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            dashboaed db = new dashboaed();
            db.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Accounts at = new Accounts();
            at.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Transaction tr = new Transaction();
            tr.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Loan lr = new Loan();
            lr.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Employee en = new Employee();
            en.Show();

        }

        private void userAdd_click(object sender, EventArgs e)
        {
            adduser en = new adduser();
            en.Show();

        }

        private void logout_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
        }

        private void timer6_Tick(object sender, EventArgs e)
        {

        }

        private void timer3_Tick(object sender, EventArgs e)
        {

        }
    }
}
