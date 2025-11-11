namespace kt3_тест_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Button button = new Button();
            button.Text = "Начать тест";
            button.Location = new Point(10, 10);
            button.Size = new Size(00, 100);
            button.Click += LoadNewForm;
            this.Controls.Add(button);

        }

        private void LoadNewForm(object sender, EventArgs e)
        {
            Form2 q1Form = new Form2();
            q1Form.Show();
        }
    }

}
