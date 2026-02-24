using Android.App;
using Android.Content.PM;
using Android.OS;


namespace StudentINT
{
    [Activity(
        Theme = "@style/Maui.SplashTheme",
        MainLauncher = true,
        ConfigurationChanges =
            ConfigChanges.ScreenSize |
            ConfigChanges.Orientation |
            ConfigChanges.UiMode |
            ConfigChanges.ScreenLayout |
            ConfigChanges.SmallestScreenSize |
            ConfigChanges.Density)]

    # region MauiAppCompatActivity

    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            // Request notification permission on Android 13+
            if (OperatingSystem.IsAndroidVersionAtLeast(33))
            {
                RequestPermissions(new[] { "android.permission.POST_NOTIFICATIONS" }, 0);
            }
        }
    }

    #endregion
}