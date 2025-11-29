using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using PolytechActive.Models;

namespace PolytechActive.ViewModels.Editors
{
    public partial class StudentEditorViewModel : ObservableValidator
    {
        private readonly Student _model;

        public StudentEditorViewModel(Student student, List<StudentGroup> groups)
        {
            _model = student;
            AvailableGroups = groups;

            _lastName = student.LastName;
            _firstName = student.FirstName;
            _middleName = student.MiddleName ?? string.Empty;

            _birthDate = student.BirthDate == default
                ? DateTime.Today.AddYears(-16)
                : student.BirthDate.ToDateTime(TimeOnly.MinValue);

            _phoneNumber = student.PhoneNumber ?? string.Empty;
            _email = student.Email ?? string.Empty;
            _photoPath = student.PhotoPath;

            if (student.GroupId != 0)
            {
                _selectedGroup = AvailableGroups.FirstOrDefault(g => g.GroupId == student.GroupId);
            }

            ValidateAllProperties();
        }

        public List<StudentGroup> AvailableGroups { get; }

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Фамилия обязательна")]
        [RegularExpression(@"^[^0-9]*$", ErrorMessage = "Фамилия не должна содержать цифр")]
        private string _lastName = string.Empty;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Имя обязательно")]
        [RegularExpression(@"^[^0-9]*$", ErrorMessage = "Имя не должно содержать цифр")]
        private string _firstName = string.Empty;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [RegularExpression(@"^[^0-9]*$", ErrorMessage = "Отчество не должно содержать цифр")]
        private string _middleName = string.Empty;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Дата рождения обязательна")]
        [PastDate(ErrorMessage = "Дата рождения не может быть в будущем")]
        private DateTime? _birthDate;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [RegularExpression(@"^\+7\(\d{3}\)\d{3}-\d{2}-\d{2}$", ErrorMessage = "Формат: +7(XXX)XXX-XX-XX")]
        private string _phoneNumber = string.Empty;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [RegularExpression(@"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$", ErrorMessage = "Некорректный Email (пример: user@mail.ru)")]
        private string _email = string.Empty;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Необходимо выбрать группу")]
        private StudentGroup? _selectedGroup;

        [ObservableProperty]
        private string? _photoPath;

        [RelayCommand]
        private void SelectPhoto()
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    string imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "StudentPhotos");
                    if (!Directory.Exists(imagesDir))
                    {
                        Directory.CreateDirectory(imagesDir);
                    }

                    string extension = Path.GetExtension(openFileDialog.FileName);
                    string newFileName = $"{Guid.NewGuid()}{extension}";
                    string destinationPath = Path.Combine(imagesDir, newFileName);

                    File.Copy(openFileDialog.FileName, destinationPath, true);

                    PhotoPath = destinationPath;
                }
                catch (Exception)
                {
                }
            }
        }

        [RelayCommand]
        private void RemovePhoto()
        {
            PhotoPath = null;
        }

        public void Validate()
        {
            ValidateAllProperties();
        }

        public void ApplyChanges()
        {
            _model.LastName = LastName;
            _model.FirstName = FirstName;
            _model.MiddleName = MiddleName;

            if (BirthDate.HasValue)
            {
                _model.BirthDate = DateOnly.FromDateTime(BirthDate.Value);
            }
            else
            {
                _model.BirthDate = DateOnly.FromDateTime(DateTime.Today);
            }

            _model.PhoneNumber = PhoneNumber;
            _model.Email = Email;
            _model.PhotoPath = PhotoPath;

            if (SelectedGroup != null)
            {
                _model.GroupId = SelectedGroup.GroupId;
                _model.Group = SelectedGroup;
            }
        }
    }

    public class PastDateAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is DateTime dt)
            {
                return dt <= DateTime.Now;
            }
            return true;
        }
    }
}