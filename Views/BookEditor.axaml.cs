using Avalonia.Controls;
using Avalonia.Interactivity;
using BookReaderTracking.ViewModels;

namespace BookReaderTracking.Views
{
    public partial class BookEditor : Window
    {
        public BookEditor(MainWindowViewModel main)
        {
            InitializeComponent();
            DataContext = new BookEditorViewModel(main, this);
        }
    }
}
