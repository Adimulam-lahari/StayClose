
using StayClose.Mobile.Services;

namespace StayClose.Mobile;

public partial class DashboardPage : ContentPage
{
    private readonly ApiService _apiService;

    public DashboardPage()
    {
        InitializeComponent();
        _apiService = new ApiService();

        LoadDashboard();
    }

    private async Task LoadDashboard()
    {
        var feed = await _apiService.GetDashboard();

        feedList.ItemsSource = feed;

        var capsules = await _apiService.GetCapsules();

        capsuleList.ItemsSource = capsules;
    }


    private async void OnPostPulseClicked(object sender, EventArgs e)
    {
        var text = pulseEntry.Text;

        if (string.IsNullOrWhiteSpace(text))
            return;

        await _apiService.CreatePulse(text);

        pulseEntry.Text = ""; // clear input

        await LoadDashboard(); // refresh feed
    }

    private async void OnProfileClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProfilePage());
    }





}








