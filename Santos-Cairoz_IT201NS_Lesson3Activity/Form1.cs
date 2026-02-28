using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Santos_Cairoz_IT201NS_Lesson3Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();
            cbxprograms.Items.Add("BS Information Technology");
            cbxprograms.Items.Add("BS Computer Engineering");
            cbxprograms.Items.Add("BS Electrical Engineering"); 
            cbxprograms.Items.Add("BS Computer Science");
            cbxprograms.Items.Add("BS Mechanical Engineering");
            cbxprograms.Items.Add("BS Industrial Engineering");
            cbxmode.SelectedIndex = 0;

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label35_Click(object sender, EventArgs e)
        {

        }

        private void label26_Click(object sender, EventArgs e)
        {

        }

        private void label28_Click(object sender, EventArgs e)
        {

        }

        private void label27_Click(object sender, EventArgs e)
        {

        }

        private void label31_Click(object sender, EventArgs e)
        {

        }

        private void label39_Click(object sender, EventArgs e)
        {

        }

        private void textBox34_TextChanged(object sender, EventArgs e)
        {
            int lec, lab;
            int.TryParse(tbxLecU2.Text, out lec);
            int.TryParse(tbxLabU2.Text, out lab);
            txtcred2.Text = (lec + lab).ToString();
        }

        private void textBox35_TextChanged(object sender, EventArgs e)
        {
            int lec, lab;
            int.TryParse(tbxLecU6.Text, out lec);
            int.TryParse(tbxLabU6.Text, out lab);
            txtcred6.Text = (lec + lab).ToString();
        }

        private void textBox36_TextChanged(object sender, EventArgs e)
        {
            int lec, lab;
            int.TryParse(tbxLecU5.Text, out lec);
            int.TryParse(tbxLabU5.Text, out lab);
            txtcred5.Text = (lec + lab).ToString();
        }

        private void textBox37_TextChanged(object sender, EventArgs e)
        {
            int lec, lab;
            int.TryParse(tbxLecU4.Text, out lec);
            int.TryParse(tbxLabU4.Text, out lab);
            txtcred4.Text = (lec + lab).ToString();
        }

        private void textBox38_TextChanged(object sender, EventArgs e)
        {
            int lec, lab;
            int.TryParse(tbxLecU3.Text, out lec);
            int.TryParse(tbxLabU3.Text, out lab);
            txtcred3.Text = (lec + lab).ToString();
        }

        private void textBox39_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox40_TextChanged(object sender, EventArgs e)
        {
            int lec, lab;
            int.TryParse(tbxLecU1.Text, out lec);
            int.TryParse(tbxLabU1.Text, out lab);
            txtcred1.Text = (lec + lab).ToString();
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox48_TextChanged(object sender, EventArgs e)
        {
            int lec,lab;
            int.TryParse(tbxLecU1.Text, out lec);
            int.TryParse(tbxLabU1.Text, out lab);
            txtcred1.Text = (lec + lab).ToString();
        }

        private void tbxLecU3_TextChanged(object sender, EventArgs e)
        {
            int lec, lab;
            int.TryParse(tbxLecU3.Text, out lec);
            int.TryParse(tbxLabU3.Text, out lab);
            txtcred3.Text = (lec + lab).ToString();
        }

        private void tbxLecU2_TextChanged(object sender, EventArgs e)
        {
            int lec, lab;
            int.TryParse(tbxLecU2.Text, out lec);
            int.TryParse(tbxLabU2.Text, out lab);
            txtcred2.Text = (lec + lab).ToString();
        }

        private void TotalCreditUnitTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbxLecU4_TextChanged(object sender, EventArgs e)
        {
            int lec, lab;
            int.TryParse(tbxLecU4.Text, out lec);
            int.TryParse(tbxLabU4.Text, out lab);
            txtcred4.Text = (lec + lab).ToString();
        }

        private void tbxLecU5_TextChanged(object sender, EventArgs e)
        {
            int lec, lab;
            int.TryParse(tbxLecU5.Text, out lec);
            int.TryParse(tbxLabU5.Text, out lab);
            txtcred5.Text = (lec + lab).ToString();
        }

        private void tbxLecU6_TextChanged(object sender, EventArgs e)
        {
            int lec, lab;
            int.TryParse(tbxLecU6.Text, out lec);
            int.TryParse(tbxLabU6.Text, out lab);
            txtcred6.Text = (lec + lab).ToString();
        }

        private void tbxLecU7_TextChanged(object sender, EventArgs e)
        {
            int lec, lab;
            int.TryParse(tbxLecU7.Text, out lec);
            int.TryParse(tbxLabU7.Text, out lab);
            txtcred7.Text = (lec + lab).ToString();
        }

        private void tbxLabU7_textchanged(object sender, EventArgs e)
        {
            int lec, lab;
            int.TryParse(tbxLecU7.Text, out lec);
            int.TryParse(tbxLabU7.Text, out lab);
            txtcred7.Text = (lec + lab).ToString();
        }

        private void TotalCreditUnitTextBox_MouseClick(object sender, MouseEventArgs e)
        {
            
        }

        private void TotalCreditUnitTextBox_MouseClick(object sender, KeyPressEventArgs e)
        {
            
        }

        private void TotalCredits()
        {
            int cred1, cred2, cred3, cred4, cred5, cred6, cred7;
            int.TryParse(txtcred1.Text, out cred1);
            int.TryParse(txtcred2.Text, out cred2);
            int.TryParse(txtcred3.Text, out cred3);
            int.TryParse(txtcred4.Text, out cred4);
            int.TryParse(txtcred5.Text, out cred5);
            int.TryParse(txtcred6.Text, out cred6);
            int.TryParse(txtcred7.Text, out cred7);

            TotalCreditUnitTextBox.Text = (cred1 + cred2 + cred3 + cred4 + cred5 + cred6 + cred7).ToString();
        }

        
        private void txtcred1_TextChanged(object sender, EventArgs e)
        {
            TotalCredits();
        }

        private void txtcred2_TextChanged(object sender, EventArgs e)
        {
            TotalCredits();
        }

        private void txtcred3_TextChanged(object sender, EventArgs e)
        {
            TotalCredits();
        }

        private void txtcred4_TextChanged(object sender, EventArgs e)
        {
            TotalCredits();
        }

        private void txtcred5_TextChanged(object sender, EventArgs e)
        {
            TotalCredits();
        }

        private void txtcred6_TextChanged(object sender, EventArgs e)
        {
            TotalCredits();
        }

        private void txtcred7_TextChanged(object sender, EventArgs e)
        {
            TotalCredits();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            tbxstudn.Text = "";
            tbxstudno.Text = "";
            cbxmode.SelectedIndex = -1;
            cbxyr.SelectedIndex = -1;
            cbxscholar.SelectedIndex = -1;
            cbxprograms.SelectedIndex = -1;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach(Control control in gbxSchedule.Controls)
            {
                if (control is TextBox)
                {
                    control.Text = "";
                }
            TotalCreditUnitTextBox.Text = "";
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            tbxsapfee.Text = 2000.ToString();
            tbxexambookletfee.Text = 450.ToString();
            tbxciscolabfee.Text = 4500.ToString();

            int lec1,lec2, lec3, lec4, lec5, lec6, lec7,
                lab1, lab2, lab3, lab4, lab5, lab6, lab7;

            double comlabfee = 2500;
            double lecfee = 1500;

            double totalothfee, totaltuition, totalcomlabfee;

            int.TryParse(tbxLecU1.Text, out lec1); int.TryParse(tbxLecU2.Text, out lec2); int.TryParse(tbxLecU3.Text, out lec3); int.TryParse(tbxLecU4.Text, out lec4); int.TryParse(tbxLecU5.Text, out lec5); int.TryParse(tbxLecU6.Text, out lec6); int.TryParse(tbxLecU7.Text, out lec7);

            int.TryParse(tbxLabU1.Text, out lab1); int.TryParse(tbxLabU2.Text, out lab2); int.TryParse(tbxLabU3.Text, out lab3); int.TryParse(tbxLabU4.Text, out lab4); int.TryParse(tbxLabU5.Text, out lab5); int.TryParse(tbxLabU6.Text, out lab6); int.TryParse(tbxLabU7.Text, out lab7);

            totaltuition = (lec1 + lec2 + lec3 + lec4 + lec5 + lec6 + lec7) * lecfee;
            totalcomlabfee = (lab1 + lab2 + lab3 + lab4 + lab5 + lab6 + lab7) * comlabfee;

            tbxtuitionfee.Text = totaltuition.ToString();
            tbxcomlabfee.Text = totalcomlabfee.ToString();

            // misc fee calculations
            totalothfee = double.Parse(tbxcomlabfee.Text) + double.Parse(tbxsapfee.Text) + double.Parse(tbxciscolabfee.Text) + double.Parse(tbxexambookletfee.Text);
            tbxtotalothfee.Text = totalothfee.ToString();
            tbxmiscfee.Text = totalothfee.ToString();
            tbxtotalfee.Text = (double.Parse(tbxtuitionfee.Text) + double.Parse(tbxtotalothfee.Text)).ToString();

            // installment calculations
            tbxmode.Text = cbxmode.Text;
            tbxinstallment.Text = 0.ToString();
            tbxdown.Text = 8000.ToString();

            double installments = (double.Parse(tbxtotalfee.Text) - double.Parse(tbxdown.Text)) / 3;
            installments = Math.Round(installments, 2);
            tbxinstallment1.Text = installments.ToString();
            tbxinstallment2.Text = installments.ToString();
            tbxinstallment3.Text = installments.ToString();


            double grandtotal = double.Parse(tbxdown.Text) + double.Parse(tbxinstallment1.Text) + double.Parse(tbxinstallment2.Text) + double.Parse(tbxinstallment3.Text);
            tbxgrandt.Text = grandtotal.ToString();
            tbxamount.Text = grandtotal.ToString();
            tbxdisc.Text = 0.ToString();
        }

        
    }
}
