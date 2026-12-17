// =============================================================================
//  AlertsViewModel.cs
// =============================================================================

using ClosedXML.Excel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Grimorio.Core.Models.Alerts;
using Grimorio.Core.Models.Config;
using Grimorio.Core.Models.Incident;
using Grimorio.Core.Models.Time;
using Grimorio.Core.Services;
using Grimorio.Core.Services.Settings;
using System.Collections.ObjectModel;

namespace Grimorio.ViewModels;


public partial class AlertsViewModel : ObservableObject
{
    public ObservableCollection<Alert> Alerts { get; } = [];

    [ObservableProperty] private int _totalCount = 0;

    public void AddAlerts(IEnumerable<Alert> alerts)
    {
        foreach (var a in alerts.OrderByDescending(x => x.PriorityScore))
        {
            Alerts.Insert(0, a);
            // Mantém máximo de 200 alertas
            while (Alerts.Count > 200) Alerts.RemoveAt(Alerts.Count - 1);
        }
        TotalCount = Alerts.Count;
    }

    [RelayCommand]
    public void Clear() { Alerts.Clear(); TotalCount = 0; }
}

