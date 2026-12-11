using MemeApp.Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MemeApp.WinForms
{
    /// <summary>
    /// Оконное представление для работы с мемами. Отвечает только за отображение данных и сбор ввода от пользователя
    /// </summary>
    public partial class Form1 : Form, IView
    {
        /// <summary>
        /// Событие: форма загружена и готова к работе
        /// </summary>
        public event Action? Loaded;

        /// <summary>
        /// Событие: пользователь запросил добавление мема
        /// </summary>
        public event Action? AddMemeRequested;

        /// <summary>
        /// Событие: пользователь запросил удаление мема
        /// </summary>
        public event Action? DeleteMemeRequested;

        /// <summary>
        /// Событие: пользователь запросил обновление мема
        /// </summary>
        public event Action? UpdateMemeRequested;

        /// <summary>
        /// Событие: пользователь запросил фильтр по актуальности
        /// </summary>
        public event Action? FilterActualRequested;

        /// <summary>
        /// Событие: пользователь запросил фильтр по категории
        /// </summary>
        public event Action? FilterCategoryRequested;

        /// <summary>
        /// Конструктор формы. Подписывает элементы управления на генерацию событий и связывает их с логикой Презентера
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            // Подписка на события кнопок
            button1.Click += (s, e) => AddMemeRequested?.Invoke();
            button5.Click += (s, e) => UpdateMemeRequested?.Invoke();
            button2.Click += (s, e) => DeleteMemeRequested?.Invoke();
            button3.Click += (s, e) => FilterActualRequested?.Invoke();
            button4.Click += (s, e) => FilterCategoryRequested?.Invoke();

            // Событие загрузки формы
            this.Load += (s, e) => Loaded?.Invoke();

            // Подписка на выбор строки в таблице (для отображения картинки)
            dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;
        }

        /// <summary>
        /// Собирает данные из полей ввода и возвращает их в виде DTO
        /// </summary>
        /// <returns>Объект MemeDto с введенными данными.</returns>
        public MemeDto GetInputMemeData()
        {
            return new MemeDto
            {
                // ID здесь не устанавливаем (оставляем 0). 
                // При обновлении ID берется из выделенной строки через GetSelectedMemeId().
                Name = txtTitle.Text,
                Category = txtCategory.Text,
                IsActual = chkActual.Checked
            };
        }

        /// <summary>
        /// Возвращает идентификатор мема, выбранного в таблице
        /// </summary>
        /// <returns>ID мема или 0, если ничего не выбрано.</returns>
        public int GetSelectedMemeId()
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var selectedMeme = (MemeDto)dataGridView1.SelectedRows[0].DataBoundItem;
                return selectedMeme.Id;
            }
            return 0;
        }

        /// <summary>
        /// Возвращает выбранную пользователем категорию
        /// </summary>
        /// <returns>Строка с названием категории.</returns>
        public string GetSelectedCategory()
        {
            return txtCategory.Text;
        }



        /// <summary>
        /// Отображает список мемов в таблице
        /// </summary>
        /// <param name="memes">Список DTO мемов</param>
        public void DisplayMemes(List<MemeDto> memes)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = memes;
        }

        /// <summary>
        /// Заполняет выпадающий список доступными категориями
        /// </summary>
        /// <param name="categories">Список названий категорий</param>
        public void DisplayCategories(List<string> categories)
        {
            txtCategory.DataSource = categories;
        }

        /// <summary>
        /// Отображает статистику распределения мемов
        /// </summary>
        public void ShowCategoryDistribution(Dictionary<string, int> gisto)
        {
            // Пока не реализовано в UI, можно оставить пустым.
        }

        /// <summary>
        /// Показывает информационное сообщение пользователю
        /// </summary>
        public void ShowMessage(string message)
        {
            MessageBox.Show(message, "Уведомление", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Показывает сообщение об ошибке пользователю
        /// </summary>
        public void ShowError(string error)
        {
            MessageBox.Show(error, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>
        /// Очищает поля ввода после успешного действия
        /// </summary>
        public void ClearInputs()
        {
            txtTitle.Clear();
            chkActual.Checked = false;
        }

        /// <summary>
        /// Заполняет поля ввода и загружает соответствующую картинку мема.
        /// </summary>
        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var selectedMeme = (MemeDto)dataGridView1.SelectedRows[0].DataBoundItem;

                txtTitle.Text = selectedMeme.Name;
                txtCategory.Text = selectedMeme.Category;
                chkActual.Checked = selectedMeme.IsActual;


                string imagePath = System.IO.Path.Combine(Application.StartupPath, "Images", $"{selectedMeme.Name}.jpg");

                if (System.IO.File.Exists(imagePath))
                {
                    if (pictureBox1.Image != null)
                    {
                        pictureBox1.Image.Dispose();
                    }
                    pictureBox1.Image = Image.FromFile(imagePath);
                }
                else
                {

                    if (pictureBox1.Image != null)
                    {
                        pictureBox1.Image.Dispose();
                        pictureBox1.Image = null;
                    }
                }
            }
        }
        /// <summary>
        /// Отображает меню представления (не используется в оконном режиме).
        /// </summary>
        public void ShowMenu()
        {
        }

        /// <summary>
        /// Отображает переданный список мемов в таблице представления.
        /// </summary>
        /// <param name="memes">Список DTO мемов для отображения.</param>
        public void ShowMemes(List<MemeDto> memes)
        {
            DisplayMemes(memes);
        }

        /// <summary>
        /// Возвращает или задаёт введённое название мема.
        /// </summary>
        public string InputName
        {
            get => txtTitle.Text;
            set => txtTitle.Text = value;
        }

        /// <summary>
        /// Возвращает или задаёт выбранную или введённую категорию мема.
        /// </summary>
        public string InputCategory
        {
            get => txtCategory.Text;
            set => txtCategory.Text = value;
        }

        /// <summary>
        /// Возвращает или задаёт признак актуальности мема.
        /// </summary>
        public bool InputIsActual
        {
            get => chkActual.Checked;
            set => chkActual.Checked = value;
        }

        /// <summary>
        /// Возвращает идентификатор выбранного в таблице мема или 0, если строка не выбрана.
        /// </summary>
        public int InputId => GetSelectedMemeId();

    }
}