using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using PolytechActive.Models;

namespace PolytechActive.ViewModels.Editors
{

    public partial class StudentGroupEditorViewModel : ObservableValidator
    {
        private readonly StudentGroup _model;

        public StudentGroupEditorViewModel(StudentGroup group, List<Specialty> availableSpecialties)
        {
            _model = group;
            AvailableSpecialties = availableSpecialties;

            _groupName = group.GroupName;

            if (group.SpecialtyId != 0)
            {
                _selectedSpecialty = AvailableSpecialties.FirstOrDefault(s => s.SpecialtyId == group.SpecialtyId);
            }
            else if (AvailableSpecialties.Any())
            {

            }

            ValidateAllProperties();
        }

        public List<Specialty> AvailableSpecialties { get; }


        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Необходимо выбрать специальность")]
        private Specialty? _selectedSpecialty;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Название группы обязательно")]
        [MinLength(2, ErrorMessage = "Минимум 2 символа")]
        private string _groupName = string.Empty;

        public void ApplyChanges()
        {
            _model.GroupName = GroupName;

            if (SelectedSpecialty != null)
            {
                _model.SpecialtyId = SelectedSpecialty.SpecialtyId;
                _model.Specialty = SelectedSpecialty;
            }
        }
    }
}