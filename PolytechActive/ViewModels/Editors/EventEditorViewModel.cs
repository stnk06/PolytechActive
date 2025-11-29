using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.EntityFrameworkCore.Diagnostics;
using PolytechActive.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace PolytechActive.ViewModels.Editors
{

    public partial class EventEditorViewModel : ObservableValidator
    {
        private readonly Event _model;

        public EventEditorViewModel(Event eventItem, List<EventType> eventTypes)
        {
            _model = eventItem;
            AvailableEventTypes = eventTypes;

            _eventName = eventItem.EventName;
            _eventDate = eventItem.EventDate == default ? DateTime.Now : eventItem.EventDate;
            _location = eventItem.Location ?? string.Empty;
            _description = eventItem.Description ?? string.Empty;

            if (eventItem.EventTypeId != 0)
            {
                _selectedEventType = AvailableEventTypes.FirstOrDefault(et => et.EventTypeId == eventItem.EventTypeId);
            }
            else if (AvailableEventTypes.Any())
            {
            }

            ValidateAllProperties();
        }

        public List<EventType> AvailableEventTypes { get; }

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Название мероприятия обязательно")]
        private string _eventName = string.Empty;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Дата проведения обязательна")]
        [FutureDate(ErrorMessage = "Дата не может быть в прошлом")]
        private DateTime? _eventDate;

        [ObservableProperty]
        private string _location = string.Empty;

        [ObservableProperty]
        private string _description = string.Empty;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Тип мероприятия обязателен")]
        private EventType? _selectedEventType;

        public void Validate()
        {
            ValidateAllProperties();
        }

        public void ApplyChanges()
        {
            _model.EventName = EventName;
            _model.EventDate = EventDate ?? DateTime.Now;
            _model.Location = Location;
            _model.Description = Description;

            if (SelectedEventType != null)
            {
                _model.EventTypeId = SelectedEventType.EventTypeId;
                _model.EventType = SelectedEventType;
            }
        }
    }

    public class FutureDateAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is DateTime dt)
            {
                return dt.Date >= DateTime.Now.Date;
            }
            return true;
        }
    }
}