using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Практика_4
{
    public partial class AddQuestionForm : Form
    {
        public string QuestionText { get; private set; }  //Текст вопроса
        public List<string> Options { get; private set; } //Варианты ответов
        public string[] CorrectAnswers { get; private set; } //Правильные варианты ответов
        public string SelectedImagePath { get; private set; } //Путь к изображению

        public AddQuestionForm()
        {
            InitializeComponent();
            button3.Click += button3_Click;
        }

        private void AddQuestionForm_Load(object sender, EventArgs e)
        {

        }



        // Кнопка - добавить новый вопрос
        private void button1_Click(object sender, EventArgs e)
        {
            QuestionText = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(QuestionText))
            {
                MessageBox.Show("Введите текст вопроса!", "Ошибка");
                return;
            }

            // Разбиваем варианты ответов по запятым
            var optionsPart = textBox2.Text.Split(new[] {','}) 
                .Select(s => s.Trim())
                .ToList();

            if (optionsPart.Count == 0)
            {
                MessageBox.Show("Введите хотя бы один вариант ответа!", "Ошибка");
                return;
            }

            var correctAnswers = checkedListBox1.CheckedItems.Cast<string>().ToArray();

            if (correctAnswers.Length == 0)
            {
                MessageBox.Show("Выберите хотя бы один правильный ответ!", "Ошибка");
                return;
            }

            Options = optionsPart;
            CorrectAnswers = correctAnswers;

            this.DialogResult = DialogResult.OK;
            this.Close();

        }


        // Кнопка - отмена
        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            var options = textBox2.Text.Split(new[] {','})
                .Select(s => s.Trim())
                .ToList();

            checkedListBox1.Items.Clear();
            checkedListBox1.Items.AddRange(options.ToArray());
        }



        // Кнопка - добавить изображение
        private void button3_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
           
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                openFileDialog.Title = "Выберите изображение для вопроса";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string imagePath = openFileDialog.FileName;

                    if (File.Exists(imagePath))
                    {
                        pictureBox1.Image = Image.FromFile(imagePath);
                        pictureBox1.SizeMode = PictureBoxSizeMode.Zoom; 

                        SelectedImagePath = imagePath;
                    }
                    else
                    {
                        MessageBox.Show("Файл не найден!", "Ошибка");
                    }
                }
            }
        }




    }
}
