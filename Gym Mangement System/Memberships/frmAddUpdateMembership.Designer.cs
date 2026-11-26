namespace Gym_Management_System.Memberships
{
    partial class frmAddUpdateMembership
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
            this.components = new System.ComponentModel.Container();
            this.tcMembership = new System.Windows.Forms.TabControl();
            this.tpPersonInfo = new System.Windows.Forms.TabPage();
            this.btnNextMemership = new System.Windows.Forms.Button();
            this.ctrlPersonCardWithFilter1 = new Gym_Management_System.Members.ctrlPersonCardWithFilter();
            this.tpMembershipInfo = new System.Windows.Forms.TabPage();
            this.btnBackToPersonInfo = new System.Windows.Forms.Button();
            this.btnNextPayment = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chkIsActive = new System.Windows.Forms.CheckBox();
            this.txtDiscount = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.lblExpirationDate = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.lblMemberID = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblMembershipID = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblPlanID = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblPlanName = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lblIsActive = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.gbFilter = new System.Windows.Forms.GroupBox();
            this.cbPlans = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tpPayment = new System.Windows.Forms.TabPage();
            this.btnBackToMembership = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.cbPaymentMethods = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.tcMembership.SuspendLayout();
            this.tpPersonInfo.SuspendLayout();
            this.tpMembershipInfo.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.gbFilter.SuspendLayout();
            this.tpPayment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // tcMembership
            // 
            this.tcMembership.Controls.Add(this.tpPersonInfo);
            this.tcMembership.Controls.Add(this.tpMembershipInfo);
            this.tcMembership.Controls.Add(this.tpPayment);
            this.tcMembership.Location = new System.Drawing.Point(12, 52);
            this.tcMembership.Name = "tcMembership";
            this.tcMembership.SelectedIndex = 0;
            this.tcMembership.Size = new System.Drawing.Size(928, 462);
            this.tcMembership.TabIndex = 1;
            // 
            // tpPersonInfo
            // 
            this.tpPersonInfo.BackColor = System.Drawing.Color.White;
            this.tpPersonInfo.Controls.Add(this.btnNextMemership);
            this.tpPersonInfo.Controls.Add(this.ctrlPersonCardWithFilter1);
            this.tpPersonInfo.Location = new System.Drawing.Point(4, 34);
            this.tpPersonInfo.Name = "tpPersonInfo";
            this.tpPersonInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tpPersonInfo.Size = new System.Drawing.Size(920, 424);
            this.tpPersonInfo.TabIndex = 0;
            this.tpPersonInfo.Text = "Person Info";
            // 
            // btnNextMemership
            // 
            this.btnNextMemership.Image = global::Gym_Management_System.Properties.Resources.Next_32;
            this.btnNextMemership.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnNextMemership.Location = new System.Drawing.Point(780, 373);
            this.btnNextMemership.Name = "btnNextMemership";
            this.btnNextMemership.Size = new System.Drawing.Size(121, 42);
            this.btnNextMemership.TabIndex = 2;
            this.btnNextMemership.Text = "Next";
            this.btnNextMemership.UseVisualStyleBackColor = true;
            this.btnNextMemership.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // ctrlPersonCardWithFilter1
            // 
            this.ctrlPersonCardWithFilter1.BackColor = System.Drawing.Color.White;
            this.ctrlPersonCardWithFilter1.FilterEnabled = true;
            this.ctrlPersonCardWithFilter1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ctrlPersonCardWithFilter1.Location = new System.Drawing.Point(7, 8);
            this.ctrlPersonCardWithFilter1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ctrlPersonCardWithFilter1.Name = "ctrlPersonCardWithFilter1";
            this.ctrlPersonCardWithFilter1.Size = new System.Drawing.Size(911, 357);
            this.ctrlPersonCardWithFilter1.TabIndex = 0;
            // 
            // tpMembershipInfo
            // 
            this.tpMembershipInfo.BackColor = System.Drawing.Color.White;
            this.tpMembershipInfo.Controls.Add(this.btnBackToPersonInfo);
            this.tpMembershipInfo.Controls.Add(this.btnNextPayment);
            this.tpMembershipInfo.Controls.Add(this.groupBox2);
            this.tpMembershipInfo.Controls.Add(this.groupBox1);
            this.tpMembershipInfo.Controls.Add(this.gbFilter);
            this.tpMembershipInfo.Location = new System.Drawing.Point(4, 34);
            this.tpMembershipInfo.Name = "tpMembershipInfo";
            this.tpMembershipInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tpMembershipInfo.Size = new System.Drawing.Size(920, 424);
            this.tpMembershipInfo.TabIndex = 1;
            this.tpMembershipInfo.Text = "Membership Info";
            // 
            // btnBackToPersonInfo
            // 
            this.btnBackToPersonInfo.Image = global::Gym_Management_System.Properties.Resources.Prev_32;
            this.btnBackToPersonInfo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBackToPersonInfo.Location = new System.Drawing.Point(3, 376);
            this.btnBackToPersonInfo.Name = "btnBackToPersonInfo";
            this.btnBackToPersonInfo.Size = new System.Drawing.Size(128, 42);
            this.btnBackToPersonInfo.TabIndex = 130;
            this.btnBackToPersonInfo.Text = "Back";
            this.btnBackToPersonInfo.UseVisualStyleBackColor = true;
            this.btnBackToPersonInfo.Click += new System.EventHandler(this.btnBackToPersonInfo_Click);
            // 
            // btnNextPayment
            // 
            this.btnNextPayment.Image = global::Gym_Management_System.Properties.Resources.Next_32;
            this.btnNextPayment.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnNextPayment.Location = new System.Drawing.Point(789, 379);
            this.btnNextPayment.Name = "btnNextPayment";
            this.btnNextPayment.Size = new System.Drawing.Size(128, 42);
            this.btnNextPayment.TabIndex = 129;
            this.btnNextPayment.Text = "Next";
            this.btnNextPayment.UseVisualStyleBackColor = true;
            this.btnNextPayment.Click += new System.EventHandler(this.btnNextPayment_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.chkIsActive);
            this.groupBox2.Controls.Add(this.txtDiscount);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.lblExpirationDate);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.dtpStartDate);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.lblMemberID);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.lblMembershipID);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.ForeColor = System.Drawing.Color.Red;
            this.groupBox2.Location = new System.Drawing.Point(6, 186);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(830, 152);
            this.groupBox2.TabIndex = 128;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Membership Information";
            // 
            // chkIsActive
            // 
            this.chkIsActive.AutoSize = true;
            this.chkIsActive.ForeColor = System.Drawing.Color.Black;
            this.chkIsActive.Location = new System.Drawing.Point(339, 105);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Size = new System.Drawing.Size(108, 29);
            this.chkIsActive.TabIndex = 25;
            this.chkIsActive.Text = "Is Active";
            this.chkIsActive.UseVisualStyleBackColor = true;
            // 
            // txtDiscount
            // 
            this.txtDiscount.Location = new System.Drawing.Point(439, 63);
            this.txtDiscount.Name = "txtDiscount";
            this.txtDiscount.Size = new System.Drawing.Size(114, 30);
            this.txtDiscount.TabIndex = 19;
            this.txtDiscount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDiscount_KeyPress);
            this.txtDiscount.Validating += new System.ComponentModel.CancelEventHandler(this.txtDiscount_Validating);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.Black;
            this.label13.Location = new System.Drawing.Point(334, 65);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(99, 25);
            this.label13.TabIndex = 18;
            this.label13.Text = "Discount :";
            // 
            // lblExpirationDate
            // 
            this.lblExpirationDate.AutoSize = true;
            this.lblExpirationDate.ForeColor = System.Drawing.Color.Black;
            this.lblExpirationDate.Location = new System.Drawing.Point(167, 105);
            this.lblExpirationDate.Name = "lblExpirationDate";
            this.lblExpirationDate.Size = new System.Drawing.Size(34, 25);
            this.lblExpirationDate.TabIndex = 17;
            this.lblExpirationDate.Text = "??";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(7, 105);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(155, 25);
            this.label6.TabIndex = 16;
            this.label6.Text = "Expiration Date :";
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.CustomFormat = "dd/dd/yy";
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new System.Drawing.Point(135, 62);
            this.dtpStartDate.MaxDate = new System.DateTime(2039, 12, 31, 0, 0, 0, 0);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(148, 30);
            this.dtpStartDate.TabIndex = 15;
            this.dtpStartDate.Value = new System.DateTime(2026, 11, 22, 0, 0, 0, 0);
            this.dtpStartDate.ValueChanged += new System.EventHandler(this.dtpStartDate_ValueChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(6, 62);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(110, 25);
            this.label9.TabIndex = 14;
            this.label9.Text = "Start Date :";
            // 
            // lblMemberID
            // 
            this.lblMemberID.AutoSize = true;
            this.lblMemberID.ForeColor = System.Drawing.Color.Black;
            this.lblMemberID.Location = new System.Drawing.Point(459, 26);
            this.lblMemberID.Name = "lblMemberID";
            this.lblMemberID.Size = new System.Drawing.Size(23, 25);
            this.lblMemberID.TabIndex = 13;
            this.lblMemberID.Text = "?";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(334, 26);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(119, 25);
            this.label8.TabIndex = 12;
            this.label8.Text = "Member ID :";
            // 
            // lblMembershipID
            // 
            this.lblMembershipID.AutoSize = true;
            this.lblMembershipID.ForeColor = System.Drawing.Color.Black;
            this.lblMembershipID.Location = new System.Drawing.Point(179, 26);
            this.lblMembershipID.Name = "lblMembershipID";
            this.lblMembershipID.Size = new System.Drawing.Size(23, 25);
            this.lblMembershipID.TabIndex = 11;
            this.lblMembershipID.Text = "?";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(6, 26);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(155, 25);
            this.label3.TabIndex = 8;
            this.label3.Text = "Membership ID :";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblDescription);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.lblPlanID);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.lblPrice);
            this.groupBox1.Controls.Add(this.lblPlanName);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.lblIsActive);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.ForeColor = System.Drawing.Color.Red;
            this.groupBox1.Location = new System.Drawing.Point(6, 76);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(683, 104);
            this.groupBox1.TabIndex = 127;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Plan Details :";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.ForeColor = System.Drawing.Color.Black;
            this.lblDescription.Location = new System.Drawing.Point(284, 51);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(23, 25);
            this.lblDescription.TabIndex = 10;
            this.lblDescription.Text = "?";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(158, 51);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(120, 25);
            this.label4.TabIndex = 9;
            this.label4.Text = "Description :";
            // 
            // lblPlanID
            // 
            this.lblPlanID.AutoSize = true;
            this.lblPlanID.ForeColor = System.Drawing.Color.Black;
            this.lblPlanID.Location = new System.Drawing.Point(99, 26);
            this.lblPlanID.Name = "lblPlanID";
            this.lblPlanID.Size = new System.Drawing.Size(23, 25);
            this.lblPlanID.TabIndex = 8;
            this.lblPlanID.Text = "?";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(7, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 25);
            this.label2.TabIndex = 7;
            this.label2.Text = "Plan ID :";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.ForeColor = System.Drawing.Color.Black;
            this.lblPrice.Location = new System.Drawing.Point(80, 51);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(23, 25);
            this.lblPrice.TabIndex = 8;
            this.lblPrice.Text = "?";
            // 
            // lblPlanName
            // 
            this.lblPlanName.AutoSize = true;
            this.lblPlanName.ForeColor = System.Drawing.Color.Black;
            this.lblPlanName.Location = new System.Drawing.Point(283, 26);
            this.lblPlanName.Name = "lblPlanName";
            this.lblPlanName.Size = new System.Drawing.Size(23, 25);
            this.lblPlanName.TabIndex = 6;
            this.lblPlanName.Text = "?";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(7, 51);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(67, 25);
            this.label7.TabIndex = 7;
            this.label7.Text = "Price :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(158, 26);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(119, 25);
            this.label11.TabIndex = 5;
            this.label11.Text = "Plan Name :";
            // 
            // lblIsActive
            // 
            this.lblIsActive.AutoSize = true;
            this.lblIsActive.ForeColor = System.Drawing.Color.Black;
            this.lblIsActive.Location = new System.Drawing.Point(539, 26);
            this.lblIsActive.Name = "lblIsActive";
            this.lblIsActive.Size = new System.Drawing.Size(23, 25);
            this.lblIsActive.TabIndex = 6;
            this.lblIsActive.Text = "?";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(420, 26);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(97, 25);
            this.label5.TabIndex = 5;
            this.label5.Text = "Is Active :";
            // 
            // gbFilter
            // 
            this.gbFilter.Controls.Add(this.cbPlans);
            this.gbFilter.Controls.Add(this.label1);
            this.gbFilter.ForeColor = System.Drawing.Color.Red;
            this.gbFilter.Location = new System.Drawing.Point(6, 6);
            this.gbFilter.Name = "gbFilter";
            this.gbFilter.Size = new System.Drawing.Size(510, 64);
            this.gbFilter.TabIndex = 0;
            this.gbFilter.TabStop = false;
            this.gbFilter.Text = "Filter";
            // 
            // cbPlans
            // 
            this.cbPlans.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPlans.FormattingEnabled = true;
            this.cbPlans.Location = new System.Drawing.Point(210, 23);
            this.cbPlans.Name = "cbPlans";
            this.cbPlans.Size = new System.Drawing.Size(249, 33);
            this.cbPlans.TabIndex = 2;
            this.cbPlans.SelectedIndexChanged += new System.EventHandler(this.cbPlans_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(87, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "Select Plan : ";
            // 
            // tpPayment
            // 
            this.tpPayment.Controls.Add(this.btnBackToMembership);
            this.tpPayment.Controls.Add(this.label10);
            this.tpPayment.Controls.Add(this.cbPaymentMethods);
            this.tpPayment.Controls.Add(this.label15);
            this.tpPayment.Controls.Add(this.label16);
            this.tpPayment.Controls.Add(this.txtAmount);
            this.tpPayment.Controls.Add(this.lblTotal);
            this.tpPayment.Controls.Add(this.label17);
            this.tpPayment.Location = new System.Drawing.Point(4, 34);
            this.tpPayment.Name = "tpPayment";
            this.tpPayment.Size = new System.Drawing.Size(920, 424);
            this.tpPayment.TabIndex = 2;
            this.tpPayment.Text = "Payment";
            this.tpPayment.UseVisualStyleBackColor = true;
            // 
            // btnBackToMembership
            // 
            this.btnBackToMembership.Image = global::Gym_Management_System.Properties.Resources.Prev_32;
            this.btnBackToMembership.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBackToMembership.Location = new System.Drawing.Point(8, 379);
            this.btnBackToMembership.Name = "btnBackToMembership";
            this.btnBackToMembership.Size = new System.Drawing.Size(128, 42);
            this.btnBackToMembership.TabIndex = 131;
            this.btnBackToMembership.Text = "Back";
            this.btnBackToMembership.UseVisualStyleBackColor = true;
            this.btnBackToMembership.Click += new System.EventHandler(this.btnBackToMembership_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label10.Location = new System.Drawing.Point(346, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(183, 42);
            this.label10.TabIndex = 17;
            this.label10.Text = "Payment ";
            // 
            // cbPaymentMethods
            // 
            this.cbPaymentMethods.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPaymentMethods.FormattingEnabled = true;
            this.cbPaymentMethods.Items.AddRange(new object[] {
            "Cash",
            "Card"});
            this.cbPaymentMethods.Location = new System.Drawing.Point(115, 140);
            this.cbPaymentMethods.Name = "cbPaymentMethods";
            this.cbPaymentMethods.Size = new System.Drawing.Size(121, 33);
            this.cbPaymentMethods.TabIndex = 14;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(3, 143);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(94, 25);
            this.label15.TabIndex = 13;
            this.label15.Text = "Method : ";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(366, 70);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(145, 25);
            this.label16.TabIndex = 12;
            this.label16.Text = "Total Amount : ";
            // 
            // txtAmount
            // 
            this.txtAmount.Location = new System.Drawing.Point(531, 65);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(197, 30);
            this.txtAmount.TabIndex = 11;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(154, 68);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(23, 25);
            this.lblTotal.TabIndex = 10;
            this.lblTotal.Text = "?";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(3, 68);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(121, 25);
            this.label17.TabIndex = 9;
            this.label17.Text = "Total Price : ";
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblTitle.Location = new System.Drawing.Point(224, -4);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(489, 53);
            this.lblTitle.TabIndex = 111;
            this.lblTitle.Text = "Add New Membership";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClose.Image = global::Gym_Management_System.Properties.Resources.Close_32;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(671, 522);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(126, 37);
            this.btnClose.TabIndex = 126;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Enabled = false;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Image = global::Gym_Management_System.Properties.Resources.Save_32;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(805, 522);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(126, 37);
            this.btnSave.TabIndex = 125;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // frmAddUpdateMembership
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(944, 573);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.tcMembership);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Black;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmAddUpdateMembership";
            this.Text = "frmAddNewMembership";
            this.Load += new System.EventHandler(this.frmAddUpdateMembership_Load);
            this.tcMembership.ResumeLayout(false);
            this.tpPersonInfo.ResumeLayout(false);
            this.tpMembershipInfo.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.gbFilter.ResumeLayout(false);
            this.gbFilter.PerformLayout();
            this.tpPayment.ResumeLayout(false);
            this.tpPayment.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Members.ctrlPersonCardWithFilter ctrlPersonCardWithFilter1;
        private System.Windows.Forms.TabControl tcMembership;
        private System.Windows.Forms.TabPage tpPersonInfo;
        private System.Windows.Forms.TabPage tpMembershipInfo;
        private System.Windows.Forms.Button btnNextMemership;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.GroupBox gbFilter;
        private System.Windows.Forms.ComboBox cbPlans;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblIsActive;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblPlanID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblPlanName;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblMemberID;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblMembershipID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblExpirationDate;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtDiscount;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button btnNextPayment;
        private System.Windows.Forms.TabPage tpPayment;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cbPaymentMethods;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.CheckBox chkIsActive;
        private System.Windows.Forms.Button btnBackToPersonInfo;
        private System.Windows.Forms.Button btnBackToMembership;
    }
}