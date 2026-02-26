namespace csokiprogi
{
    partial class Form1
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
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.buttonbeolvas = new System.Windows.Forms.Button();
            this.textBoxnev = new System.Windows.Forms.TextBox();
            this.textBoxiz = new System.Windows.Forms.TextBox();
            this.numericUpDowntomeg = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownar = new System.Windows.Forms.NumericUpDown();
            this.checkBoxalkohol = new System.Windows.Forms.CheckBox();
            this.checkBoxvegan = new System.Windows.Forms.CheckBox();
            this.buttonmentes = new System.Windows.Forms.Button();
            this.comboBoxkategoria = new System.Windows.Forms.ComboBox();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.labelVeganCount = new System.Windows.Forms.Label();
            this.labelMaxPrice = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDowntomeg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownar)).BeginInit();
            this.SuspendLayout();
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(23, 12);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(603, 329);
            this.listBox1.TabIndex = 0;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // buttonbeolvas
            // 
            this.buttonbeolvas.Location = new System.Drawing.Point(120, 267);
            this.buttonbeolvas.Name = "buttonbeolvas";
            this.buttonbeolvas.Size = new System.Drawing.Size(75, 23);
            this.buttonbeolvas.TabIndex = 1;
            this.buttonbeolvas.Text = "button1";
            this.buttonbeolvas.UseVisualStyleBackColor = true;
            this.buttonbeolvas.Click += new System.EventHandler(this.buttonbeolvas_Click);
            // 
            // textBoxnev
            // 
            this.textBoxnev.Location = new System.Drawing.Point(163, 79);
            this.textBoxnev.Name = "textBoxnev";
            this.textBoxnev.Size = new System.Drawing.Size(100, 20);
            this.textBoxnev.TabIndex = 2;
            this.textBoxnev.TextChanged += new System.EventHandler(this.textBoxnev_TextChanged);
            // 
            // textBoxiz
            // 
            this.textBoxiz.Location = new System.Drawing.Point(163, 147);
            this.textBoxiz.Name = "textBoxiz";
            this.textBoxiz.Size = new System.Drawing.Size(100, 20);
            this.textBoxiz.TabIndex = 3;
            this.textBoxiz.TextChanged += new System.EventHandler(this.textBoxiz_TextChanged);
            // 
            // numericUpDowntomeg
            // 
            this.numericUpDowntomeg.Location = new System.Drawing.Point(384, 78);
            this.numericUpDowntomeg.Name = "numericUpDowntomeg";
            this.numericUpDowntomeg.Size = new System.Drawing.Size(120, 20);
            this.numericUpDowntomeg.TabIndex = 4;
            this.numericUpDowntomeg.ValueChanged += new System.EventHandler(this.numericUpDowntomeg_ValueChanged);
            // 
            // numericUpDownar
            // 
            this.numericUpDownar.Location = new System.Drawing.Point(395, 136);
            this.numericUpDownar.Name = "numericUpDownar";
            this.numericUpDownar.Size = new System.Drawing.Size(120, 20);
            this.numericUpDownar.TabIndex = 5;
            this.numericUpDownar.ValueChanged += new System.EventHandler(this.numericUpDownar_ValueChanged);
            // 
            // checkBoxalkohol
            // 
            this.checkBoxalkohol.AutoSize = true;
            this.checkBoxalkohol.Location = new System.Drawing.Point(415, 209);
            this.checkBoxalkohol.Name = "checkBoxalkohol";
            this.checkBoxalkohol.Size = new System.Drawing.Size(80, 17);
            this.checkBoxalkohol.TabIndex = 6;
            this.checkBoxalkohol.Text = "checkBox1";
            this.checkBoxalkohol.UseVisualStyleBackColor = true;
            this.checkBoxalkohol.CheckedChanged += new System.EventHandler(this.checkBoxalkohol_CheckedChanged);
            // 
            // checkBoxvegan
            // 
            this.checkBoxvegan.AutoSize = true;
            this.checkBoxvegan.Location = new System.Drawing.Point(432, 267);
            this.checkBoxvegan.Name = "checkBoxvegan";
            this.checkBoxvegan.Size = new System.Drawing.Size(80, 17);
            this.checkBoxvegan.TabIndex = 7;
            this.checkBoxvegan.Text = "checkBox2";
            this.checkBoxvegan.UseVisualStyleBackColor = true;
            this.checkBoxvegan.CheckedChanged += new System.EventHandler(this.checkBoxvegan_CheckedChanged);
            // 
            // buttonmentes
            // 
            this.buttonmentes.Location = new System.Drawing.Point(432, 389);
            this.buttonmentes.Name = "buttonmentes";
            this.buttonmentes.Size = new System.Drawing.Size(75, 23);
            this.buttonmentes.TabIndex = 8;
            this.buttonmentes.Text = "button1";
            this.buttonmentes.UseVisualStyleBackColor = true;
            this.buttonmentes.Click += new System.EventHandler(this.buttonmentes_Click);
            // 
            // comboBoxkategoria
            // 
            this.comboBoxkategoria.FormattingEnabled = true;
            this.comboBoxkategoria.Location = new System.Drawing.Point(142, 188);
            this.comboBoxkategoria.Name = "comboBoxkategoria";
            this.comboBoxkategoria.Size = new System.Drawing.Size(121, 21);
            this.comboBoxkategoria.TabIndex = 9;
            // 
            // comboBox2
            // 
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Location = new System.Drawing.Point(142, 226);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(121, 21);
            this.comboBox2.TabIndex = 10;
            // 
            // labelVeganCount
            // 
            this.labelVeganCount.AutoSize = true;
            this.labelVeganCount.Location = new System.Drawing.Point(96, 359);
            this.labelVeganCount.Name = "labelVeganCount";
            this.labelVeganCount.Size = new System.Drawing.Size(35, 13);
            this.labelVeganCount.TabIndex = 11;
            this.labelVeganCount.Text = "label1";
            // 
            // labelMaxPrice
            // 
            this.labelMaxPrice.AutoSize = true;
            this.labelMaxPrice.Location = new System.Drawing.Point(395, 358);
            this.labelMaxPrice.Name = "labelMaxPrice";
            this.labelMaxPrice.Size = new System.Drawing.Size(35, 13);
            this.labelMaxPrice.TabIndex = 12;
            this.labelMaxPrice.Text = "label2";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.labelMaxPrice);
            this.Controls.Add(this.labelVeganCount);
            this.Controls.Add(this.comboBox2);
            this.Controls.Add(this.comboBoxkategoria);
            this.Controls.Add(this.buttonmentes);
            this.Controls.Add(this.checkBoxvegan);
            this.Controls.Add(this.checkBoxalkohol);
            this.Controls.Add(this.numericUpDownar);
            this.Controls.Add(this.numericUpDowntomeg);
            this.Controls.Add(this.textBoxiz);
            this.Controls.Add(this.textBoxnev);
            this.Controls.Add(this.buttonbeolvas);
            this.Controls.Add(this.listBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDowntomeg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button buttonbeolvas;
        private System.Windows.Forms.TextBox textBoxnev;
        private System.Windows.Forms.TextBox textBoxiz;
        private System.Windows.Forms.NumericUpDown numericUpDowntomeg;
        private System.Windows.Forms.NumericUpDown numericUpDownar;
        private System.Windows.Forms.CheckBox checkBoxalkohol;
        private System.Windows.Forms.CheckBox checkBoxvegan;
        private System.Windows.Forms.Button buttonmentes;
        private System.Windows.Forms.ComboBox comboBoxkategoria;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.Label labelVeganCount;
        private System.Windows.Forms.Label labelMaxPrice;
    }
}

