using Avalonia.Controls;
using BookReaderTracking.ViewModels;

namespace BookReaderTracking.Views
{
    public partial class BookCard : ContentPage
    {
        public BookCard()
        {
            InitializeComponent();
            DataContext = new BookCardViewModel();
        }
    }
}
