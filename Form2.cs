using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.DataFormats;

namespace kt3_тест_
{
    public partial class Form2 : Form
    {
        private RadioButton RD1;
        private RadioButton RD2;
        private RadioButton RD3;
        private RadioButton RD4;
        private Button button;

        public Form2()
        {
            InitializeComponent();
            InitializeControlsOnTabPages();
        }

        private void InitializeControlsOnTabPages()
        {              
            GroupBox groupBox = new GroupBox();
            groupBox.Text = "Вопрос 1";
            groupBox.Location = new System.Drawing.Point(0, 10);
            groupBox.Size = new System.Drawing.Size(200, 150);

            RD1 = new RadioButton();
            RD1.Text = "1";
            RD1.Location = new System.Drawing.Point(10, 30);

            RD2 = new RadioButton();
            RD2.Text = "2";
            RD2.Location = new System.Drawing.Point(10, 60);

            RD3 = new RadioButton();
            RD3.Text = "3";
            RD3.Location = new System.Drawing.Point(10, 90);

            RD4 = new RadioButton();
            RD4.Text = "4";
            RD4.Location = new System.Drawing.Point(10, 120);

            groupBox.Controls.Add(RD1);
            groupBox.Controls.Add(RD2);
            groupBox.Controls.Add(RD3);
            groupBox.Controls.Add(RD4);

            button = new Button();
            button.Text = "Проверить";
            button.Location = new Point(20, 200);
            button.Size = new Size(200, 50);
            button.Click += btnShowContact_Click;
            this.Controls.Add(groupBox);
            this.Controls.Add(button);
        }

        private void btnShowContact_Click(object sender, EventArgs e)
        {
            bool isRD2Selected = RD2.Checked;


            bool isRD1NotSelected = !RD1.Checked;
            bool isRD3NotSelected = !RD3.Checked;
            bool isRD4NotSelected = !RD4.Checked;


            if (isRD2Selected && isRD4NotSelected && isRD1NotSelected && isRD3NotSelected)
            {

                Form3 nextForm = new Form3();
                nextForm.Show();
                this.Hide();
            }
            else
            {

                MessageBox.Show("НЕПРАВИЛЬНО", "Результат",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void InitializeComponent()
        {
            this.Text = "Вопрос 1";
        }
    }

}

