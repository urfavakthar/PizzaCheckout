using System.Drawing.Text;
using System.Text;

namespace PizzaCheckout1
{
    public partial class PizzaCheckoutForm : Form
    {
        public PizzaCheckoutForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {    //Trim used remove from white space
                // Collect Input from user 
                string name = textName.Text.Trim();
                string phone = textPhonesmall.Text.Trim() + "-" + textPhoneLarge.Text.Trim();
                string address = textAddress.Text.Trim();
                string paymentTtype = "";
                string cheqeNumber = textchequenum.Text.Trim();


                // telephone number validation
                string small = textPhonesmall.Text.Trim();
                string large = textPhoneLarge.Text.Trim();

                if (small.Length == 3 && large.Length == 7)
                {
                    if (small.All(char.IsDigit) && large.All(char.IsDigit))
                    {
                     
                    }
                    else
                    {
                        MessageBox.Show("Phone number must contain only digits.");
                    }
                }
                else
                {
                    MessageBox.Show("Phone number must be in the format XXX-XXXXXXX.");
                }



                if (string.IsNullOrEmpty(name)) throw new Exception("Name is required");
                if (string.IsNullOrEmpty(phone)) throw new Exception("Telephone number is required");
                if (string.IsNullOrEmpty(address)) throw new Exception("Address is required");

                //Payment group valitation
                if (radioVisa.Checked) paymentTtype = "Visa";
                else if (radioMastercard.Checked) paymentTtype = "Master Card";
                else if (radioCheque.Checked) paymentTtype = "Cheque";
                else if (radioCash.Checked) paymentTtype = "Cash";

                if ((radioVisa.Checked || radioMastercard.Checked || radioCheque.Checked) && string.IsNullOrEmpty(cheqeNumber))
                {
                    throw new Exception("Please Enter a Cheque/CC number.");

                }
                // grp box size  valitation
                string pizzaSize = "";
                double PizzaPrize = 0;

                if (radiosmall.Checked)
                {
                    pizzaSize = "Small";
                    PizzaPrize = 7.95;
                }
                else if (radiomedium.Checked)
                {
                    pizzaSize = "Medium";
                    PizzaPrize = 11.95;
                }
                else if (radioLarge.Checked)
                {
                    pizzaSize = "Large";
                    PizzaPrize = 14.95;

                }
                else if (radiosupreme.Checked)
                {
                    pizzaSize = "Supreme";
                    PizzaPrize = 18.95;
                }

                //Toppings grp box
                List<string> selectedTopping = new List<string>();      //using string collection

                double toppingCost = 0;
                double toppingprice = 0.95;

                void AddTopping(CheckBox cked)
                {
                    if (cked.Checked)
                    {
                        selectedTopping.Add(cked.Text);
                        toppingCost += toppingprice;

                    }
                }
                // calling all topping checkbox
                AddTopping(ckedExtaCheese);
                AddTopping(ckedGroundBeef);
                AddTopping(ckedAnchovies);
                AddTopping(ckedOlive);
                AddTopping(ckedPepperoni);
                AddTopping(ckedJalapeno);
                AddTopping(ckedBacon);
                AddTopping(ckedMushrooms);
                AddTopping(ckedItalianSausage);
                AddTopping(ckedHam);
                AddTopping(ckedOnion);
                AddTopping(ckedGreenPepper);

                double subtotal = PizzaPrize + toppingCost;
                double tax = subtotal * 0.14;
                double total = subtotal + tax;

                //receipt form
                StringBuilder receipt = new StringBuilder();
                receipt.AppendLine($"Sold To:{name}");
                receipt.AppendLine($"Address:{address}");
                receipt.AppendLine($"Telephone:{phone}");
                receipt.AppendLine();
                receipt.AppendLine($"Paid by:{paymentTtype}");
                receipt.AppendLine();
                receipt.AppendLine($"Pizza Size:{pizzaSize}");
                receipt.AppendLine($"Toppings:");


                //Display order summary ui
                textBoxPizza.Text = PizzaPrize.ToString("C");
                textBoxToppings.Text = toppingCost.ToString("C");
                textBoxSubTotal.Text = subtotal.ToString("C");
                textBoxTax.Text = tax.ToString("C");
                textBoxTotal.Text = total.ToString("C");

                grpOrder.Visible = true;


                //calling update img method small select samllsize simage show ...
                Updateimg();

                




                foreach (string toppings in selectedTopping)
                {
                    receipt.AppendLine($" - {toppings}");
                }
                receipt.AppendLine();
                receipt.AppendLine($"Pizza:{PizzaPrize:C}"); 
                receipt.AppendLine($"Topping:{toppingCost:C}");
                receipt.AppendLine($"Subtotal:{subtotal:C}");
                receipt.AppendLine($"Taxes:{tax:C}");
                receipt.AppendLine($"Total:{total:C}");

                MessageBox.Show(receipt.ToString(), "Order Detail...");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textName.Clear();
            textAddress.Clear();
            textPhonesmall.Clear();
            textPhoneLarge.Clear();
            textchequenum.Clear();

            radioVisa.Checked = false;
            radioMastercard.Checked = false;
            radioCheque.Checked = false;
            radioCash.Checked = false;

            radiosmall.Checked = false;
            radiomedium.Checked = false;
            radioLarge.Checked = false;
            radiosupreme.Checked = false;

            //group orderBox
            textBoxPizza.Clear();
            textBoxToppings.Clear();
            textBoxSubTotal.Clear();
            textBoxTax.Clear();
            textBoxTotal.Clear();


            grpOrder.Visible = false;

            //clear all check box
            UncheckAllCheckBoxes(this);

            
        }

        private void UncheckAllCheckBoxes(Control parent)
        {
            foreach (Control ctrl in parent.Controls)  //using recursive method call all childrent
            {
                if (ctrl is CheckBox cke)              
                    cke.Checked = false;               // Uncheck it

                else if (ctrl.HasChildren)             
                    UncheckAllCheckBoxes(ctrl);        
            }
        }
        private void Updateimg()
        {
            if (radiosmall.Checked)
                pictureBox1.Image = Image.FromFile(@"C:\Pictures\370860340_11475280.png");

            else if (radiomedium.Checked)
                pictureBox1.Image = Image.FromFile(@"C:\Pictures\mixed-pizza-with-various-ingridients (1).png");

            else if (radioLarge.Checked)
                pictureBox1.Image = Image.FromFile(@"C:\Pictures\pizza-pizza-filled-with-tomatoes-salami-olives.png");

            else if (radiosupreme.Checked)
                pictureBox1.Image = Image.FromFile(@"C:\Pictures\top-view-chicken-pizza-with-yellow-cherry-tomatoes-bell-pepper-board.png");
        }

      

        private void radiosmall_CheckedChanged(object sender, EventArgs e)
        {
            Updateimg();
        }

        private void radiomedium_CheckedChanged(object sender, EventArgs e)
        {
            Updateimg();
        }

        private void radioLarge_CheckedChanged(object sender, EventArgs e)
        {
            Updateimg();
        }

        private void radiosupreme_CheckedChanged(object sender, EventArgs e)
        {
            Updateimg();
        }
    }

}
