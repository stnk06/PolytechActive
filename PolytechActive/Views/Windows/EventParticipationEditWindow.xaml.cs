using System.Windows;
using PolytechActive.ViewModels.Editors;

namespace PolytechActive.Views.Windows
{
    public partial class EventParticipationEditWindow : Window
    {
        public EventParticipationEditWindow()
        {
            InitializeComponent();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is EventParticipationEditorViewModel editor)
            {
                if (editor.HasErrors)
                {
                    MessageBox.Show("Пожалуйста, заполните все поля (Студент, Мероприятие, Роль).",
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