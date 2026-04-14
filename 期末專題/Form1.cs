using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace 期末專題
{
    public partial class Form1 : Form
    {
        // 紀錄每個 PictureBox 對應的水果 index（1~10）
        private Dictionary<PictureBox, int> assignments = new Dictionary<PictureBox, int>();

        // 記錄使用者目前點的第一張與第二張圖
        private PictureBox firstClicked = null;
        private PictureBox secondClicked = null;

        private int matchCount = 0; // 計算配對成功的組數
        private int flipCount = 0; // 累計翻牌次數
        private bool isChecking = false; // 正在比較兩張牌時設為 true，避免瞬間再點其他牌導致狀態混亂

        private Random rand = new Random();
        private DateTime startTime;
        private Timer gameTimer = new Timer();

        // 限時挑戰的變數
        private bool isTimeAttack = false; // 是否為限時模式
        private int remainSeconds;         // 剩餘秒數
        private bool gameEnded = false;    // 結束旗標，避免重複顯示訊息

        public Form1()
        {
            InitializeComponent();
            AssignImages(); // 一開始就指定每個 PictureBox 對應哪個水果

            label2.Text = "00:00";
            label4.Text = "0 組";
            label6.Text = "0 次";

            startTime = DateTime.Now; // 遊戲開始時間
            gameTimer.Interval = 1000; // 每秒 tick
            gameTimer.Tick += GameTimer_Tick; // 每過 1 秒就執行 GameTimer_Tick 方法，把經過時間顯示在 label2
            gameTimer.Start(); // 啟動計時器

            button1.Visible = false; // 等結束後才能再來一次
            button2.Visible = false; // 等結束後才能限時挑戰
        }

        // 一開始就決定好每個 PictureBox 的圖
        private void AssignImages()
        {
            // 產生兩張一樣的水果圖，共 20 張（1~10 各兩張）
            List<int> imageIndices = new List<int>();
            for (int i = 1; i <= 10; i++)
            {
                imageIndices.Add(i);
                imageIndices.Add(i);
            }

            // 洗牌
            imageIndices = imageIndices.OrderBy(x => rand.Next()).ToList();

            int index = 0;
            foreach (PictureBox pic in this.Controls.OfType<PictureBox>())
            // 找出控制項裡的所有 PictureBox
            {
                assignments[pic] = imageIndices[index]; // 配對圖案 index
                pic.Image = imageList1.Images[0]; // 初始皆為背面圖
                pic.Tag = "covered"; // 用 Tag 標記「未翻開」

                pic.Click -= PictureBox_Click; // 先解除舊的綁定（如果有），否則 PictureBox_Click 會執行 2 次
                pic.Click += PictureBox_Click; // 再加一次
                index++;
            }
        }

        private void PictureBox_Click(object sender, EventArgs e)
        {
            if (isChecking) return; // 若正在比對，忽略點擊

            PictureBox clicked = sender as PictureBox;

            // 如果 Tag 不是 covered（代表已經翻開了），直接忽略
            // 保險起見，加上 clicked == null
            if (clicked == null || (string)clicked.Tag != "covered")
                return;

            int index = assignments[clicked];
            clicked.Image = imageList1.Images[index];
            clicked.Tag = "flipped";

            if (firstClicked == null)
            {
                firstClicked = clicked;
                flipCount++; // 有效翻牌次數+1
                label6.Text = flipCount.ToString();
                return;
            }

            secondClicked = clicked;
            isChecking = true; // 比對中
            flipCount++;  // 有效翻牌次數+1
            label6.Text = flipCount.ToString();

            int firstIndex = assignments[firstClicked];
            int secondIndex = assignments[secondClicked];

            if (firstIndex == secondIndex)
            {
                matchCount++; // 成功配對數+1
                label4.Text = matchCount + " 組";
                firstClicked = null;
                secondClicked = null;
                isChecking = false;

                if (matchCount == 10)
                {
                    gameTimer.Stop(); // 停止計時器
                    MessageBox.Show("🎉 恭喜你完成所有配對！");
                    button1.Visible = true; // 再來一次
                    button2.Visible = true; // 限時挑戰
                }
            }
            else
            {
                // 使用 Task.Delay(300) 非同步等待 0.3 秒，讓玩家記住圖案
                Task.Delay(300).ContinueWith(_ =>
                {
                    this.Invoke((MethodInvoker)(() =>
                    {
                        firstClicked.Image = imageList1.Images[0];
                        firstClicked.Tag = "covered";
                        secondClicked.Image = imageList1.Images[0];
                        secondClicked.Tag = "covered";

                        firstClicked = null;
                        secondClicked = null;
                        isChecking = false;
                    }));
                });
            }
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (isTimeAttack)
            {
                // ─── 限時模式：倒數 ───
                remainSeconds--;
                label2.Text = (remainSeconds / 60).ToString("D2") + ":" + (remainSeconds % 60).ToString("D2");

                if (remainSeconds <= 0 && !gameEnded)
                {
                    gameEnded = true;
                    gameTimer.Stop();
                    MessageBox.Show("時間到！再接再厲～");
                    button1.Visible = true; // 再來一次
                    button2.Visible = true; // 限時挑戰
                }
            }
            else
            {
                // ─── 一般模式：正計時 ───
                TimeSpan elapsed = DateTime.Now - startTime;
                label2.Text = elapsed.Minutes.ToString("D2") + ":" + elapsed.Seconds.ToString("D2");
            }
        }

        private void button1_Click(object sender, EventArgs e) // 再來一次
        {
            button1.Visible = false; // 等結束後才能再來一次
            button2.Visible = false; // 等結束後才能限時挑戰
            matchCount = flipCount = 0;
            label4.Text = "0 組";
            label6.Text = "0 次";
            startTime = DateTime.Now; // 重新計算遊戲的開始時間
            gameTimer.Start();
            AssignImages(); // 重新洗牌
        }

        private void button2_Click(object sender, EventArgs e) // 限時挑戰
        {
            button1.Visible = false; // 等結束後才能再來一次
            button2.Visible = false; // 等結束後才能限時挑戰
            matchCount = flipCount = 0;
            label4.Text = "0 組";
            label6.Text = "0 次";

            // 重置遊戲狀態
            isTimeAttack = true;
            gameEnded = false;
            remainSeconds = 60; // 倒數秒數
            label1.Text = "倒數";
            label2.Text = "01:00";

            gameTimer.Start();
            AssignImages(); // 重新洗牌
        }
    }
}
