using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net; // Обов'язково для FTP
using System.IO;  // Обов'язково для роботи з потоками

namespace Lab_30
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Можна залишити порожнім або задати дефолтний хост
            // tbHost.Text = "ftp://127.0.0.1/"; 
        }

        // КНОПКА: Підключитися (button1 у вашому дизайні)
        private void btnConnect_Click(object sender, EventArgs e)
        {
            FadList.Items.Clear(); // Очищуємо список перед оновленням
            try
            {
                // Створення запиту на отримання списку файлів
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(tbHost.Text);
                request.Credentials = new NetworkCredential(tbUser.Text, tbPass.Text);
                request.Method = WebRequestMethods.Ftp.ListDirectoryDetails;

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                using (Stream responseStream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(responseStream))
                {
                    while (!reader.EndOfStream)
                    {
                        FadList.Items.Add(reader.ReadLine());
                    }
                    MessageBox.Show(response.WelcomeMessage, "Сервер каже:");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка підключення: " + ex.Message);
            }
        }

        // КНОПКА: Завантажити на FTP
        private void btnUpload_Click(object sender, EventArgs e)
        {
            // Налаштування фільтрів для вибору файлів
            openFileDialog1.Filter = "Всі файли|*.*|Текстові файли|*.txt|Зображення|*.png;*.jpg";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Формуємо повний URL: Хост + шлях (/) + ім'я файлу
                    string serverUrl = tbHost.Text + tbUpload.Text + openFileDialog1.SafeFileName;

                    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(serverUrl);
                    request.Credentials = new NetworkCredential(tbUser.Text, tbPass.Text);
                    request.Method = WebRequestMethods.Ftp.UploadFile;

                    // Зчитуємо файл у масив байтів
                    byte[] fileContents = File.ReadAllBytes(openFileDialog1.FileName);
                    request.ContentLength = fileContents.Length;

                    using (Stream requestStream = request.GetRequestStream())
                    {
                        requestStream.Write(fileContents, 0, fileContents.Length);
                    }

                    MessageBox.Show(openFileDialog1.SafeFileName + " успішно завантажено!");
                    btnConnect_Click(null, null); // Автоматично оновлюємо список файлів
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка завантаження: " + ex.Message);
                }
            }
        }

        // КНОПКА: Створити каталог
        private void btnCreateDir_Click(object sender, EventArgs e)
        {
            // Перевірка, чи не порожнє поле з назвою папки
            if (string.IsNullOrWhiteSpace(tbNewDir.Text))
            {
                MessageBox.Show("Будь ласка, введіть назву каталогу!");
                return;
            }

            try
            {
                // 1. Формуємо адресу для нової папки
                // Беремо хост (ftp://127.0.0.1/) та додаємо назву з 5-го поля
                string uri = tbHost.Text + tbNewDir.Text;

                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(uri);
                request.Credentials = new NetworkCredential(tbUser.Text, tbPass.Text);

                // 2. Встановлюємо метод FTP "Створити каталог"
                request.Method = WebRequestMethods.Ftp.MakeDirectory;

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                {
                    MessageBox.Show($"Каталог '{tbNewDir.Text}' успішно створено!");

                    // 3. Оновлюємо список файлів, щоб побачити нову папку
                    btnConnect_Click(null, null);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при створенні каталогу: " + ex.Message);
            }
        }

        // Порожні методи (якщо вони залишилися після видалення старих подій)
        private void tbUser_TextChanged(object sender, EventArgs e) { }
        private void tbPass_TextChanged(object sender, EventArgs e) { }
        private void FadList_SelectedIndexChanged(object sender, EventArgs e) { }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}