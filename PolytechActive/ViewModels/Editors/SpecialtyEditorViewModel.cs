using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using PolytechActive.Models;

namespace PolytechActive.ViewModels.Editors
{

    public partial class SpecialtyEditorViewModel : ObservableValidator
    {
        private readonly Specialty _model;

        public SpecialtyEditorViewModel(Specialty specialty)
        {
            _model = specialty;
            _specialtyName = specialty.SpecialtyName;
            _code = specialty.Code;
            ValidateAllProperties();
        }

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Название специальности обязательно")]
        [MinLength(5, ErrorMessage = "Название слишком короткое (минимум 5 символов)")]
        private string _specialtyName = string.Empty;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Код специальности обязателен")]
        [RegularExpression(@"^\d{2}\.\d{2}\.\d{2}$", ErrorMessage = "Формат кода должен быть XX.XX.XX (напр. 09.02.07)")]
        private string _code = string.Empty;


        public void ApplyChanges()
        {
            _model.SpecialtyName = SpecialtyName;
            _model.Code = Code;
        }
    }
}