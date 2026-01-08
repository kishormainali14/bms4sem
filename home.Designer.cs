namespace BMS
{
    partial class home
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(home));
            panel1 = new Panel();
            logout = new Button();
            label1 = new Label();
            panel2 = new Panel();
            addUser = new Button();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            Customer = new Button();
            label3 = new Label();
            label2 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
           /* timer2 = new System.Windows.Forms.Timer(components);
            timer3 = new System.Windows.Forms.Timer(components);
            timer4 = new System.Windows.Forms.Timer(components);
            timer5 = new System.Windows.Forms.Timer(components);
            timer6 = new System.Windows.Forms.Timer(components);
            timer7 = new System.Windows.Forms.Timer(components);
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();*/
            // 
            // panel1
            // 
            panel1.BackColor = Color.Blue;
            panel1.Controls.Add(logout);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(855, 61);
            panel1.TabIndex = 0;
            // 
            // logout
            // 
            logout.AccessibleName = "btnlogout";
            logout.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            logout.BackColor = Color.FromArgb(255, 128, 128);
            logout.Location = new Point(722, 29);
            logout.Name = "logout";
            logout.Size = new Size(130, 29);
            logout.TabIndex = 9;
            logout.Text = "Log Out";
            logout.UseVisualStyleBackColor = false;
            logout.Click += logout_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 0);
            label1.Name = "label1";
            label1.Size = new Size(452, 46);
            label1.TabIndex = 0;
            label1.Text = "Bank  Management System";
            // 
            // panel2
            // 
            panel2.BackColor = Color.IndianRed;
            panel2.Controls.Add(addUser);
            panel2.Controls.Add(button6);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(Customer);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 61);
            panel2.Name = "panel2";
            panel2.Size = new Size(263, 568);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // addUser
            // 
            addUser.Location = new Point(46, 527);
            addUser.Name = "addUser";
            addUser.Size = new Size(176, 29);
            addUser.TabIndex = 8;
            addUser.Text = "User Add";
            addUser.UseVisualStyleBackColor = true;
            addUser.Click += userAdd_click;
            // 
            // button6
            // 
            button6.Location = new Point(46, 474);
            button6.Name = "button6";
            button6.Size = new Size(176, 29);
            button6.TabIndex = 7;
            button6.Text = "Employee";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button5
            // 
            button5.Location = new Point(46, 180);
            button5.Name = "button5";
            button5.Size = new Size(176, 29);
            button5.TabIndex = 6;
            button5.Text = "Dashboard";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.Location = new Point(46, 293);
            button4.Name = "button4";
            button4.Size = new Size(176, 29);
            button4.TabIndex = 5;
            button4.Text = "Account";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Location = new Point(46, 412);
            button3.Name = "button3";
            button3.Size = new Size(176, 29);
            button3.TabIndex = 4;
            button3.Text = "Loan";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Location = new Point(46, 361);
            button2.Name = "button2";
            button2.Size = new Size(176, 29);
            button2.TabIndex = 3;
            button2.Text = "Transaction";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Customer
            // 
            Customer.Location = new Point(46, 234);
            Customer.Name = "Customer";
            Customer.Size = new Size(176, 29);
            Customer.TabIndex = 2;
            Customer.Text = "CustomerForm";
            Customer.UseVisualStyleBackColor = true;
            Customer.Click += Customer_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 80);
            label3.Name = "label3";
            label3.Size = new Size(0, 38);
            label3.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(92, 21);
            label2.Name = "label2";
            label2.Size = new Size(146, 76);
            label2.TabIndex = 0;
            label2.Text = "EverTrust \r\n   Bank";
            label2.Click += label2_Click;
            // 
            // timer3
            // 
           /* timer3.Tick += timer3_Tick;
            // 
            // timer6
            // 
            timer6.Enabled = true;
            timer6.Interval = 5000;
            timer6.Tick += timer6_Tick;
            // 
            // timer7
            // 
            timer7.Enabled = true;
            timer7.Interval = 5000;
            // */
            // home
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Firebrick;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(855, 629);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "home";
            Text = "home";
            WindowState = FormWindowState.Maximized;
            Load += home_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button btnManageUsers;
        private Button button6;
        private Button button5;
        private Button Customer;
        private Button addUser;
        private Button logout;
        private System.Windows.Forms.Timer timer1;
      /*  private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Timer timer3;
        private System.Windows.Forms.Timer timer4;
        private System.Windows.Forms.Timer timer5;
        private System.Windows.Forms.Timer timer6;
        private System.Windows.Forms.Timer timer7;*/
    }
}