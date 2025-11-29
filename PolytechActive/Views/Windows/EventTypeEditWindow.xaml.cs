using System.Windows;
using PolytechActive.ViewModels.Editors;

namespace PolytechActive.Views.Windows
{
    /// <summary>
    /// Логика взаимодействия для EventTypeEditWindow.xaml
    /// </summary>
    public partial class EventTypeEditWindow : Window
    {
        public EventTypeEditWindow()
        {
            InitializeComponent();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is EventTypeEditorViewModel editor)
            {
                // Валидация уже запущена во ViewModel
                if (editor.HasErrors)
                {
                    MessageBox.Show("Пожалуйста, укажите корректное название вида мероприятия.",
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