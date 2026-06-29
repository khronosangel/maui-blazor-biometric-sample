using Plugin.Fingerprint;
using Plugin.Fingerprint.Abstractions;

namespace BiometricMauiBlazorSample.Services;

public sealed class BiometricAuthService
{
    public async Task<BiometricStatus> GetStatusAsync()
    {
        try
        {
            var availability = await CrossFingerprint.Current.GetAvailabilityAsync(allowAlternativeAuthentication: true);
            return new BiometricStatus(
                availability,
                availability == FingerprintAvailability.Available,
                GetAvailabilityMessage(availability));
        }
        catch (Exception ex)
        {
            return new BiometricStatus(FingerprintAvailability.Unknown, false, $"Biometric check failed: {ex.Message}");
        }
    }

    public Task<BiometricPromptResult> RegisterAsync() =>
        PromptAsync(
            "Register biometrics",
            "Confirm your fingerprint, face, or device credential to enable biometric sign-in for this demo user.");

    public Task<BiometricPromptResult> AuthenticateAsync() =>
        PromptAsync(
            "Biometric sign-in",
            "Confirm your fingerprint, face, or device credential to sign in.");

    private static async Task<BiometricPromptResult> PromptAsync(string title, string reason)
    {
        var status = await CrossFingerprint.Current.GetAvailabilityAsync(allowAlternativeAuthentication: true);

        if (status != FingerprintAvailability.Available)
        {
            return new BiometricPromptResult(false, GetAvailabilityMessage(status));
        }

        var request = new AuthenticationRequestConfiguration(title, reason)
        {
            AllowAlternativeAuthentication = true,
            CancelTitle = "Cancel",
            FallbackTitle = "Use passcode",
            ConfirmationRequired = false
        };

        var result = await CrossFingerprint.Current.AuthenticateAsync(request);

        return new BiometricPromptResult(
            result.Authenticated,
            result.Authenticated ? "Biometric confirmation succeeded." : result.ErrorMessage ?? "Biometric confirmation was not completed.");
    }

    private static string GetAvailabilityMessage(FingerprintAvailability availability) =>
        availability switch
        {
            FingerprintAvailability.Available => "Biometric authentication is available on this device.",
            FingerprintAvailability.NoImplementation => "This platform does not provide a biometric implementation in the sample package.",
            FingerprintAvailability.NoApi => "The operating system version does not expose a supported biometric API.",
            FingerprintAvailability.NoPermission => "The app is missing biometric permission.",
            FingerprintAvailability.NoSensor => "No supported biometric sensor was found on this device.",
            FingerprintAvailability.NoFingerprint => "No biometric credential has been enrolled in device settings.",
            FingerprintAvailability.NoFallback => "No device passcode fallback has been configured.",
            FingerprintAvailability.Denied => "Biometric access was denied.",
            _ => "Biometric availability could not be determined."
        };
}

public sealed record BiometricStatus(FingerprintAvailability Availability, bool IsAvailable, string Message);

public sealed record BiometricPromptResult(bool Succeeded, string Message);
