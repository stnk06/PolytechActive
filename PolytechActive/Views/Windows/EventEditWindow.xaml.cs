using System.Windows;
using PolytechActive.ViewModels.Editors;

namespace PolytechActive.Views.Windows
{
    public partial class EventEditWindow : Window
    {
        public EventEditWindow()
        {
            InitializeComponent();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is EventEditorViewModel editor)
            {
                editor.Validate();

                if (editor.HasErrors)
                {
                    MessageBox.Show("Пожалуйста, исправьте ошибки ввода:\n- Проверьте заполнение обязательных полей\n- Дата не должна быть в прошлом",
                                    "Ошибка валидации",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                    return;
                }

                editor.ApplyChanges();
                DialogResult = true;
            }
        }
    }
}