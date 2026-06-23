using System;
using Avalonia.Controls;
using BookReaderTracking.Models;

namespace BookReaderTracking.Models
{
    public class Book
    {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;

        public int TotalPagesAmount { get; set; }
        public int CurrentPage { get; set; }

        public string Note { get; set; } = string.Empty;

        public ReadingStatusType ReadingStatus {get; set; }
    
    }
}