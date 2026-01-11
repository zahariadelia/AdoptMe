using System.Net.Http.Json;
namespace AdoptMe.Mobile;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        LoadAnimals();
    }

    private async void LoadAnimals()
    {
        using var client = new HttpClient();
        string url = "http://10.0.2.2:7296/api/AnimalsApi";

        try
        {
            var animals = await client.GetFromJsonAsync<List<Animal>>(url);
            if (animals != null && animals.Count > 0)
            {
                AnimalsListView.ItemsSource = animals;
            }
            else { LoadEmergencyData(); }
        }
        catch { LoadEmergencyData(); }
        finally { refreshView.IsRefreshing = false; }
    }

    private void LoadEmergencyData()
    {
        AnimalsListView.ItemsSource = new List<Animal> {
            new Animal { Name = "Bobita", Species = "caine", Breed = "maidanez", Status = "disponibil", ShelterName = "Adapostul Pisicilor" },
            new Animal { Name = "Bunny", Species = "iepure", Breed = "pura", Status = "Adoptie", ShelterName = "Mickey Mouse Club" },
            new Animal { Name = "Luigi", Species = "gaina", Breed = "mica", Status = "Adoptie", ShelterName = "Casa Catelusilor" },
            new Animal { Name = "Dory", Species = "peste", Breed = "chirurg regal", Status = "Adoptie", ShelterName = "Casa cu Animalute" },
            new Animal { Name = "Perry", Species = "papagal", Breed = "perus", Status = "adoptie", ShelterName = "Adapost Floresti" }
        };
    }

    private void OnRefreshRequested(object sender, EventArgs e) => LoadAnimals();
}