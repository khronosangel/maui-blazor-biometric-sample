# Biometric MAUI Blazor Sample

This is a .NET MAUI Blazor Hybrid sample with a simple demo login, dashboard, and biometric sign-in registration flow for Android and iOS.

## Demo Account

- Email: `demo@sample.test`
- Password: `Passw0rd!`

## Flow

1. Sign in with the demo account on the login page.
2. Open the dashboard.
3. Select **Register biometrics**.
4. If the device supports biometrics and has fingerprint, Face ID, Touch ID, or a device credential enrolled, the native prompt appears.
5. After successful confirmation, the app stores an opt-in flag in `SecureStorage`.
6. Sign out, then use **Sign in with biometrics** on the login page.

The app does not store biometric templates. Android and iOS manage enrolled biometric data; the sample only stores whether this demo user opted into biometric sign-in.

## Platform Notes

- Android permissions are in `Platforms/Android/AndroidManifest.xml`.
- iOS Face ID usage text is in `Platforms/iOS/Info.plist`.
- Biometric calls are wrapped in `Services/BiometricAuthService.cs`.
- Demo auth state is handled in `Services/DemoAuthState.cs`.

## Verified Builds

```powershell
dotnet build -f net10.0-windows10.0.19041.0
dotnet build -f net10.0-android
dotnet build -f net10.0-ios
```
