using System.Windows;
using PolytechActive.ViewModels.Editors;

namespace PolytechActive.Views.Windows
{
    /// <summary>
    /// Логика взаимодействия для SpecialtyEditWindow.xaml
    /// </summary>
    public partial class SpecialtyEditWindow : Window
    {
        public SpecialtyEditWindow()
        {
            InitializeComponent();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Получаем доступ к нашей ViewModel редактора
            if (DataContext is SpecialtyEditorViewModel editor)
            {
                // Примечание: Метод ValidateAllProperties() является protected и не доступен здесь.
                // Но так как мы вызываем его в конструкторе ViewModel, и поля валидируются при изменении,
                // свойство HasErrors всегда актуально.

                // Проверяем, есть ли ошибки валидации
                if (editor.HasErrors)
                {
                    MessageBox.Show("Пожалуйста, исправьте ошибки ввода перед сохранением.\nПоля с ошибками выделены красным.",
                                    "Ошибка валидации",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                    return; // Не закрываем окно
                }

                // Если всё хорошо, переносим данные из ViewModel обратно в модель Entity Framework
                editor.ApplyChanges();

                // Устанавливаем положительный результат диалога.
                // Это действие автоматически закрывает модальное окно.
                DialogResult = true;
            }
        }
    }
}