using Avalonia.Controls;
using System;
using BookReaderTracking.ViewModels;
using Avalonia.Markup.Xaml;

namespace BookReaderTracking.Views{

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
}
}