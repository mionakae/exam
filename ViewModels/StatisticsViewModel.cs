using BookReaderTracking.Services;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BookReaderTracking.ViewModels
{
    public partial class StatisticsViewModel : ObservableObject
    {
        public StatisticsViewModel(LibraryService library, ICommand backCommand)
        {
            _library = library;
            BackCommand = backCommand;
        }

        private readonly LibraryService _library;
        public int TotalBooks => _library.TotalBooks;
        public int TotalReadBooks => _library.TotalReadBooks;
        public ICommand BackCommand { get; }
    }
}
