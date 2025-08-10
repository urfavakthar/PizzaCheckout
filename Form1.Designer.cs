namespace PizzaCheckout1
{
    partial class PizzaCheckoutForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            textName = new TextBox();
            label2 = new Label();
            textPhonesmall = new TextBox();
            textPhoneLarge = new TextBox();
            label3 = new Label();
            label4 = new Label();
            textAddress = new TextBox();
            groupBox1 = new GroupBox();
            radioCash = new RadioButton();
            radioCheque = new RadioButton();
            radioMastercard = new RadioButton();
            radioVisa = new RadioButton();
            labelChequeCC = new Label();
            textchequenum = new TextBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            selectedToppings = new GroupBox();
            ckedItalianSausage = new CheckBox();
            ckedHam = new CheckBox();
            ckedGreenPepper = new CheckBox();
            ckedJalapeno = new CheckBox();
            ckedOnion = new CheckBox();
            ckedPepperoni = new CheckBox();
            ckedMushrooms = new CheckBox();
            ckedOlive = new CheckBox();
            ckedGroundBeef = new CheckBox();
            ckedExtaCheese = new CheckBox();
            ckedAnchovies = new CheckBox();
            ckedBacon = new CheckBox();
            groupBox2 = new GroupBox();
            radiomedium = new RadioButton();
            radiosupreme = new RadioButton();
            radioLarge = new RadioButton();
            radiosmall = new RadioButton();
            button1 = new Button();
            button2 = new Button();
            grpOrder = new GroupBox();
            textBoxTotal = new TextBox();
            textBoxTax = new TextBox();
            label9 = new Label();
            label8 = new Label();
            textBoxSubTotal = new TextBox();
            label7 = new Label();
            textBoxToppings = new TextBox();
            label6 = new Label();
            textBoxPizza = new TextBox();
            label5 = new Label();
            pictureBox1 = new PictureBox();
            label10 = new Label();
            groupBox1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            selectedToppings.SuspendLayout();
            groupBox2.SuspendLayout();
            grpOrder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 8);
            label1.Name = "label1";
            label1.Size = new Size(47, 16);
            label1.TabIndex = 0;
            label1.Text = "Name:";
            // 
            // textName
            // 
            textName.Location = new Point(81, 5);
            textName.Margin = new Padding(0);
            textName.Name = "textName";
            textName.Size = new Size(125, 22);
            textName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(224, 8);
            label2.Name = "label2";
            label2.Size = new Size(76, 16);
            label2.TabIndex = 2;
            label2.Text = "Telephone:";
            // 
            // textPhonesmall
            // 
            textPhonesmall.Location = new Point(300, 6);
            textPhonesmall.Margin = new Padding(0);
            textPhonesmall.Name = "textPhonesmall";
            textPhonesmall.Size = new Size(40, 22);
            textPhonesmall.TabIndex = 3;
            // 
            // textPhoneLarge
            // 
            textPhoneLarge.Location = new Point(351, 6);
            textPhoneLarge.Margin = new Padding(0);
            textPhoneLarge.Name = "textPhoneLarge";
            textPhoneLarge.Size = new Size(86, 22);
            textPhoneLarge.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(355, 12);
            label3.Margin = new Padding(0);
            label3.Name = "label3";
            label3.Size = new Size(0, 16);
            label3.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(9, 35);
            label4.Margin = new Padding(0);
            label4.Name = "label4";
            label4.Size = new Size(61, 16);
            label4.TabIndex = 6;
            label4.Text = "Address:";
            // 
            // textAddress
            // 
            textAddress.Location = new Point(81, 35);
            textAddress.Margin = new Padding(0);
            textAddress.Name = "textAddress";
            textAddress.Size = new Size(356, 22);
            textAddress.TabIndex = 7;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioCash);
            groupBox1.Controls.Add(radioCheque);
            groupBox1.Controls.Add(radioMastercard);
            groupBox1.Controls.Add(radioVisa);
            groupBox1.ForeColor = Color.Blue;
            groupBox1.Location = new Point(12, 57);
            groupBox1.Margin = new Padding(0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(425, 51);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Payment Type";
            // 
            // radioCash
            // 
            radioCash.AutoSize = true;
            radioCash.ForeColor = Color.Black;
            radioCash.Location = new Point(308, 21);
            radioCash.Margin = new Padding(0);
            radioCash.Name = "radioCash";
            radioCash.Size = new Size(59, 20);
            radioCash.TabIndex = 3;
            radioCash.TabStop = true;
            radioCash.Text = "Cash";
            radioCash.UseVisualStyleBackColor = true;
            // 
            // radioCheque
            // 
            radioCheque.AutoSize = true;
            radioCheque.ForeColor = Color.Black;
            radioCheque.Location = new Point(221, 21);
            radioCheque.Margin = new Padding(0);
            radioCheque.Name = "radioCheque";
            radioCheque.Size = new Size(75, 20);
            radioCheque.TabIndex = 2;
            radioCheque.TabStop = true;
            radioCheque.Text = "Cheque";
            radioCheque.UseVisualStyleBackColor = true;
            // 
            // radioMastercard
            // 
            radioMastercard.AutoSize = true;
            radioMastercard.ForeColor = Color.Black;
            radioMastercard.Location = new Point(95, 21);
            radioMastercard.Margin = new Padding(0);
            radioMastercard.Name = "radioMastercard";
            radioMastercard.Size = new Size(101, 20);
            radioMastercard.TabIndex = 1;
            radioMastercard.TabStop = true;
            radioMastercard.Text = "Master Card";
            radioMastercard.UseVisualStyleBackColor = true;
            // 
            // radioVisa
            // 
            radioVisa.AutoSize = true;
            radioVisa.ForeColor = Color.Black;
            radioVisa.Location = new Point(10, 19);
            radioVisa.Margin = new Padding(0);
            radioVisa.Name = "radioVisa";
            radioVisa.Size = new Size(55, 20);
            radioVisa.TabIndex = 0;
            radioVisa.TabStop = true;
            radioVisa.Text = "Visa";
            radioVisa.UseVisualStyleBackColor = true;
            // 
            // labelChequeCC
            // 
            labelChequeCC.AutoSize = true;
            labelChequeCC.Location = new Point(9, 120);
            labelChequeCC.Name = "labelChequeCC";
            labelChequeCC.Size = new Size(86, 16);
            labelChequeCC.TabIndex = 9;
            labelChequeCC.Text = "Cheque/CC#:";
            // 
            // textchequenum
            // 
            textchequenum.Location = new Point(107, 117);
            textchequenum.Margin = new Padding(0);
            textchequenum.Name = "textchequenum";
            textchequenum.Size = new Size(330, 22);
            textchequenum.TabIndex = 10;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(selectedToppings, 0, 1);
            tableLayoutPanel1.Controls.Add(groupBox2, 0, 0);
            tableLayoutPanel1.Location = new Point(12, 143);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.0718956F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 66.9281F));
            tableLayoutPanel1.Size = new Size(464, 132);
            tableLayoutPanel1.TabIndex = 11;
            // 
            // selectedToppings
            // 
            selectedToppings.Controls.Add(ckedItalianSausage);
            selectedToppings.Controls.Add(ckedHam);
            selectedToppings.Controls.Add(ckedGreenPepper);
            selectedToppings.Controls.Add(ckedJalapeno);
            selectedToppings.Controls.Add(ckedOnion);
            selectedToppings.Controls.Add(ckedPepperoni);
            selectedToppings.Controls.Add(ckedMushrooms);
            selectedToppings.Controls.Add(ckedOlive);
            selectedToppings.Controls.Add(ckedGroundBeef);
            selectedToppings.Controls.Add(ckedExtaCheese);
            selectedToppings.Controls.Add(ckedAnchovies);
            selectedToppings.Controls.Add(ckedBacon);
            selectedToppings.ForeColor = Color.Blue;
            selectedToppings.Location = new Point(0, 43);
            selectedToppings.Margin = new Padding(0);
            selectedToppings.Name = "selectedToppings";
            selectedToppings.Size = new Size(464, 86);
            selectedToppings.TabIndex = 0;
            selectedToppings.TabStop = false;
            selectedToppings.Text = "Toppings ($0.95 each)";
            // 
            // ckedItalianSausage
            // 
            ckedItalianSausage.AutoSize = true;
            ckedItalianSausage.ForeColor = Color.Black;
            ckedItalianSausage.Location = new Point(10, 61);
            ckedItalianSausage.Margin = new Padding(0);
            ckedItalianSausage.Name = "ckedItalianSausage";
            ckedItalianSausage.Size = new Size(122, 20);
            ckedItalianSausage.TabIndex = 14;
            ckedItalianSausage.Text = "Italian Sausage";
            ckedItalianSausage.UseVisualStyleBackColor = true;
            // 
            // ckedHam
            // 
            ckedHam.AutoSize = true;
            ckedHam.ForeColor = Color.Black;
            ckedHam.Location = new Point(132, 61);
            ckedHam.Margin = new Padding(0);
            ckedHam.Name = "ckedHam";
            ckedHam.Size = new Size(58, 20);
            ckedHam.TabIndex = 13;
            ckedHam.Text = "Ham";
            ckedHam.UseVisualStyleBackColor = true;
            // 
            // ckedGreenPepper
            // 
            ckedGreenPepper.AutoSize = true;
            ckedGreenPepper.ForeColor = Color.Black;
            ckedGreenPepper.Location = new Point(334, 61);
            ckedGreenPepper.Name = "ckedGreenPepper";
            ckedGreenPepper.Size = new Size(114, 20);
            ckedGreenPepper.TabIndex = 11;
            ckedGreenPepper.Text = "Green Pepper";
            ckedGreenPepper.UseVisualStyleBackColor = true;
            // 
            // ckedJalapeno
            // 
            ckedJalapeno.AutoSize = true;
            ckedJalapeno.ForeColor = Color.Black;
            ckedJalapeno.Location = new Point(132, 41);
            ckedJalapeno.Margin = new Padding(0);
            ckedJalapeno.Name = "ckedJalapeno";
            ckedJalapeno.Size = new Size(86, 20);
            ckedJalapeno.TabIndex = 12;
            ckedJalapeno.Text = "Jalapeno";
            ckedJalapeno.UseVisualStyleBackColor = true;
            // 
            // ckedOnion
            // 
            ckedOnion.AutoSize = true;
            ckedOnion.ForeColor = Color.Black;
            ckedOnion.Location = new Point(239, 61);
            ckedOnion.Name = "ckedOnion";
            ckedOnion.Size = new Size(64, 20);
            ckedOnion.TabIndex = 9;
            ckedOnion.Text = "Onion";
            ckedOnion.UseVisualStyleBackColor = true;
            // 
            // ckedPepperoni
            // 
            ckedPepperoni.AutoSize = true;
            ckedPepperoni.ForeColor = Color.Black;
            ckedPepperoni.Location = new Point(10, 41);
            ckedPepperoni.Margin = new Padding(0);
            ckedPepperoni.Name = "ckedPepperoni";
            ckedPepperoni.Size = new Size(92, 20);
            ckedPepperoni.TabIndex = 11;
            ckedPepperoni.Text = "Pepperoni";
            ckedPepperoni.UseVisualStyleBackColor = true;
            // 
            // ckedMushrooms
            // 
            ckedMushrooms.AutoSize = true;
            ckedMushrooms.ForeColor = Color.Black;
            ckedMushrooms.Location = new Point(334, 41);
            ckedMushrooms.Name = "ckedMushrooms";
            ckedMushrooms.Size = new Size(99, 20);
            ckedMushrooms.TabIndex = 10;
            ckedMushrooms.Text = "Mushrooms";
            ckedMushrooms.UseVisualStyleBackColor = true;
            // 
            // ckedOlive
            // 
            ckedOlive.AutoSize = true;
            ckedOlive.ForeColor = Color.Black;
            ckedOlive.Location = new Point(334, 21);
            ckedOlive.Margin = new Padding(0);
            ckedOlive.Name = "ckedOlive";
            ckedOlive.Size = new Size(60, 20);
            ckedOlive.TabIndex = 8;
            ckedOlive.Text = "Olive";
            ckedOlive.UseVisualStyleBackColor = true;
            // 
            // ckedGroundBeef
            // 
            ckedGroundBeef.AutoSize = true;
            ckedGroundBeef.ForeColor = Color.Black;
            ckedGroundBeef.Location = new Point(132, 18);
            ckedGroundBeef.Margin = new Padding(0);
            ckedGroundBeef.Name = "ckedGroundBeef";
            ckedGroundBeef.Size = new Size(104, 20);
            ckedGroundBeef.TabIndex = 9;
            ckedGroundBeef.Text = "Ground Beef";
            ckedGroundBeef.UseVisualStyleBackColor = true;
            // 
            // ckedExtaCheese
            // 
            ckedExtaCheese.AutoSize = true;
            ckedExtaCheese.ForeColor = Color.Black;
            ckedExtaCheese.Location = new Point(10, 21);
            ckedExtaCheese.Margin = new Padding(0);
            ckedExtaCheese.Name = "ckedExtaCheese";
            ckedExtaCheese.Size = new Size(109, 20);
            ckedExtaCheese.TabIndex = 8;
            ckedExtaCheese.Text = "Extra Cheese";
            ckedExtaCheese.UseVisualStyleBackColor = true;
            // 
            // ckedAnchovies
            // 
            ckedAnchovies.AutoSize = true;
            ckedAnchovies.ForeColor = Color.Black;
            ckedAnchovies.Location = new Point(239, 18);
            ckedAnchovies.Name = "ckedAnchovies";
            ckedAnchovies.Size = new Size(92, 20);
            ckedAnchovies.TabIndex = 6;
            ckedAnchovies.Text = "Anchovies";
            ckedAnchovies.UseVisualStyleBackColor = true;
            // 
            // ckedBacon
            // 
            ckedBacon.AutoSize = true;
            ckedBacon.ForeColor = Color.Black;
            ckedBacon.Location = new Point(239, 38);
            ckedBacon.Name = "ckedBacon";
            ckedBacon.Size = new Size(68, 20);
            ckedBacon.TabIndex = 7;
            ckedBacon.Text = "Bacon";
            ckedBacon.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(radiomedium);
            groupBox2.Controls.Add(radiosupreme);
            groupBox2.Controls.Add(radioLarge);
            groupBox2.Controls.Add(radiosmall);
            groupBox2.ForeColor = Color.Blue;
            groupBox2.Location = new Point(0, 0);
            groupBox2.Margin = new Padding(0);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(464, 43);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Size";
            // 
            // radiomedium
            // 
            radiomedium.AutoSize = true;
            radiomedium.ForeColor = Color.Black;
            radiomedium.Location = new Point(109, 18);
            radiomedium.Margin = new Padding(0);
            radiomedium.Name = "radiomedium";
            radiomedium.Size = new Size(120, 20);
            radiomedium.TabIndex = 1;
            radiomedium.TabStop = true;
            radiomedium.Text = "Medium: $11.95";
            radiomedium.UseVisualStyleBackColor = true;
            radiomedium.CheckedChanged += radiomedium_CheckedChanged;
            // 
            // radiosupreme
            // 
            radiosupreme.AutoSize = true;
            radiosupreme.ForeColor = Color.Black;
            radiosupreme.Location = new Point(339, 18);
            radiosupreme.Margin = new Padding(0);
            radiosupreme.Name = "radiosupreme";
            radiosupreme.Size = new Size(127, 20);
            radiosupreme.TabIndex = 3;
            radiosupreme.TabStop = true;
            radiosupreme.Text = "Supreme: $18.95";
            radiosupreme.UseVisualStyleBackColor = true;
            radiosupreme.CheckedChanged += radiosupreme_CheckedChanged;
            // 
            // radioLarge
            // 
            radioLarge.AutoSize = true;
            radioLarge.ForeColor = Color.Black;
            radioLarge.Location = new Point(232, 18);
            radioLarge.Margin = new Padding(0);
            radioLarge.Name = "radioLarge";
            radioLarge.Size = new Size(107, 20);
            radioLarge.TabIndex = 2;
            radioLarge.TabStop = true;
            radioLarge.Text = "Large: $14.95";
            radioLarge.UseVisualStyleBackColor = true;
            radioLarge.CheckedChanged += radioLarge_CheckedChanged;
            // 
            // radiosmall
            // 
            radiosmall.AutoSize = true;
            radiosmall.ForeColor = Color.Black;
            radiosmall.Location = new Point(10, 17);
            radiosmall.Margin = new Padding(0);
            radiosmall.Name = "radiosmall";
            radiosmall.Size = new Size(99, 20);
            radiosmall.TabIndex = 0;
            radiosmall.TabStop = true;
            radiosmall.Text = "Small: $7.95";
            radiosmall.UseVisualStyleBackColor = true;
            radiosmall.CheckedChanged += radiosmall_CheckedChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.Goldenrod;
            button1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.Desktop;
            button1.Location = new Point(7, 282);
            button1.Name = "button1";
            button1.Size = new Size(241, 34);
            button1.TabIndex = 12;
            button1.Text = "Place Order";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(255, 100, 128);
            button2.Font = new Font("Arial", 9.2F, FontStyle.Bold);
            button2.Location = new Point(255, 282);
            button2.Name = "button2";
            button2.Size = new Size(221, 34);
            button2.TabIndex = 13;
            button2.Text = "Clear Order";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // grpOrder
            // 
            grpOrder.Controls.Add(textBoxTotal);
            grpOrder.Controls.Add(textBoxTax);
            grpOrder.Controls.Add(label9);
            grpOrder.Controls.Add(label8);
            grpOrder.Controls.Add(textBoxSubTotal);
            grpOrder.Controls.Add(label7);
            grpOrder.Controls.Add(textBoxToppings);
            grpOrder.Controls.Add(label6);
            grpOrder.Controls.Add(textBoxPizza);
            grpOrder.Controls.Add(label5);
            grpOrder.Location = new Point(483, 143);
            grpOrder.Name = "grpOrder";
            grpOrder.Size = new Size(140, 173);
            grpOrder.TabIndex = 14;
            grpOrder.TabStop = false;
            grpOrder.Text = "Order";
            // 
            // textBoxTotal
            // 
            textBoxTotal.BackColor = Color.FromArgb(192, 192, 255);
            textBoxTotal.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxTotal.Location = new Point(71, 123);
            textBoxTotal.Margin = new Padding(0);
            textBoxTotal.Name = "textBoxTotal";
            textBoxTotal.Size = new Size(64, 25);
            textBoxTotal.TabIndex = 12;
            // 
            // textBoxTax
            // 
            textBoxTax.BackColor = Color.FromArgb(192, 192, 255);
            textBoxTax.Location = new Point(72, 97);
            textBoxTax.Margin = new Padding(0);
            textBoxTax.Name = "textBoxTax";
            textBoxTax.Size = new Size(63, 22);
            textBoxTax.TabIndex = 11;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(27, 126);
            label9.Margin = new Padding(0);
            label9.Name = "label9";
            label9.Size = new Size(47, 18);
            label9.TabIndex = 10;
            label9.Text = "Total:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(35, 100);
            label8.Margin = new Padding(0);
            label8.Name = "label8";
            label8.Size = new Size(33, 16);
            label8.TabIndex = 9;
            label8.Text = "Tax:";
            // 
            // textBoxSubTotal
            // 
            textBoxSubTotal.BackColor = Color.FromArgb(192, 192, 255);
            textBoxSubTotal.Location = new Point(73, 71);
            textBoxSubTotal.Margin = new Padding(0);
            textBoxSubTotal.Name = "textBoxSubTotal";
            textBoxSubTotal.Size = new Size(63, 22);
            textBoxSubTotal.TabIndex = 8;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(0, 74);
            label7.Margin = new Padding(0);
            label7.Name = "label7";
            label7.Size = new Size(68, 16);
            label7.TabIndex = 7;
            label7.Text = "Sub Total:";
            // 
            // textBoxToppings
            // 
            textBoxToppings.BackColor = Color.FromArgb(192, 192, 255);
            textBoxToppings.Location = new Point(72, 43);
            textBoxToppings.Margin = new Padding(0);
            textBoxToppings.Name = "textBoxToppings";
            textBoxToppings.Size = new Size(63, 22);
            textBoxToppings.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(0, 43);
            label6.Name = "label6";
            label6.Size = new Size(68, 16);
            label6.TabIndex = 5;
            label6.Text = "Toppings:";
            // 
            // textBoxPizza
            // 
            textBoxPizza.BackColor = Color.FromArgb(192, 192, 255);
            textBoxPizza.Location = new Point(71, 17);
            textBoxPizza.Margin = new Padding(0);
            textBoxPizza.Name = "textBoxPizza";
            textBoxPizza.Size = new Size(63, 22);
            textBoxPizza.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(26, 20);
            label5.Name = "label5";
            label5.Size = new Size(42, 16);
            label5.TabIndex = 0;
            label5.Text = "Pizza:";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Location = new Point(457, 8);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(160, 132);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(340, 8);
            label10.Margin = new Padding(0);
            label10.Name = "label10";
            label10.Size = new Size(11, 16);
            label10.TabIndex = 16;
            label10.Text = "-";
            // 
            // PizzaCheckoutForm
            // 
            AutoScaleDimensions = new SizeF(8F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkTurquoise;
            ClientSize = new Size(622, 328);
            Controls.Add(label10);
            Controls.Add(pictureBox1);
            Controls.Add(grpOrder);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(textchequenum);
            Controls.Add(labelChequeCC);
            Controls.Add(groupBox1);
            Controls.Add(textAddress);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(textPhoneLarge);
            Controls.Add(textPhonesmall);
            Controls.Add(label2);
            Controls.Add(textName);
            Controls.Add(label1);
            Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "PizzaCheckoutForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pizza Checkout ";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            selectedToppings.ResumeLayout(false);
            selectedToppings.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            grpOrder.ResumeLayout(false);
            grpOrder.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textName;
        private Label label2;
        private TextBox textPhonesmall;
        private TextBox textPhoneLarge;
        private Label label3;
        private Label label4;
        private TextBox textAddress;
        private GroupBox groupBox1;
        private RadioButton radioVisa;
        private RadioButton radioCash;
        private RadioButton radioCheque;
        private RadioButton radioMastercard;
        private Label labelChequeCC;
        private TextBox textchequenum;
        private TableLayoutPanel tableLayoutPanel1;
        private GroupBox groupBox2;
        private RadioButton radiosupreme;
        private RadioButton radioLarge;
        private RadioButton radiomedium;
        private RadioButton radiosmall;
        private CheckBox ckedGreenPepper;
        private CheckBox ckedMushrooms;
        private CheckBox ckedOnion;
        private CheckBox ckedBacon;
        private CheckBox ckedAnchovies;
        private CheckBox ckedOlive;
        private GroupBox selectedToppings;
        private CheckBox ckedGroundBeef;
        private CheckBox ckedExtaCheese;
        private CheckBox ckedPepperoni;
        private CheckBox ckedHam;
        private CheckBox ckedJalapeno;
        private CheckBox ckedItalianSausage;
        private Button button1;
        private Button button2;
        private GroupBox grpOrder;
        private Label label6;
        private TextBox textBoxPizza;
        private Label label5;
        private TextBox textBoxTotal;
        private TextBox textBoxTax;
        private Label label9;
        private Label label8;
        private TextBox textBoxSubTotal;
        private Label label7;
        private TextBox textBoxToppings;
        private PictureBox pictureBox1;
        private Label label10;
    }
}
