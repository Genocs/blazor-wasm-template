namespace Genocs.BlazorWasm.Template.Infrastructure.Preferences;

public interface IPreferenceManager : IAppService
{
    Task SetPreferenceAsync(IPreference preference, CancellationToken cancellationToken = default);

    Task<IPreference> GetPreferenceAsync(CancellationToken cancellationToken = default);

    Task<bool> ChangeLanguageAsync(string languageCode);
}