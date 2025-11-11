using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kt3_тест_
{
    public partial class Form4 : Form
    {
        private TextBox textBox;
        private Button button;

        public Form4()
        {
            InitializeComponent();
            InitializeControlsOnTabPages();
        }

        private void InitializeControlsOnTabPages()
        {
            textBox = new TextBox();
            textBox.Location = new Point(100, 100);
            textBox.Multiline = true;
            textBox.Size= new Size(100, 70);
            textBox.TabIndex = 0;
            textBox.ScrollBars = ScrollBars.Both;
            textBox.MaxLength = 100;
            textBox.Text = "Напиши слово Автомобиль";
            this.Controls.Add(textBox);

            button = new Button();
            button.Location = new Point(100, 200);
            button.Size = new Size(100, 50);
            button.Text = "Проверить";
            button.Click += ProverkaClick;

            this.Controls.Add(button);
        }

        private void ProverkaClick(object sender, EventArgs e)
        {
            string userInput = textBox.Text.Trim();

            string correctAnswer = "Автомобиль";


            if (userInput.Equals(correctAnswer, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("ТЕСТ ПРОЙДЕН!", "Результат",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Application.Exit();
            }
            else
            {
                MessageBox.Show("НЕПРАВИЛЬНО", "Результат",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                
                textBox.Clear();
                textBox.Focus();
            }
        }
        private void InitializeComponent()
        {
            this.Text = "Вопрос 3";
        }
    }
}
