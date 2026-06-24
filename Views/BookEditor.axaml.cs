using Avalonia.Controls;
using BookReaderTracking.Services;
using BookReaderTracking.ViewModels;

namespace BookReaderTracking.Views
{
    public partial class BookEditor : Window
    {
        public BookEditor(LibraryService library)
        {
            InitializeComponent();
            DataContext = new BookEditorViewModel(library, this);
        }
    }
}
