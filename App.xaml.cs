using karina_serbanicaLab7.Data;

namespace karina_serbanicaLab7;

public partial class App : Application
{
    public static ShoppingListDatabase Database { get; private set; }

    // Asa trebuie sa arate constructorul:
    public App()
    {
        InitializeComponent();

        Database = new ShoppingListDatabase(new RestService());
        
        MainPage = new AppShell();
    }
}