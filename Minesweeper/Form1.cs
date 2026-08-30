namespace Minesweeper
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        //confirm копче, ја почнува играта

        private void button1_Click(object sender, EventArgs e)
        {
            //проверка за дали е се попунено

            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please enter a number in both boxes first.");
                return;
            }

            //претворува од string во int

            int size = int.Parse(textBox1.Text);
            int mines = int.Parse(textBox2.Text);

            //лимитации на големина и број мини/бомби

            if (size < 4 || size > 30)
            {
                MessageBox.Show("Grid size must be between 4 and 30.");
                return;
            }

            int maxMines = (size * size) - 9;

            if (mines < 1 || mines > maxMines)
            {
                MessageBox.Show($"Mine count must be between 1 and {maxMines} for a {size}x{size} grid.");
                return;
            }

            //креирање на новиот форум во кој е играта

            Form2 gameForm = new Form2(size, mines);
            gameForm.Show();
        }

        //рестрикција за само бројки

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
