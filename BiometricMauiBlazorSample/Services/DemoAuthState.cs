namespace BiometricMauiBlazorSample.Services;

public sealed class DemoAuthState
{
    private const string BiometricEnabledKey = "demo_user_biometric_enabled";

    public event Action? StateChanged;

    public string? DisplayName { get; private set; }

    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(DisplayName);

    public bool IsBiometricEnabled { get; private set; }

    public async Task InitializeAsync()
    {
        IsBiometricEnabled = await SecureStorage.GetAsync(BiometricEnabledKey) == bool.TrueString;
        NotifyStateChanged();
    }

    public Task<SignInResult> SignInWithPasswordAsync(string email, string password)
    {
        if (email.Equals("demo@sample.test", StringComparison.OrdinalIgnoreCase) && password == "Passw0rd!")
        {
            DisplayName = "Alex Rivera";
            NotifyStateChanged();
            return Task.FromResult(new SignInResult(true, "Signed in."));
        }

        return Task.FromResult(new SignInResult(false, "Use demo@sample.test and Passw0rd! for this sample."));
    }

    public Task SignInWithBiometricsAsync()
    {
        DisplayName = "Alex Rivera";
        NotifyStateChanged();
        return Task.CompletedTask;
    }

    public async Task SetBiometricEnabledAsync(bool enabled)
    {
        IsBiometricEnabled = enabled;

        if (enabled)
        {
            await SecureStorage.SetAsync(BiometricEnabledKey, bool.TrueString);
        }
        else
        {
            SecureStorage.Remove(BiometricEnabledKey);
        }

        NotifyStateChanged();
    }

    public void SignOut()
    {
        DisplayName = null;
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => StateChanged?.Invoke();
}

public sealed record SignInResult(bool Succeeded, string Message);
