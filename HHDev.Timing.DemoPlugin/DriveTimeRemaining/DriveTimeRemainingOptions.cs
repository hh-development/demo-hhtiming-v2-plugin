using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace HHDev.Timing.DemoPlugin.DriveTimeRemaining;

// The display's own option, kept in its settings: whether the times are shown in minutes. The list and the check box in
// HH Timing's options panel bind to it, so a template applied to the open display shows at once.
public sealed class DriveTimeRemainingOptions : INotifyPropertyChanged
{
    private bool _inMinutes;

    public event PropertyChangedEventHandler PropertyChanged;

    public bool InMinutes
    {
        get => _inMinutes;
        set
        {
            if (_inMinutes == value)
            {
                return;
            }

            _inMinutes = value;
            OnPropertyChanged();
        }
    }

    public string Save() => JsonSerializer.Serialize(new Settings(InMinutes));

    public void Load(string settings) => InMinutes = JsonSerializer.Deserialize<Settings>(settings)?.InMinutes ?? false;

    private void OnPropertyChanged([CallerMemberName] string propertyName = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private sealed record Settings(bool InMinutes);
}
