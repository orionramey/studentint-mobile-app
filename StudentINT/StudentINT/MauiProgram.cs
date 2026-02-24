using Microsoft.Extensions.Logging;
using Plugin.LocalNotification;
using StudentINT.Pages;

namespace StudentINT
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseLocalNotification()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // dependency injection for pages and services
            builder.Services.AddTransient<TermsPage>();
            builder.Services.AddTransient<TermCoursesPage>();
            builder.Services.AddTransient<TermFormPage>();
            builder.Services.AddTransient<CoursePage>();
            builder.Services.AddTransient<CourseFormPage>();
            builder.Services.AddTransient<AssessmentFormPage>();
            
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
