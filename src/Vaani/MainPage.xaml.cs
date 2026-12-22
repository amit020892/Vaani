using Microsoft.Maui.Controls;

namespace Vaani;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void SearchButton_Clicked(object? sender, EventArgs e)
    {
        string query = SearchEntry.Text?.Trim() ?? string.Empty;
        ResultsPanel.Children.Clear();

        if (string.IsNullOrWhiteSpace(query))
        {
            StatusLabel.Text = "Please enter a contact name or phone number.";
            return;
        }

        try
        {
            StatusLabel.Text = "Requesting contacts access…";
            var permission = await Permissions.RequestAsync<Permissions.ContactsRead>();
            if (permission != PermissionStatus.Granted)
            {
                StatusLabel.Text = "Contacts permission was not granted. You can try again.";
                return;
            }

#if ANDROID
            StatusLabel.Text = "Searching contacts…";
            var uri = Android.Provider.ContactsContract.CommonDataKinds.Phone.ContentUri;
            if (uri is null)
            {
                StatusLabel.Text = "The Android contacts provider is unavailable.";
                return;
            }

            string[] projection =
            {
                Android.Provider.ContactsContract.CommonDataKinds.Phone.InterfaceConsts.ContactId,
                Android.Provider.ContactsContract.CommonDataKinds.Phone.InterfaceConsts.DisplayName,
                Android.Provider.ContactsContract.CommonDataKinds.Phone.Number
            };

            using var cursor = Platform.AppContext.ContentResolver?.Query(
                uri,
                projection,
                null,
                null,
                $"{Android.Provider.ContactsContract.CommonDataKinds.Phone.InterfaceConsts.DisplayName} ASC");

            if (cursor is null)
            {
                StatusLabel.Text = "Android could not open the contacts provider.";
                return;
            }

            int nameIndex = cursor.GetColumnIndex(projection[1]);
            int numberIndex = cursor.GetColumnIndex(projection[2]);
            var matches = new List<(string Name, string Number)>();
            string digitsQuery = new(query.Where(char.IsDigit).ToArray());

            while (cursor.MoveToNext() && matches.Count < 30)
            {
                string name = nameIndex >= 0 ? cursor.GetString(nameIndex) ?? string.Empty : string.Empty;
                string number = numberIndex >= 0 ? cursor.GetString(numberIndex) ?? string.Empty : string.Empty;

                bool nameMatches = name.Contains(query, StringComparison.OrdinalIgnoreCase);
                bool numberMatches = digitsQuery.Length > 0 &&
                    new string(number.Where(char.IsDigit).ToArray()).Contains(digitsQuery, StringComparison.Ordinal);

                if ((nameMatches || numberMatches) &&
                    !matches.Any(x => x.Name == name && x.Number == number))
                {
                    matches.Add((name, number));
                }
            }

            if (matches.Count == 0)
            {
                StatusLabel.Text = "No matching contacts found.";
                return;
            }

            foreach (var match in matches)
            {
                ResultsPanel.Children.Add(new Border
                {
                    Stroke = Microsoft.Maui.Graphics.Color.FromArgb("#E2E8F0"),
                    StrokeThickness = 1,
                    StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 10 },
                    Padding = 14,
                    BackgroundColor = Microsoft.Maui.Graphics.Colors.White,
                    Content = new VerticalStackLayout
                    {
                        Spacing = 4,
                        Children =
                        {
                            new Label
                            {
                                Text = match.Name,
                                FontAttributes = FontAttributes.Bold,
                                FontSize = 16,
                                TextColor = Microsoft.Maui.Graphics.Color.FromArgb("#0F172A")
                            },
                            new Label
                            {
                                Text = match.Number,
                                FontSize = 14,
                                TextColor = Microsoft.Maui.Graphics.Color.FromArgb("#475569")
                            }
                        }
                    }
                });
            }

            StatusLabel.Text = $"Found {matches.Count} matching contact number(s).";
#else
            await Task.CompletedTask;
            StatusLabel.Text = "Contact search is currently available on Android.";
#endif
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Contact search failed: {ex.GetType().Name}. Please try again.";
        }
    }
}
