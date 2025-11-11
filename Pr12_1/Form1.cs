using System;
using System.Drawing;
using System.Windows.Forms;

namespace Pr12_1
{
    public partial class Form1 : Form
    {
        private TextBox textBoxName;
        private TextBox textBoxDay;
        private TextBox textBoxMonth;
        private Button buttonEnter;
        private Label resultLabel;

        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            textBoxName = new TextBox();
            textBoxDay = new TextBox();
            textBoxMonth = new TextBox();
            buttonEnter = new Button();
            resultLabel = new Label();
            SuspendLayout();
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(464, 181);
            textBoxName.Name = "textBoxName";
            textBoxName.PlaceholderText = "Введите имя";
            textBoxName.Size = new Size(200, 31);
            textBoxName.TabIndex = 0;
            // 
            // textBoxDay
            // 
            textBoxDay.Location = new Point(464, 221);
            textBoxDay.Name = "textBoxDay";
            textBoxDay.PlaceholderText = "Введите день";
            textBoxDay.Size = new Size(200, 31);
            textBoxDay.TabIndex = 1;
            // 
            // textBoxMonth
            // 
            textBoxMonth.Location = new Point(464, 261);
            textBoxMonth.Name = "textBoxMonth";
            textBoxMonth.PlaceholderText = "Введите месяц";
            textBoxMonth.Size = new Size(200, 31);
            textBoxMonth.TabIndex = 2;
            // 
            // buttonEnter
            // 
            buttonEnter.BackColor = SystemColors.ControlLightLight;
            buttonEnter.Font = new Font("AniMe Vision - MB_EN", 8.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonEnter.Location = new Point(500, 307);
            buttonEnter.Name = "buttonEnter";
            buttonEnter.Size = new Size(123, 40);
            buttonEnter.TabIndex = 3;
            buttonEnter.Text = "ENTER";
            buttonEnter.UseVisualStyleBackColor = false;
            buttonEnter.Click += button_Enter;
            // 
            // resultLabel
            // 
            resultLabel.Font = new Font("AniMe Vision - MB_EN", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            resultLabel.Location = new Point(225, 350);
            resultLabel.Name = "resultLabel";
            resultLabel.Size = new Size(675, 55);
            resultLabel.TabIndex = 4;
            resultLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            BackColor = SystemColors.Info;
            ClientSize = new Size(1133, 600);
            Controls.Add(textBoxName);
            Controls.Add(textBoxDay);
            Controls.Add(textBoxMonth);
            Controls.Add(buttonEnter);
            Controls.Add(resultLabel);
            Name = "Form1";
            Text = "Знак Зодиака";
            ResumeLayout(false);
            PerformLayout();
        }

        private void button_Enter(object sender, EventArgs e)
        {
            string name = textBoxName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                this.resultLabel.ForeColor = Color.Red;
                resultLabel.Text = "Пожалуйста, введите имя.";
                return;
            }

            if (!int.TryParse(textBoxDay.Text, out int day) || !int.TryParse(textBoxMonth.Text, out int month))
            {
                this.resultLabel.ForeColor = Color.Red;
                resultLabel.Text = "Введите корректные числа для дня и месяца.";
                return;
            }

            if (month < 1 || month > 12)
            {
                this.resultLabel.ForeColor = Color.Red;
                resultLabel.Text = "Месяц должен быть от 1 до 12.";
                return;
            }

            int[] daysInMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            if (month == 2 && DateTime.IsLeapYear(DateTime.Now.Year)) daysInMonth[1] = 29;

            if (day < 1 || day > daysInMonth[month - 1])
            {
                this.resultLabel.ForeColor = Color.Red;
                resultLabel.Text = "Некорректный день для указанного месяца.";
                return;
            }

            string sign = GetZodiacSign(day, month);
            this.resultLabel.ForeColor = Color.Green;
            resultLabel.Text = $"{name}, ваш знак зодиака: {sign}.";
        }

        private string GetZodiacSign(int day, int month)
        {
            if ((month == 3 && day >= 21) || (month == 4 && day <= 19)) 
                return "Овен";
            if ((month == 4 && day >= 20) || (month == 5 && day <= 20)) 
                return "Телец";
            if ((month == 5 && day >= 21) || (month == 6 && day <= 20)) 
                return "Близнецы";
            if ((month == 6 && day >= 21) || (month == 7 && day <= 22)) 
                return "Рак";
            if ((month == 7 && day >= 23) || (month == 8 && day <= 22)) 
                return "Лев";
            if ((month == 8 && day >= 23) || (month == 9 && day <= 22)) 
                return "Дева";
            if ((month == 9 && day >= 23) || (month == 10 && day <= 22)) 
                return "Весы";
            if ((month == 10 && day >= 23) || (month == 11 && day <= 21)) 
                return "Скорпион";
            if ((month == 11 && day >= 22) || (month == 12 && day <= 21)) 
                return "Стрелец";
            if ((month == 12 && day >= 22) || (month == 1 && day <= 19)) 
                return "Козерог";
            if ((month == 1 && day >= 20) || (month == 2 && day <= 18)) 
                return "Водолей";
            if ((month == 2 && day >= 19) || (month == 3 && day <= 20)) 
                return "Рыбы";
            return "Неизвестно";
        }
    }
}