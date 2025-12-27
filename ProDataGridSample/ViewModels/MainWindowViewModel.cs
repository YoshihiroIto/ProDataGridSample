using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ProDataGridSample.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public ObservableCollection<Item> Items { get; } = new();

    [ObservableProperty] public partial Item? SelectedItem { get; set; }

    public MainWindowViewModel()
    {
        UpdateData();
    }

    [RelayCommand]
    private void UpdateData()
    {
        Items.Clear();
        
        for (var i = 0; i < 50; i++)
        {
            Items.Add(new Item { Name = $"Item {i}", Data = Guid.NewGuid().ToString() });
        }
    }
}

public class Item
{
    public string Name { get; set; } = "";
    public string Data { get; set; } = "";
}