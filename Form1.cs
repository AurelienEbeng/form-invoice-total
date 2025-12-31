using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//Aurelien Ebeng
//2211536


namespace FormInvoiceTotal
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            txtDiscountAmt.ReadOnly = true;
            txtTotal.ReadOnly = true;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to quit?", "Exit", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question).ToString() == "Yes")
            {
                Application.Exit();
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            float subtotal=0, discountPercentage=0;
            try
            {
                subtotal = Convert.ToSingle(txtSubtotal.Text);
            }catch( Exception ex) {
                MessageBox.Show("Wrong input for subtotal");
            };
            try
            {
                discountPercentage = Convert.ToSingle(txtDiscountPercent.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Wrong Input for discount percent");
            }
            float discountAmt = (subtotal * discountPercentage) / 100;
            float total = subtotal - discountAmt;
            txtDiscountAmt.Text = Convert.ToString(discountAmt);
            txtTotal.Text = Convert.ToString(total);
        }

        
    }
}
