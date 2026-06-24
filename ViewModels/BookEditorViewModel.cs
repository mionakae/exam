using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using Avalonia.Controls;
using BookReaderTracking.Models;
using BookReaderTracking.Services;

namespace BookReaderTracking.ViewModels
{
    public partial class BookEditorViewModel : ObservableObject
    {
        private readonly Window _window;
        private readonly LibraryService _library;

        public BookEditorViewModel(LibraryService library, Window window)
        {
            _window = window;
            _library = library;
        }

        [ObservableProperty] private string title;
        [ObservableProperty] private string author;
        [ObservableProperty] private int totalPagesAmount;
        [ObservableProperty] private int currentPage;
        [ObservableProperty] private string note;
        [ObservableProperty] private ReadingStatusType readingStatus = ReadingStatusType.notRead;
        [ObservableProperty] private string statusMessage;

        public ReadingStatusType[] ReadingStatuses { get; } = Enum.GetValues<ReadingStatusType>();
        public Book EditedBook { get; set; }

        [RelayCommand]
        private void Save()
        {
            if (string.IsNullOrWhiteSpace(Title))
            {
                StatusMessage = "Введите название книги";
                return;
            }

            StatusMessage = null;

            if (EditedBook != null)
            {
                EditedBook.Title = Title;
                EditedBook.Author = Author;
                EditedBook.TotalPagesAmount = TotalPagesAmount;
                EditedBook.CurrentPage = CurrentPage;
                EditedBook.Note = Note;
                EditedBook.ReadingStatus = ReadingStatus;
            }
            else
            {
                var newBook = new Book
                {
                    Title = Title,
                    Author = Author,
                    TotalPagesAmount = TotalPagesAmount,
                    CurrentPage = CurrentPage,
                    Note = Note,
                    ReadingStatus = ReadingStatus
                };
                _library.Books.Add(newBook);
            }

            _window.Close(); 
        }
    }
}
