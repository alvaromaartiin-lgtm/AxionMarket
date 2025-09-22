using System;
using System.Windows.Input;

namespace AxionMarket.Presentation.Wpf.Models;

public class NavigationItem
{
    public string Title { get; }
    public string Icon { get; }
    public Type ViewModelType { get; }
    public ICommand Command { get; set; }

    public NavigationItem(string title, string icon, Type viewModelType, ICommand? command = null)
    {
        Title = title;
        Icon = icon;
        ViewModelType = viewModelType;
        Command = command ?? new DummyCommand();
    }

    private class DummyCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        public bool CanExecute(object? parameter) => false;

        public void Execute(object? parameter)
        {
        }
    }
}
