using System.Collections.ObjectModel;
using System.Windows.Input;
using web2MAUIProject.Models;
using web2MAUIProject.Services;

namespace web2MAUIProject.ViewModels;

public class CatalogueViewModel
{
    public ObservableCollection<Item> Items { get; set; } = new ObservableCollection<Item>();
    private readonly ApiService _api = new ApiService();

    public CatalogueViewModel()
    {
        LoadItems("All");
    }

    private async void LoadItems(string category)
    {
        var myItems = await _api.GetItems(category);
        Items.Clear();
        foreach (var item in myItems)
        {
            Items.Add(item);
        }
    }

    public ICommand FilterCommand => new Command<string>((category) =>
    {
        LoadItems(category);
    });

    public ICommand BuyCommand => new Command<Item>(async (item) =>
    {
        if (item == null) return;

        bool success = await _api.BuyItem(item.Id, "MobileUser");

        if (success)
        {
            await Application.Current.MainPage.DisplayAlert("Success", $"Bought {item.ItemName}", "OK");
            LoadItems("All");
        }
        else
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Purchase Failed", "OK");
        }
    });
}