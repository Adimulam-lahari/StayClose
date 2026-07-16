using StayClose.Mobile.Services;

namespace StayClose.Mobile;

public partial class MainPage : ContentPage
{
    private readonly ApiService _apiService;

    public MainPage()
    {
        InitializeComponent();
        _apiService = new ApiService();
    }

    bool isNavigating = false;

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        if (isNavigating) return;

        isNavigating = true;

        var email = emailEntry.Text;
        var password = passwordEntry.Text;

        var result = await _apiService.Login(email, password);

        if (!string.IsNullOrEmpty(result))
        {
            //await Shell.Current.GoToAsync(nameof(DashboardPage));
            await Navigation.PushAsync(new DashboardPage());
        }

        isNavigating = false;
    }
}