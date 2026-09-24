using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Controls.Primitives;

namespace SpikeUi;

public class MainWindow : Window
{
    public static int TilesRealized;
    public static int TileUpdates;

    public Data Data { get; } = new();
    public TextBlock Status { get; } = new() { Text = "Llest" };
    public ItemsRepeater Map { get; }
    public ListBox StudentsList { get; }
    public DataGrid Grid { get; }
    public TextBox Input { get; } = new() { Watermark = "Cerca (Ctrl+F)", Name = "SearchBox" };
    public Button UpdateOne { get; } = new() { Content = "Canvia la taquilla 42", Name = "UpdateOne" };

    static readonly IBrush Free = Brushes.SeaGreen, Busy = Brushes.IndianRed, Hover = Brushes.Gold;

    public MainWindow()
    {
        Title = "ARCA spike UI";
        Width = 1200; Height = 720; MinWidth = 1024; MinHeight = 640;

        StudentsList = new ListBox { ItemsSource = Data.Students, Width = 220, Name = "Students" };
        StudentsList.ItemTemplate = new FuncDataTemplate<StudentItem>((s, _) =>
        {
            var t = new TextBlock { Text = s?.Name, Padding = new Thickness(6, 4) };
            t.PointerPressed += async (o, e) =>
            {
                if (s is null || !e.GetCurrentPoint(t).Properties.IsLeftButtonPressed) return;
                var item = DataTransferItem.CreateText(s.Id.ToString());
                var tr = new DataTransfer(); tr.Add(item);
                var r = await DragDrop.DoDragDropAsync(e, tr, DragDropEffects.Move);
                Status.Text = r == DragDropEffects.None ? "Arrossegament cancel·lat o no vàlid" : "Arrossegament acabat";
            };
            return t;
        });

        Map = new ItemsRepeater
        {
            ItemsSource = Data.Lockers,
            Layout = new UniformGridLayout { MinItemWidth = 64, MinItemHeight = 44, MinRowSpacing = 4, MinColumnSpacing = 4 },
            ItemTemplate = new FuncDataTemplate<Locker>((l, _) => BuildTile(l!)),
            Name = "Map"
        };

        Grid = new DataGrid
        {
            ItemsSource = Data.Lockers, AutoGenerateColumns = false, IsReadOnly = true,
            SelectionMode = DataGridSelectionMode.Extended, CanUserSortColumns = true, Width = 360, Name = "Grid",
            Columns =
            {
                new DataGridTextColumn { Header = "Núm.", Binding = new Binding("Number"), SortMemberPath = "Number" },
                new DataGridTextColumn { Header = "Zona", Binding = new Binding("Zone") },
                new DataGridTextColumn { Header = "Estat", Binding = new Binding("State") },
                new DataGridTextColumn { Header = "Alumne", Binding = new Binding("Student"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) },
            }
        };

        UpdateOne.Click += (_, _) =>
        {
            var l = Data.Lockers.First(x => x.Number == 42);
            TileUpdates = 0;
            l.State = l.State == "Avariada" ? "Lliure" : "Avariada";
            Status.Text = $"Taquilla 42 → {l.State}";
        };
        KeyBindings.Add(new KeyBinding { Gesture = new KeyGesture(Key.F, KeyModifiers.Control | KeyModifiers.Meta), Command = new Cmd(() => Input.Focus()) });
        KeyBindings.Add(new KeyBinding { Gesture = new KeyGesture(Key.F, KeyModifiers.Control), Command = new Cmd(() => Input.Focus()) });
        KeyBindings.Add(new KeyBinding { Gesture = new KeyGesture(Key.F, KeyModifiers.Meta), Command = new Cmd(() => Input.Focus()) });

        var top = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(8), Children = { Input, UpdateOne, Status } };
        Input.Width = 220;
        var root = new DockPanel();
        DockPanel.SetDock(top, Dock.Top); root.Children.Add(top);
        DockPanel.SetDock(StudentsList, Dock.Left); root.Children.Add(StudentsList);
        DockPanel.SetDock(Grid, Dock.Right); root.Children.Add(Grid);
        root.Children.Add(new ScrollViewer { Content = Map, Margin = new Thickness(8) });
        Content = root;
    }

    Control BuildTile(Locker l)
    {
        TilesRealized++;
        var num = new TextBlock { Text = l.Number.ToString(), FontWeight = FontWeight.Bold, HorizontalAlignment = HorizontalAlignment.Center };
        var who = new TextBlock { FontSize = 9, HorizontalAlignment = HorizontalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
        var b = new Border
        {
            CornerRadius = new CornerRadius(4), Padding = new Thickness(2),
            Child = new StackPanel { Children = { num, who } },
            [DragDrop.AllowDropProperty] = true
        };
        void Refresh()
        {
            TileUpdates++;
            who.Text = l.State == "Avariada" ? "⚠ Avariada" : l.Student;
            b.Background = l.State == "Lliure" ? Free : Busy;
        }
        Refresh();
        l.PropertyChanged += (_, _) => Refresh();

        b.AddHandler(DragDrop.DragOverEvent, (object? _, DragEventArgs e) =>
        {
            var ok = l.State == "Lliure";
            e.DragEffects = ok ? DragDropEffects.Move : DragDropEffects.None;
            b.Background = ok ? Hover : Busy;
            e.Handled = true;
        });
        b.AddHandler(DragDrop.DragLeaveEvent, (object? _, DragEventArgs e) => { Refresh(); });
        b.AddHandler(DragDrop.DropEvent, (object? _, DragEventArgs e) =>
        {
            var text = e.DataTransfer.TryGetText();
            var err = text is not null && int.TryParse(text, out var id) ? Data.Assign(id, l.Number) : "Dades no vàlides";
            Status.Text = err ?? $"Assignada la taquilla {l.Number}";
            Refresh();
            e.Handled = true;
        });
        return b;
    }

    sealed class Cmd(Action a) : System.Windows.Input.ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? p) => true;
        public void Execute(object? p) => a();
    }
}
