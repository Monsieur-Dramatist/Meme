using MemeApp.Model;

using Shared;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace MemeApp.WinForms
{
    /// <summary>
    /// Оконное представление (View) для работы с мемами.
    /// Реализует интерфейс IView для взаимодействия с Presenter.
    /// </summary>
    public partial class Form1 : Form, IView
    {
        /// <summary>
        /// Конструктор формы. Подписывает элементы управления на генерацию событий
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            button1.Click += Button1_Click;
            button5.Click += Button5_Click;
            button2.Click += Button2_Click;
            button3.Click += Button3_Click;
            button4.Click += Button4_Click;
            this.Load += Form1_Load;
        }

        event Action? IView.AddMemeRequested
        {
            add
            {
                throw new NotImplementedException();
            }

            remove
            {
                throw new NotImplementedException();
            }
        }

        event Action? IView.DeleteMemeRequested
        {
            add
            {
                throw new NotImplementedException();
            }

            remove
            {
                throw new NotImplementedException();
            }
        }

        event Action? IView.UpdateMemeRequested
        {
            add
            {
                throw new NotImplementedException();
            }

            remove
            {
                throw new NotImplementedException();
            }
        }

        event Action? IView.FilterActualRequested
        {
            add
            {
                throw new NotImplementedException();
            }

            remove
            {
                throw new NotImplementedException();
            }
        }

        event Action? IView.FilterCategoryRequested
        {
            add
            {
                throw new NotImplementedException();
            }

            remove
            {
                throw new NotImplementedException();
            }
        }


        /// <summary>
        /// Генерирует событие добавления мема
        /// </summary>
        private void Button1_Click(object sender, EventArgs e)
        {
            AddMemeClicked?.Invoke();
        }

        /// <summary>
        /// Генерирует событие обновления мема
        /// </summary>
        private void Button5_Click(object sender, EventArgs e)
        {
            UpdateMemeClicked?.Invoke();
        }

        /// <summary>
        /// Генерирует событие удаления мема
        /// </summary>
        private void Button2_Click(object sender, EventArgs e)
        {
            DeleteMemeClicked?.Invoke();
        }

        /// <summary>
        /// Генерирует событие фильтрации по актуальности
        /// </summary>
        private void Button3_Click(object sender, EventArgs e)
        {
            FilterActualClicked?.Invoke();
        }

        /// <summary>
        /// Генерирует событие фильтрации по категории
        /// </summary>
        private void Button4_Click(object sender, EventArgs e)
        {
            FilterCategoryClicked?.Invoke();
        }

        /// <summary>
        /// Генерирует событие загрузки формы
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            Loaded?.Invoke();
        }


        /// <summary>
        /// Получает название мема из текстового поля
        /// </summary>
        public string MemeName => txtTitle.Text;

        /// <summary>
        /// Получает выбранную категорию из выпадающего списка
        /// </summary>
        public string MemeCategory => txtCategory.Text;

        /// <summary>
        /// Получает значение чекбокса актуальности
        /// </summary>
        public bool IsActual => chkActual.Checked;

        /// <summary>
        /// Получает идентификатор выбранного в таблице мема
        /// </summary>
        /// <summary>Получает идентификатор выбранного в таблице мема.</summary>
        public int SelectedMemeId
        {
            get
            {
                // Если ни одна строка не выбрана, возвращаем 0
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    return 0;
                }

                // Берем выбранную строку, достаем из нее объект мема и возвращаем его ID
                var selectedMeme = (MemeDto)dataGridView1.SelectedRows[0].DataBoundItem;
                return selectedMeme.Id;
            }
        }

        string IView.InputName => throw new NotImplementedException();

        string IView.InputCategory => throw new NotImplementedException();

        bool IView.InputIsActual => throw new NotImplementedException();

        int IView.InputId => throw new NotImplementedException();

        public event Action AddMemeClicked;
        public event Action UpdateMemeClicked;
        public event Action DeleteMemeClicked;
        public event Action FilterActualClicked;
        public event Action FilterCategoryClicked;
        public event Action Loaded;

        /// <summary>
        /// Отображает список мемов в таблице.
        /// </summary>
        public void DisplayMemes(List<MemeDto> memes)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = memes;
        }

        /// <summary>
        /// Заполняет выпадающий список доступными категориями.
        /// </summary>
        public void DisplayCategories(List<string> categories)
        {
            txtCategory.DataSource = categories;
        }

        /// <summary>
        /// Показывает всплывающее сообщение пользователю.
        /// </summary>
        public void ShowMessage(string message)
        {
            MessageBox.Show(message, "Уведомление", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Очищает поля ввода после успешного действия.
        /// </summary>
        public void ClearInputs()
        {
            txtTitle.Clear();
            chkActual.Checked = false;
        }

        /// <summary>
        /// Обработчик выбора строки в таблице. Заполняет поля и загружает картинку.
        /// </summary>
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var meme = (MemeDto)dataGridView1.SelectedRows[0].DataBoundItem;
                txtTitle.Text = meme.Name;
                txtCategory.Text = meme.Category;
                chkActual.Checked = meme.IsActual;

                string imagePath = System.IO.Path.Combine(Application.StartupPath, "Images", $"{meme.Name}.jpg");
                if (System.IO.File.Exists(imagePath))
                    LoadMemeImage(imagePath);
                else
                    ClearPictureBox();
            }
        }

        /// <summary>
        /// Загружает изображение из файла в PictureBox.
        /// </summary>
        private void LoadMemeImage(string path)
        {
            ClearPictureBox();
            using (var stream = new System.IO.FileStream(path, System.IO.FileMode.Open, System.IO.FileAccess.Read))
            {
                pictureBox1.Image = Image.FromStream(stream);
            }
        }

        /// <summary>
        /// Очищает PictureBox и освобождает ресурсы изображения.
        /// </summary>
        private void ClearPictureBox()
        {
            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.Dispose();
                pictureBox1.Image = null;
            }
        }

        /// <summary>
        /// Обработчик клика по картинке. Открывает диалог выбора файла.
        /// </summary>
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var selectedMeme = (MemeDto)dataGridView1.SelectedRows[0].DataBoundItem;

                if (selectedMeme != null)
                {
                    txtTitle.Text = selectedMeme.Name;
                    txtCategory.Text = selectedMeme.Category;
                    chkActual.Checked = selectedMeme.IsActual;

                    string imagePath = System.IO.Path.Combine(Application.StartupPath, "Images", $"{selectedMeme.Name}.jpg");

                    if (System.IO.File.Exists(imagePath))
                    {
                        LoadMemeImage(imagePath);
                    }
                    else
                    {
                        ClearPictureBox();
                    }
                }
            }
        }

        /// <summary>
        /// Переименовывает файл картинки при изменении названия мема.
        /// </summary>
        private void RenameMemeImage(string oldName, string newName)
        {
            try
            {
                string imagesFolder = System.IO.Path.Combine(Application.StartupPath, "Images");
                string oldPath = System.IO.Path.Combine(imagesFolder, $"{oldName}.jpg");
                string newPath = System.IO.Path.Combine(imagesFolder, $"{newName}.jpg");

                if (System.IO.File.Exists(oldPath))
                {
                    ClearPictureBox();

                    System.IO.File.Move(oldPath, newPath, true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось переименовать файл картинки: {ex.Message}", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        void IView.ShowMenu()
        {
            throw new NotImplementedException();
        }

        void IView.ShowMemes(List<MemeDto> memes)
        {
            throw new NotImplementedException();
        }

        void IView.ShowCategoryDistribution(Dictionary<string, int> gisto)
        {
            throw new NotImplementedException();
        }
    }
}