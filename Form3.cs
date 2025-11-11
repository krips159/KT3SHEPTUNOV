using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kt3_тест_
{
    public partial class Form3 : Form
    {
        private Label label;
        private CheckBox chk1;
        private CheckBox chk2;
        private CheckBox chk3;
        private CheckBox chk4;
        private Button btn;

        public Form3()
        {
            InitializeComponent();
            InitializeControlsOnTabPages();
        }

        private void InitializeControlsOnTabPages()
        {
            label = new Label();
            label.Text = "Вопрос 2";

            chk1 = new CheckBox();
            chk1.Text = "1";
            chk1.Location = new Point(20, 50);
            chk1.Size = new Size(200, 20);

            chk2 = new CheckBox();
            chk2.Text = "2";
            chk2.Location = new Point(20, 80);
            chk2.Size = new Size(200, 20);

            chk3 = new CheckBox();
            chk3.Text = "3";
            chk3.Location = new Point(20, 110);
            chk3.Size = new Size(200, 20);

            chk4 = new CheckBox();
            chk4.Text = "4";
            chk4.Location = new Point(20, 140);
            chk4.Size = new Size(200, 20);

            btn = new Button();
            btn.Location = new Point(20, 200);
            btn.Size = new Size(200, 30);
            btn.Text = "Проверить";
            btn.Click += btnFacts_Click;

            this.Controls.Add(chk1);
            this.Controls.Add(chk2);
            this.Controls.Add(chk3);
            this.Controls.Add(chk4);
            this.Controls.Add(btn);
            this.Controls.Add(label);
        }

        private void btnFacts_Click(object sender, EventArgs e)
        {
            bool ischk2Selected = chk2.Checked;
            bool ischk4Selected = chk4.Checked;


            bool ischk1NotSelected = !chk1.Checked;
            bool ischk3NotSelected = !chk1.Checked;


            if (ischk2Selected && ischk4Selected && ischk1NotSelected && ischk3NotSelected)
            {

                Form4 nextForm = new Form4();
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
            this.Text = "Вопрос 2";
        }
    }
}

