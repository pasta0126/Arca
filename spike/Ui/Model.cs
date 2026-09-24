using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SpikeUi;

public class Locker : INotifyPropertyChanged
{
    string _state = "Lliure";
    string _student = "";
    public int Number { get; init; }
    public string Zone { get; init; } = "";
    public string State { get => _state; set => Set(ref _state, value); }
    public string Student { get => _student; set => Set(ref _student, value); }
    public event PropertyChangedEventHandler? PropertyChanged;
    void Set(ref string f, string v, [CallerMemberName] string? n = null)
    {
        if (f == v) return;
        f = v; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }
}

public record StudentItem(int Id, string Name);

public class Data
{
    public ObservableCollection<Locker> Lockers { get; } = new(
        Enumerable.Range(1, 300).Select(i => new Locker { Number = i, Zone = $"Planta {(i - 1) / 100 + 1}" }));
    public ObservableCollection<StudentItem> Students { get; } = new(
        Enumerable.Range(1, 40).Select(i => new StudentItem(i, $"Alumne {i:00} Garcia")));

    /// Único camino de negocio: arrastre, menú y teclado llaman aquí.
    public string? Assign(int studentId, int lockerNumber)
    {
        var l = Lockers.First(x => x.Number == lockerNumber);
        if (l.State != "Lliure") return "Taquilla no lliure";
        var s = Students.FirstOrDefault(x => x.Id == studentId);
        if (s is null) return "Alumne desconegut";
        l.State = "Ocupada"; l.Student = s.Name;
        Students.Remove(s);
        return null;
    }
}
