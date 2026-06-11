using Lab9MK.Models;
using Lab9MK.Services.Navigation;
using Lab9MK.ViewModels;
using System.Windows.Input;

namespace Lab9MK.ViewModels
{
    public class ShellViewModel : ObservableObject
    {
        private readonly INavigationService _nav;

        private object? _currentViewModel;
        public object? CurrentViewModel
        {
            get => _currentViewModel;
            set => Set(ref _currentViewModel, value);
        }

        public ICommand ShowContactsCommand { get; }
        public ICommand ShowAboutCommand { get; }

        public ShellViewModel(INavigationService nav)
        {
            _nav = nav;

            ShowContactsCommand = new RelayCommand(() =>
                CurrentViewModel = _nav.NavigateTo<ContactsListViewModel>());

            ShowAboutCommand = new RelayCommand(() =>
                CurrentViewModel = _nav.NavigateTo<AboutViewModel>());

            CurrentViewModel = _nav.NavigateTo<ContactsListViewModel>();
        }
    }
}