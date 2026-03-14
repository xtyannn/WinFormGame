using System;
using System.Text;
using System.Windows.Forms;

namespace WinFormGame
{
    public partial class Form1 : Form
    {
        private string targetWord = "onomatopoeia";

        private StringBuilder maskedWord;

        public Form1()
        {
            InitializeComponent();

            button1.Click += button1_Click;

            InitializeGame();
        }

        private void InitializeGame()
        {
            maskedWord = new StringBuilder("On**at***e*a");

            label3.Text = maskedWord.ToString();

            label6.Text = "";

            textBox1.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string userGuess = textBox1.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(userGuess))
            {
                MessageBox.Show("Please enter a guess.");
                return;
            }

            if (userGuess == targetWord)
            {
                label3.Text = targetWord;
                MessageBox.Show("Correct guess!");
            }
            else
            {
                label6.Text += userGuess + Environment.NewLine;

                MessageBox.Show("Wrong guess!\nTry again.");
            }

            textBox1.Clear();
            textBox1.Focus();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}