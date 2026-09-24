using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Collections;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using SpikeUi;
using Xunit;

[assembly: AvaloniaTestApplication(typeof(TestAppBuilder))]

public static class TestAppBuilder
{
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>().UseHeadless(new AvaloniaHeadlessPlatformOptions());
}

public class UiTests
{
    static MainWindow Show()
    {
        MainWindow.TilesRealized = 0;
        var w = new MainWindow();
        w.Show();
        Dispatcher.UIThread.RunJobs();
        w.UpdateLayout();
        return w;
    }

    [AvaloniaFact]
    public void Map_of_300_lockers_is_virtualized()
    {
        var w = Show();
        Assert.Equal(300, w.Data.Lockers.Count);
        Assert.InRange(MainWindow.TilesRealized, 1, 200); // no se crean las 300
        Console.WriteLine($"TILES_REALIZED={MainWindow.TilesRealized}");
    }

    [AvaloniaFact]
    public void Changing_one_locker_refreshes_only_its_tile()
    {
        var w = Show();
        var l = w.Data.Lockers.First(x => x.Number == 42);
        MainWindow.TileUpdates = 0;
        l.State = "Avariada";
        Assert.Equal(1, MainWindow.TileUpdates);
    }

    [AvaloniaFact]
    public void Shortcut_focuses_search_box_and_text_binds()
    {
        var w = Show();
        w.KeyPress(Key.F, RawInputModifiers.Control, PhysicalKey.F, "f");
        Dispatcher.UIThread.RunJobs();
        Assert.True(w.Input.IsFocused, "Ctrl+F debe enfocar el cuadro de búsqueda");
        w.KeyTextInput("garcia");
        Assert.Equal("garcia", w.Input.Text);
    }

    [AvaloniaFact]
    public void Tab_moves_focus_to_next_control()
    {
        var w = Show();
        w.Input.Focus();
        w.KeyPress(Key.Tab, RawInputModifiers.None, PhysicalKey.Tab, null);
        Dispatcher.UIThread.RunJobs();
        Assert.True(w.UpdateOne.IsFocused, "Tab debe pasar el foco al botón siguiente");
    }

    [AvaloniaFact]
    public void Assign_has_single_business_path_and_rejects_occupied()
    {
        var w = Show();
        Assert.Null(w.Data.Assign(1, 10));
        Assert.Equal("Taquilla no lliure", w.Data.Assign(2, 10));
        Assert.Equal(39, w.Data.Students.Count);
    }

    [AvaloniaFact]
    public void Grid_supports_multi_select_and_sort()
    {
        var w = Show();
        var view = new DataGridCollectionView(w.Data.Lockers);
        view.SortDescriptions.Add(DataGridSortDescription.FromPath("Number", ListSortDirection.Descending));
        w.Grid.ItemsSource = view;
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(300, ((Locker)view.GetItemAt(0)!).Number);
        w.Grid.SelectedItems.Add(w.Data.Lockers[0]);
        w.Grid.SelectedItems.Add(w.Data.Lockers[1]);
        w.Grid.SelectedItems.Add(w.Data.Lockers[2]);
        Assert.Equal(3, w.Grid.SelectedItems.Count);
    }
}
