using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Linq;
using BookReaderTracking.Models;
using BookReaderTracking.Services;

namespace BookReaderTracking.ViewModels
{
    public partial class BookListViewModel : ObservableObject
    {
        //в конструктор передается mainwindow vm и book list модет использовать его методы 
        private readonly MainWindowViewModel _mainVM;

        public ObservableCollection<Book> VisibleBooks { get; }

        public BookListViewModel(LibraryService sharedBooks, MainWindowViewModel mainVM)
        {
            VisibleBooks = sharedBooks.Books;
            _mainVM = mainVM;
        }

        [ObservableProperty] private Book _selectedBook;

        public double ReadingPercentage =>
            VisibleBooks.Count == 0
                ? 0
                : (double)VisibleBooks.Count(b => b.ReadingStatus == ReadingStatusType.read) / VisibleBooks.Count *
                  100; //вычисляемое свойство процент прочтения

        [RelayCommand]
        public void EditBook(Book book) => _mainVM.EditBook(book);

        [RelayCommand]
        public void DeleteBook(Book book) => _mainVM.DeleteBook(book);
    }
}
