namespace FarmerGame_1
{
    public partial class Form1 : Form
    {
        private List<string> _leftBank;
        private List<string> _rightBank;

        public Form1()
        {
            InitializeComponent();
            ResetGame();
        }

        private void ResetGame()
        {
            _leftBank = new List<string> { "農夫", "狼", "羊", "高麗菜" };
            _rightBank = new List<string>();
            RefreshUI();
        }


        private void RefreshUI()
        {
            listBox1.DataSource = null;
            listBox2.DataSource = null;
            listBox1.DataSource = _leftBank;
            listBox2.DataSource = _rightBank;

            CheckGameStatus();
        }


        private void MoveItem(List<string> fromBank, List<string> toBank, string selectedItem)
        {

            if (!fromBank.Contains("農夫"))
            {
                MessageBox.Show("農夫不在這岸，沒人能划船！");
                return;
            }


            fromBank.Remove("農夫");
            toBank.Add("農夫");


            if (selectedItem != null && selectedItem != "農夫")
            {
                fromBank.Remove(selectedItem);
                toBank.Add(selectedItem);
            }

            RefreshUI();
        }


        private void CheckGameStatus()
        {

            if (_rightBank.Count == 4)
            {
                MessageBox.Show("恭喜！你成功讓大家過河了！");
                ResetGame();
                return;
            }


            List<string> dangerBank = _leftBank.Contains("農夫") ? _rightBank : _leftBank;

            if (dangerBank.Contains("狼") && dangerBank.Contains("羊"))
            {
                MessageBox.Show("糟了！狼把羊吃了！遊戲結束。");
                ResetGame();
            }
            else if (dangerBank.Contains("羊") && dangerBank.Contains("高麗菜"))
            {
                MessageBox.Show("糟糕！羊把高麗菜吃了！遊戲結束。");
                ResetGame();
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            MoveItem(_leftBank, _rightBank, listBox1.SelectedItem as string);
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            MoveItem(_rightBank, _leftBank, listBox2.SelectedItem as string);
        }
    }
}
