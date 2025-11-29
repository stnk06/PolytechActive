using System.Windows;
using PolytechActive.ViewModels.Editors;

namespace PolytechActive.Views.Windows
{
    /// <summary>
    /// Логика взаимодействия для StudentGroupEditWindow.xaml
    /// </summary>
    public partial class StudentGroupEditWindow : Window
    {
        public StudentGroupEditWindow()
        {
            InitializeComponent();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is StudentGroupEditorViewModel editor)
            {
                // Удалено: editor.ValidateAllProperties(); 
                // Этот метод protected и недоступен здесь. Валидация уже запущена в конструкторе ViewModel,
                // и свойство HasErrors содержит актуальное состояние.

                if (editor.HasErrors)
                {
                    MessageBox.Show("Пожалуйста, заполните название группы и выберите специальность.",
                                    "Ошибка валидации",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                    return;
                }

                // Переносим данные из ViewModel обратно в модель
                editor.ApplyChanges();

                // Закрываем окно с положительным результатом
                DialogResult = true;
            }
        }
    }
}