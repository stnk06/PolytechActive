using CommunityToolkit.Mvvm.ComponentModel;

namespace PolytechActive.ViewModels
{

    public partial class ViewModelBase : ObservableObject
    {
        [ObservableProperty]
        private string _title = "Polytech Active";
        [ObservableProperty]
        private bool _isBusy;
    }
}