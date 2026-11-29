namespace XboxControllerStation.Core.Settings;

public sealed class SettingsService(SettingsStore store)
{
    public event EventHandler<AppSettings>? Changed;

    public AppSettings Current { get; private set; } = store.Load();

    public void Update(AppSettings settings)
    {
        var normalized = settings.Normalize();
        if (normalized == Current)
        {
            return;
        }

        Current = normalized;
        store.Save(normalized);
        Changed?.Invoke(this, normalized);
    }
}
