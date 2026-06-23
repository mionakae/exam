using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using Avalonia.Controls;
using BookReaderTracking.Views;
using BookReaderTracking.Models;
using BookReaderTracking.Services;

namespace BookReaderTracking.ViewModels
{
    public partial class MainWindowViewModel : ObservableObject
    { //управление текущим видом
        public LibraryService LibraryService { get; }
        public BookListViewModel BookListVM { get; }

        public MainWindowViewModel(LibraryService libraryService)
        {
            LibraryService = libraryService;
            BookListVM = new BookListViewModel(LibraryService.Books, this);
            CurrentView = new BookList { DataContext = BookListVM }; //всегда сначала показывает экран список книг
        }

        private object _currentView;
        public object CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        [RelayCommand]
        private void OpenStatistics() //открыть статистику
        { //создание statisticsview
            CurrentView = new StatisticsView
            {
                DataContext = new StatisticsViewModel(LibraryService, BackCommand)
            };
        }

        [RelayCommand]
        private void OpenBookCard() //для экрана карточка книги
        {
            CurrentView = new BookCard { 
                DataContext = new BookCardViewModel() 
                };
        }

        [RelayCommand]
        private void AddBook() //добавить книгу открывает релактор книги (bookeditor)
        {
            var editor = new BookEditor(this);
            editor.Show();
        }

        [RelayCommand]
        private void Back()
        {
            CurrentView = new BookList { DataContext = BookListVM };
        }

        [RelayCommand]
        public void DeleteBook(Book book)
        {
            if (book != null)
                LibraryService.Books.Remove(book);
        }

        [RelayCommand]
        //редактирование
        public void EditBook(Book book)
        {
            if (book == null) return;
            var window = new BookEditor(this);
            var vm = window.DataContext as BookEditorViewModel;
            if (vm != null)
            { //заполнение данных выбранной книги
                vm.Title = book.Title;
                vm.Author = book.Author;
                vm.TotalPagesAmount = book.TotalPagesAmount;
                vm.CurrentPage = book.CurrentPage;
                vm.Note = book.Note;
                vm.ReadingStatus = book.ReadingStatus;
                vm.EditedBook = book;
            }
            window.Show();
        }
    }
}
