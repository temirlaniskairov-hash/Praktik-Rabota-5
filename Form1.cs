using System;
using System.Drawing;
using System.Windows.Forms;

namespace PracticalWork5
{
    public partial class Form1 : Form
    {
        private Button btnGenerate;
        private Label lblStatistics;
        private Panel containerPanel;
        private Random random = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            containerPanel.Controls.Clear();
            int totalElements = random.Next(5, 16);
            int buttonCount = 0;
            int textBoxCount = 0;
            int labelCount = 0;
            int currentX = 10;
            int currentY = 10;
            for (int i = 0; i < totalElements; i++)
            {
                Control dynamicControl;
                int controlType = random.Next(0, 3);

                switch (controlType)
                {
                    case 0:
                        buttonCount++;
                        dynamicControl = new Button();
                        dynamicControl.Text = $"Кнопка {buttonCount}";
                        break;

                    case 1:
                        textBoxCount++;
                        dynamicControl = new TextBox();
                        dynamicControl.Text = $"Ввод {textBoxCount}";
                        break;

                    case 2:
                    default:
                        labelCount++;
                        dynamicControl = new Label();
                        dynamicControl.Text = $"Метка {labelCount}";
                        dynamicControl.AutoSize = true;
                        break;
                }
                dynamicControl.Location = new Point(currentX, currentY);
                if (!(dynamicControl is Label))
                {
                    dynamicControl.Size = new Size(100, 23);
                }
                dynamicControl.Parent = containerPanel;
                currentX += 110;
                if (currentX + 110 > containerPanel.Width)
                {
                    currentX = 10;
                    currentY += 40; 
                }
            }
            lblStatistics.Text = $"Создано элементов: {totalElements}\n" +
                                 $"Кнопок (Button): {buttonCount} | " +
                                 $"Полей (TextBox): {textBoxCount} | " +
                                 $"Меток (Label): {labelCount}";
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            this.Text = "Практическая работа №5 — Вариант 9";
            this.Width = 600;
            this.Height = 500;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Controls.Clear();

            btnGenerate = new Button();
            btnGenerate.Text = "Сгенерировать элементы";
            btnGenerate.Location = new Point(15, 15);
            btnGenerate.Size = new Size(180, 35);
            btnGenerate.Click += BtnGenerate_Click;
            this.Controls.Add(btnGenerate);

            lblStatistics = new Label();
            lblStatistics.Text = "Статистика: элементы еще не созданы.";
            lblStatistics.Location = new Point(210, 15);
            lblStatistics.Size = new Size(360, 40);
            lblStatistics.Font = new Font("Arial", 9, FontStyle.Bold);
            this.Controls.Add(lblStatistics);

            containerPanel = new Panel();
            containerPanel.Location = new Point(15, 70);
            containerPanel.Size = new Size(554, 370);
            containerPanel.BorderStyle = BorderStyle.FixedSingle;
            containerPanel.AutoScroll = true; 
            this.Controls.Add(containerPanel);
        }
    }
}