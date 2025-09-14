using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SA_DP_CALCULATOR
{
    public partial class frmDpCalculator : Form
    {
        public frmDpCalculator()
        {
            InitializeComponent();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radFoundation.Checked)
            {
                grpFoundation.Visible = true;
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //declaring variables
            double test1,test2,projectmark,sporttest1,sporttest2,output;
            string studNum;

            //input
            test1 =double.Parse(txtTest1.Text);
            studNum = txtstudNum.Text;


            // processing
            if (radMain.Checked)
            {
                test2 =double.Parse(txtTest2.Text);
                projectmark = double.Parse(txtProjectMark.Text);
                mainstream main=new mainstream(test1,test2,projectmark);
                output = main.mainstreamDpCalc();
                lblOutPut.Text = "The DP for student " + studNum + " is"+"n" + output.ToString("0")+"%";
            }
            else if (radFoundation.Checked)
            {
                sporttest1 =double.Parse(txtSportTest1.Text);
                sporttest2 =double.Parse(txtSportTest2.Text);
                foundation found = new foundation(test1,sporttest1,sporttest2);
                output = found.foundationDpCalc();
                lblOutPut.Text= "The DP for student " + studNum + " is"+"\n" + output.ToString("0")+"%";
            }












        }

        private void radMain_CheckedChanged(object sender, EventArgs e)
        {
            if (radMain.Checked)
            {
                grpMain.Visible = true;
            }
        }
    }
}
