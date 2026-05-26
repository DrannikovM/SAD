using Program.Logic;
using Program.Logic.ConsoleApp;

namespace Program
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var manager = new UniversityManger();
            var app = new ConsoleApp(manager);

            var errors = DataInitializer.SeedData(manager);

            if (errors.Any())
            {
                string report = $"Error during data initialization:\n" + string.Join("\n", errors);
                app.ShowError(report, ConsoleColor.Red);
            }

            app.Start();
        }
    }
}