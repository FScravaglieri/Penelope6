using Avalonia.Controls.ApplicationLifetimes;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Penelope6.Models;
using Penelope6.Services;
using Penelope6.Views;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;

namespace Penelope6.ViewModels;


public partial class MainViewModel : ObservableObject
{
    private readonly PenelopeAiService _aiService = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowMobileLayout))]
    [NotifyPropertyChangedFor(nameof(ShowDesktopLayout))]
    private bool _isWideScreen = true;

    public bool ShowMobileLayout => !IsWideScreen;
    public bool ShowDesktopLayout => IsWideScreen;

    [ObservableProperty]
    private string _codiceFiscaleUtente = "FGLFBA59L08H501P";

    [ObservableProperty]
    private string _postazioneName = "PINELAPTOPFS";

    [ObservableProperty]
    private int _postaElettronicaCount = 19;

    [ObservableProperty]
    private int _licenzeRimanenti = 19;

    [ObservableProperty]
    private string _selectedUfficio = "TRIBUNALE ORDINARIO DI ASCOLI PICENO";

    [ObservableProperty]
    private string _selectedRegistro = "Contenzioso Civile";

    [ObservableProperty]
    private bool _soloPreferito = true;

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private UfficioRegistroItem? _selectedUfficioRow;

    [ObservableProperty]
    private EventoProcedimento? _selectedEventoRow;

    [ObservableProperty]
    private bool _isMobileDrawerOpen;

    [ObservableProperty]
    private bool _isAiPanelOpen;

    [ObservableProperty]
    private string _aiPromptText = string.Empty;

    [ObservableProperty]
    private string _statusMessage = "Pronto"; [ObservableProperty]
    private bool isSplashVisible = true;

    [ObservableProperty]
    private double splashOpacity = 1.0;

    [ObservableProperty]
    private string splashStatusText = "Inizializzazione Penelope 6 & AI in corso...";

   

    public ObservableCollection<string> UfficiDisponibili { get; } = new()
    {
        "TRIBUNALE ORDINARIO DI ASTI",
        "TRIBUNALE ORDINARIO DI ASCOLI PICENO",
        "TRIBUNALE ORDINARIO DI FIRENZE",
        "TRIBUNALE ORDINARIO DI AREZZO",
        "TRIBUNALE ORDINARIO DI TERNI",
        "TRIBUNALE ORDINARIO DI VITERBO",
        "TRIBUNALE ORDINARIO DI FOGGIA"
    };

    public ObservableCollection<string> RegistriDisponibili { get; } = new()
    {
        "Contenzioso Civile",
        "Volontaria Giurisdizione",
        "Esecuzioni Mobiliari",
        "Esecuzioni Immobiliari",
        "Lavoro"
    };

    public ObservableCollection<UfficioRegistroItem> UfficiRegistriList { get; } = new();
    public ObservableCollection<EventoProcedimento> TuttiEventi { get; } = new();
    public ObservableCollection<EventoProcedimento> EventiFiltrati { get; } = new();
    public ObservableCollection<AiChatMessage> AiMessages { get; } = new();

    public MainViewModel()
    {
        InizializzaDatiDemo();
        ApplicaFiltri();

        AiMessages.Add(new AiChatMessage
        {
            Sender = "Penelope AI",
            Text = "Ciao! Sono l'assistente AI di Penelope 6. Chiedimi di riassumere una comunicazione, cercare un numero RG o filtrare gli eventi.",
            IsUser = false,
            Timestamp = DateTime.Now.ToString("HH:mm")
        });
    }

    private void InizializzaDatiDemo()
    {
        foreach (var u in UfficiDisponibili)
        {
            UfficiRegistriList.Add(new UfficioRegistroItem
            {
                Ufficio = u,
                Registro = "Contenzioso Civile",
                IsPreferito = u == "TRIBUNALE ORDINARIO DI ASCOLI PICENO"
            });
        }

        SelectedUfficioRow = UfficiRegistriList.FirstOrDefault(x => x.Ufficio == SelectedUfficio);

        TuttiEventi.Add(new EventoProcedimento
        {
            Badge = "G",
            Data = "2026-12-17",
            Rg = "2026-3482",
            Evento = "Nuovo Procedimento",
            Note = "COMUNICA",
            Ufficio = "TRIBUNALE ORDINARIO DI ASCOLI PICENO",
            Registro = "Contenzioso Civile",
            RiassuntoAi = "Iscrizione a ruolo confermata dalla cancelleria. Assegnato giudice istruttore; prima udienza da fissare."
        });

        TuttiEventi.Add(new EventoProcedimento
        {
            Badge = "G",
            Data = "2026-12-14",
            Rg = "2026-16664",
            Evento = "Nuovo Procedimento",
            Note = "Tribunale di Ascoli Piceno - Deposito atto",
            Ufficio = "TRIBUNALE ORDINARIO DI ASCOLI PICENO",
            Registro = "Contenzioso Civile",
            RiassuntoAi = "Ricevuta di avvenuta consegna PEC e accettazione deposito telematico ricorso introduttivo."
        });

        TuttiEventi.Add(new EventoProcedimento
        {
            Badge = "G",
            Data = "2026-12-14",
            Rg = "2026-3767",
            Evento = "Nuovo Procedimento",
            Note = "COMUNICA",
            Ufficio = "TRIBUNALE ORDINARIO DI ASCOLI PICENO",
            Registro = "Contenzioso Civile",
            RiassuntoAi = "Comunicazione di cancelleria relativa a regolarizzazione contributo unificato."
        });

        TuttiEventi.Add(new EventoProcedimento
        {
            Badge = "G",
            Data = "2026-12-10",
            Rg = "2026-1311",
            Evento = "Nuovo Procedimento",
            Note = "COMUNICA",
            Ufficio = "TRIBUNALE ORDINARIO DI ASCOLI PICENO",
            Registro = "Contenzioso Civile",
            RiassuntoAi = "Apertura fascicolo telematico e assegnazione sezione civile."
        });

        TuttiEventi.Add(new EventoProcedimento
        {
            Badge = "G",
            Data = "2026-12-10",
            Rg = "2026-1215",
            Evento = "Nuovo Procedimento",
            Note = "COMUNICA",
            Ufficio = "TRIBUNALE ORDINARIO DI ASTI",
            Registro = "Contenzioso Civile",
            RiassuntoAi = "Notifica telematica accettata dal sistema polisweb."
        });
    }

    partial void OnSelectedUfficioRowChanged(UfficioRegistroItem? value)
    {
        if (value != null)
        {
            SelectedUfficio = value.Ufficio;
            SelectedRegistro = value.Registro;
        }
    }

    partial void OnSelectedUfficioChanged(string value) => ApplicaFiltri();
    partial void OnSelectedRegistroChanged(string value) => ApplicaFiltri();
    partial void OnSearchQueryChanged(string value) => ApplicaFiltri();

    private void ApplicaFiltri()
    {
        EventiFiltrati.Clear();
        var filtrati = TuttiEventi.Where(e =>
            !e.IsNascosto &&
            (string.IsNullOrWhiteSpace(SelectedUfficio) || e.Ufficio.Equals(SelectedUfficio, StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrWhiteSpace(SelectedRegistro) || e.Registro.Equals(SelectedRegistro, StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrWhiteSpace(SearchQuery) ||
             e.Rg.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ||
             e.Evento.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ||
             e.Note.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase)));

        foreach (var item in filtrati)
            EventiFiltrati.Add(item);

        SelectedEventoRow = EventiFiltrati.FirstOrDefault();
    }

    [RelayCommand]
    private void NascondiEvento()
    {
        if (SelectedEventoRow == null) return;
        SelectedEventoRow.IsNascosto = true;
        ApplicaFiltri();
        StatusMessage = "Evento nascosto.";
    }

    [RelayCommand]
    private void NascondiTuttiEventi()
    {
        foreach (var e in EventiFiltrati.ToList())
            e.IsNascosto = true;
        ApplicaFiltri();
        StatusMessage = "Tutti gli eventi correnti sono stati nascosti.";
    }

    [RelayCommand]
    private void AggiornaEventi()
    {
        foreach (var e in TuttiEventi)
            e.IsNascosto = false;
        SearchQuery = string.Empty;
        ApplicaFiltri();
        StatusMessage = $"Eventi aggiornati ({EventiFiltrati.Count} trovati).";
    }

    [RelayCommand]
    private void ApriMenuVoce(string voce)
    {
        IsMobileDrawerOpen = false;
        StatusMessage = $"Sezione aperta: {voce}";
    }

    [RelayCommand]
    private void ToggleMobileDrawer() => IsMobileDrawerOpen = !IsMobileDrawerOpen;

    [RelayCommand]
    private void OpenAiAssistant()
    {
        IsMobileDrawerOpen = false;
        IsAiPanelOpen = true;
    }

    [RelayCommand]
    private void CloseAiAssistant() => IsAiPanelOpen = false;

    [RelayCommand]
    private async Task SendAiPromptAsync()
    {
        if (string.IsNullOrWhiteSpace(AiPromptText)) return;

        var domanda = AiPromptText.Trim();
        AiPromptText = string.Empty;

        AiMessages.Add(new AiChatMessage
        {
            Sender = "Tu",
            Text = domanda,
            IsUser = true,
            Timestamp = DateTime.Now.ToString("HH:mm")
        });

        var risposta = await _aiService.ChiediAsync(domanda, TuttiEventi, SelectedUfficio);

        AiMessages.Add(new AiChatMessage
        {
            Sender = "Penelope AI",
            Text = risposta,
            IsUser = false,
            Timestamp = DateTime.Now.ToString("HH:mm")
        });
    }

    [RelayCommand]
    private async Task RiassumiEventoSelezionatoAsync()
    {
        IsAiPanelOpen = true;
        AiPromptText = SelectedEventoRow != null
            ? $"Riassumi comunicazione RG {SelectedEventoRow.Rg}"
            : "Riassumi gli ultimi eventi";
        await SendAiPromptAsync();
    }

    public async Task InizializzaAppAsync()
    {
        IsSplashVisible = true;
        SplashOpacity = 1.0;

        SplashStatusText = "Connessione ai registri telematici...";
        await Task.Delay(2000);

        SplashStatusText = "Inizializzazione Penelope AI...";
        await Task.Delay(2000);

        SplashStatusText = "Caricamento fascicoli...";
        await Task.Delay(1000); // Totale: 5 secondi

        // Dissolvenza fluida (450 ms)
        SplashOpacity = 0.0;
        await Task.Delay(480);

        IsSplashVisible = false;
    }
    [ObservableProperty]
    private ProcedimentoViewModel? activeProcedimentoViewModel;

  

    [RelayCommand]
    private void ApriTribunaleSelezionato()
    {
        if (SelectedUfficioRow is null) return;

        ProcedimentoWindow? procWindow = null;

        var procVm = new ProcedimentoViewModel(
            tribunale: SelectedUfficioRow.Ufficio,
            registro: SelectedUfficioRow.Registro,
            tornaAllaHome: () =>
            {
                if (procWindow is not null)
                    procWindow.Close();
                else
                    ActiveProcedimentoViewModel = null;
            },
            apriAiConPrompt: prompt =>
            {
                AiPromptText = prompt;
                IsAiPanelOpen = true;
                _ = SendAiPromptCommand.ExecuteAsync(null);
            });

        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime)
        {
            // Su Desktop (Windows / macOS) apre una nuova finestra indipendente
            procWindow = new ProcedimentoWindow
            {
                DataContext = procVm
            };
            procWindow.Show();
        }
        else
        {
            // Su Mobile (Android / iOS) usa la vista integrata a schermo intero
            ActiveProcedimentoViewModel = procVm;
        }
    }
}
