using Genocs.BlazorWasm.Template.Infrastructure.Themes;
using MudBlazor;
using System.Text.RegularExpressions;

namespace Genocs.BlazorWasm.Template.Infrastructure.Preferences;

public class ClientPreferenceManager : IClientPreferenceManager
{
    private readonly ILocalStorageService _localStorageService;

    public ClientPreferenceManager(ILocalStorageService localStorageService)
    {
        _localStorageService = localStorageService;
    }

    public async Task<bool> ToggleDarkModeAsync()
    {
        if (await GetPreferenceAsync() is ClientPreference preference)
        {
            preference.IsDarkMode = !preference.IsDarkMode;
            await SetPreferenceAsync(preference);
            return !preference.IsDarkMode;
        }

        return false;
    }

    public async Task<bool> ToggleDrawerAsync()
    {
        if (await GetPreferenceAsync() is ClientPreference preference)
        {
            preference.IsDrawerOpen = !preference.IsDrawerOpen;
            await SetPreferenceAsync(preference);
            return preference.IsDrawerOpen;
        }

        return false;
    }

    public async Task<bool> ToggleLayoutDirectionAsync()
    {
        if (await GetPreferenceAsync() is ClientPreference preference)
        {
            preference.IsRTL = !preference.IsRTL;
            await SetPreferenceAsync(preference);
            return preference.IsRTL;
        }

        return false;
    }

    public async Task<bool> ChangeLanguageAsync(string languageCode)
    {
        if (await GetPreferenceAsync() is ClientPreference preference)
        {
            var language = Array.Find(LocalizationConstants.SupportedLanguages, a => a.Code == languageCode);
            if (language?.Code is not null)
            {
                preference.LanguageCode = language.Code;
                preference.IsRTL = language.IsRTL;
            }
            else
            {
                preference.LanguageCode = "en-EN";
                preference.IsRTL = false;
            }

            await SetPreferenceAsync(preference);
            return true;
        }

        return false;
    }

    public async Task<MudTheme> GetCurrentThemeAsync()
    {
        if (await GetPreferenceAsync() is ClientPreference preference)
        {
            if (preference.IsDarkMode) return new DarkTheme();
        }

        return new LightTheme();
    }

    public async Task<string> GetPrimaryColorAsync()
    {
        if (await GetPreferenceAsync() is ClientPreference preference)
        {
            string colorCode = preference.PrimaryColor;
            if (Regex.Match(colorCode, "^#(?:[0-9a-fA-F]{3,4}){1,2}$").Success)
            {
                return colorCode;
            }
            else
            {
                preference.PrimaryColor = CustomColors.Light.Primary;
                await SetPreferenceAsync(preference);
                return preference.PrimaryColor;
            }
        }

        return CustomColors.Light.Primary;
    }

    public async Task<bool> IsRTL()
    {
        if (await GetPreferenceAsync() is ClientPreference preference)
        {
            return preference.IsRTL;
        }

        return false;
    }

    public async Task<bool> IsDrawerOpen()
    {
        if (await GetPreferenceAsync() is ClientPreference preference)
        {
            return preference.IsDrawerOpen;
        }

        return false;
    }

    public static string Preference = "clientPreference";

    public async Task<IPreference> GetPreferenceAsync(CancellationToken cancellationToken = default)
    {
        return await _localStorageService.GetItemAsync<ClientPreference>(Preference, cancellationToken) ?? new ClientPreference();
    }

    public async Task SetPreferenceAsync(IPreference preference, CancellationToken cancellationToken = default)
    {
        await _localStorageService.SetItemAsync(Preference, preference as ClientPreference, cancellationToken);
    }
}