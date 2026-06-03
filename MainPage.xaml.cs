using CollectionApp.Services;
using CollectionApp.Models;
using System;
using System.Linq;
using Microsoft.Maui.Controls;
using System.IO;

namespace CollectionApp;

public partial class MainPage : ContentPage
{
    private Collection currentCollection;
    private Item currentItem;

    public MainPage()
    {
        InitializeComponent();
        Load();
    }

    void Load()
    {
        try
        {
            CollectionsList.ItemsSource = FileStorageService.LoadAllCollections();
        }
        catch
        {
        }
    }

    private async void AddCollection_Clicked(object sender, EventArgs e)
    {
        string name = await DisplayPromptAsync("Kolekcja", "Podaj nazwę");

        if (string.IsNullOrWhiteSpace(name))
            return;

        var collections = FileStorageService.LoadAllCollections();

        bool exists = collections.Any(x =>
            x.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (exists)
        {
            await DisplayAlert("Błąd", "Taka kolekcja już istnieje", "OK");
            return;
        }

        FileStorageService.SaveCollection(new Collection
        {
            Name = name
        });

        Load();
    }

    private async void AddItem_Clicked(object sender, EventArgs e)
    {
        if (currentCollection == null)
        {
            await DisplayAlert("Błąd", "Najpierw wybierz kolekcję", "OK");
            return;
        }

        string name = await DisplayPromptAsync("Element", "Podaj nazwę");

        if (string.IsNullOrWhiteSpace(name))
            return;

        currentCollection.Items.Add(new Item
        {
            Name = name,
            Status = "nowy",
            Price = 0,
            Rating = 5,
            Comment = "",
            ImagePath = ""
        });

        FileStorageService.SaveCollection(currentCollection);

        RefreshItems();
    }

    void RefreshItems()
    {
        if (currentCollection == null)
            return;

        ItemsList.ItemsSource = null;
        ItemsList.ItemsSource = currentCollection.Items
            .OrderBy(x => x.IsSold)
            .ToList();
    }

    private void CollectionsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not string name)
            return;

        currentCollection = FileStorageService.LoadCollection(name);

        CollectionTitle.Text = currentCollection.Name;

        RefreshItems();

        ((CollectionView)sender).SelectedItem = null;
    }

    private void ItemsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Item item)
            return;

        currentItem = item;

        ShowItem(item);

        ((CollectionView)sender).SelectedItem = null;
    }

    void ShowItem(Item item)
    {
        if (item == null)
            return;

        DetailTitle.Text = item.Name;
        DetailStatus.Text = "Status: " + item.Status;
        DetailPrice.Text = "Cena: " + item.Price + " zł";
        DetailRating.Text = "Ocena: " + item.Rating + "/10";
        DetailComment.Text = item.Comment;

        DetailImage.Source = string.IsNullOrWhiteSpace(item.ImagePath)
            ? null
            : ImageSource.FromFile(item.ImagePath);
    }

    private void Back_Clicked(object sender, EventArgs e)
    {
        currentCollection = null;
        currentItem = null;

        CollectionTitle.Text = "";
        ItemsList.ItemsSource = null;

        ClearDetails();
    }

    private void BackToItems_Clicked(object sender, EventArgs e)
    {
        currentItem = null;
        ClearDetails();
    }

    void ClearDetails()
    {
        DetailTitle.Text = "";
        DetailStatus.Text = "";
        DetailPrice.Text = "";
        DetailRating.Text = "";
        DetailComment.Text = "";
        DetailImage.Source = null;
    }

    private async void EditItem_Clicked(object sender, EventArgs e)
    {
        if (currentItem == null)
        {
            await DisplayAlert("Błąd", "Wybierz element", "OK");
            return;
        }

        string newName = await DisplayPromptAsync(
            "Edycja",
            "Nazwa",
            initialValue: currentItem.Name);

        if (!string.IsNullOrWhiteSpace(newName))
            currentItem.Name = newName;

        string price = await DisplayPromptAsync(
            "Edycja",
            "Cena",
            initialValue: currentItem.Price.ToString());

        if (double.TryParse(price, out double newPrice))
            currentItem.Price = newPrice;

        string comment = await DisplayPromptAsync(
            "Edycja",
            "Komentarz",
            initialValue: currentItem.Comment ?? "");

        currentItem.Comment = comment;

        string status = await DisplayActionSheet(
            "Status",
            "Anuluj",
            null,
            "nowy",
            "używany",
            "chcę kupić",
            "sprzedany");

        if (status != "Anuluj")
        {
            currentItem.Status = status;
        }

        FileStorageService.SaveCollection(currentCollection);

        RefreshItems();

        ShowItem(currentItem);
    }

    private async void ChangeImage_Clicked(object sender, EventArgs e)
    {
        if (currentItem == null)
        {
            await DisplayAlert("Błąd", "Wybierz element", "OK");
            return;
        }

        var file = await FilePicker.PickAsync(new PickOptions
        {
            PickerTitle = "Wybierz zdjęcie"
        });

        if (file == null)
            return;

        string newPath = Path.Combine(FileSystem.AppDataDirectory, file.FileName);

        using var stream = await file.OpenReadAsync();
        using var newFile = File.Create(newPath);
        await stream.CopyToAsync(newFile);

        currentItem.ImagePath = newPath;

        FileStorageService.SaveCollection(currentCollection);

        RefreshItems();

        ShowItem(currentItem);
    }
}