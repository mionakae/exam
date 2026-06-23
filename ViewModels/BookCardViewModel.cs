using System.Collections.ObjectModel;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BookReaderTracking.ViewModels
{
    public partial class BookCardViewModel : ObservableObject
    {
        public string DetailedInfo { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
        public int CurrentPage { get; set; }
    }
}