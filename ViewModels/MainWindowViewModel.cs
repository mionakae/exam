using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using Avalonia.Controls;
using BookReaderTracking.Views;
using BookReaderTracking.Models;
using BookReaderTracking.Services;

namespace BookReaderTracking.ViewModels
{
    public partial class MainWindowViewModel : ObservableObject
    {
        //управление текущим видом
        private LibraryService _libraryService { get; }

        public MainWindowViewModel(LibraryService libraryService)
        {
            _libraryService = libraryService;

            CurrentView = new BookList
            {
                DataContext = new BookListViewModel(_libraryService, this)
            }; //всегда сначала показывает экран список книг
        }

        private object _currentView;

        public object CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        [RelayCommand]
        private void OpenStatistics() //открыть статистику
        {
            //создание statisticsview
            CurrentView = new StatisticsView
            {
                DataContext = new StatisticsViewModel(_libraryService, BackCommand)
            };
        }

        [RelayCommand]
        private void OpenBookCard() //для экрана карточка книги
        {
            CurrentView = new BookCard
            {
                DataContext = new BookCardViewModel()
            };
        }

        [RelayCommand]
        private void AddBook() //добавить книгу открывает релактор книги (bookeditor)
        {
            var editor = new BookEditor(_libraryService);
            editor.Show();
        }

        [RelayCommand]
        private void Back()
        {
            CurrentView = new BookList { DataContext = new BookListViewModel(_libraryService, this) };
        }

        [RelayCommand]
        public void DeleteBook(Book book)
        {
            if (book != null)
                _libraryService.Books.Remove(book);
        }

        [RelayCommand]
        //редактирование
        public void EditBook(Book book)
        {
            if (book == null) return;
            var window = new BookEditor(_libraryService);
            var vm = window.DataContext as BookEditorViewModel;
            if (vm != null)
            {
                //заполнение данных выбранной книги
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
