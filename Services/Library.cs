using System.Collections.ObjectModel;
using BookReaderTracking.Models;
using System.Linq;

namespace BookReaderTracking.Services
{
    public class LibraryService
    {
        public ObservableCollection<Book> Books { get; } =
        [
            new()
            {
                Title = "a",
                Author = "b",
                CurrentPage = 123,
                ReadingStatus = ReadingStatusType.notRead
            }
        ]; //коллекция книг

//статистика
        public int TotalBooks => Books.Count;

        public int TotalReadBooks =>
            Books.Count(b =>
                b.ReadingStatus == ReadingStatusType.read); //общее количество книг не хранится отдельно, а вычисляется 
    }
}