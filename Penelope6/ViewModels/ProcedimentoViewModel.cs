using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Penelope6.ViewModels;

public partial class ProcedimentoItem : ObservableObject
{
    [ObservableProperty] private string rg = string.Empty;
    [ObservableProperty] private string stato = string.Empty;
    [ObservableProperty] private string statoBadgeColor = "#EF4444";
    [ObservableProperty] private string statoIcon = "🔴";
    [ObservableProperty] private string nome = string.Empty;
    [ObservableProperty] private string anno = "2026";
    [ObservableProperty] private string giudice = string.Empty;
    [ObservableProperty] private string coCtu = string.Empty;
    [ObservableProperty] private string ricorrente = string.Empty;
    [ObservableProperty] private string resistente = string.Empty;
    [ObservableProperty] private string note = string.Empty;
}

public partial class ComunicazioneTelematicaItem : ObservableObject
{
    [ObservableProperty] private string data = string.Empty;
    [ObservableProperty] private string da = string.Empty;
    [ObservableProperty] private string oggetto = string.Empty;
    [ObservableProperty] private string dettagli = string.Empty;
    [ObservableProperty] private string cartella = "INBOX";
}

public partial class CartellaFascicoloNode : ObservableObject
{
    public string Titolo { get; set; } = string.Empty;
    public string Icona { get; set; } = "📁";
    public ObservableCollection<CartellaFascicoloNode> SottoCartelle { get; set; } = new();
}

public partial class ProcedimentoViewModel : ObservableObject
{
    private readonly Action _tornaAllaHome;
    private readonly Action<string> _apriAiConPrompt;

    [ObservableProperty] private string tribunaleTitolo = "TRIBUNALE ORDINARIO DI ASCOLI PICENO";
    [ObservableProperty] private string registroTitolo = "Contenzioso Civile";
    [ObservableProperty] private string percorsoCartella = @"C:\Users\Franco\Dropbox\Penelope\FGLFBA59L08H501P\Procedimenti\0440070095\CC";
    [ObservableProperty] private string utenteCorrente = "Dott. Franco F.";

    [ObservableProperty] private string filtroRicerca = string.Empty;
    [ObservableProperty] private string filtroStatoAttivo = "Tutti";

    [ObservableProperty] private int activeMainTabIndex = 0;
    [ObservableProperty] private int activeBottomTabIndex = 0;

    [ObservableProperty] private string statusBarMessage = "Pronto • Sincronizzato con PST Giustizia";

    public ObservableCollection<ProcedimentoItem> TuttiProcedimenti { get; } = new();
    public ObservableCollection<ProcedimentoItem> ProcedimentiFiltrati { get; } = new();
    public ObservableCollection<ComunicazioneTelematicaItem> Comunicazioni { get; } = new();
    public ObservableCollection<CartellaFascicoloNode> AlberoFascicolo { get; } = new();

    public ObservableCollection<string> RicorrentiDisponibili { get; } = new()
    {
        "MONDAGNESCO ADRIANO",
        "CAPODARCA MARIO",
        "BIANCHI LAURA"
    };

    public ObservableCollection<string> ResistentiDisponibili { get; } = new()
    {
        "SARA ASSICURAZIONI S.P.A.",
        "GENERALI ITALIA S.P.A.",
        "INPS - ISTITUTO NAZIONALE PREVIDENZA SOCIALE"
    };

    [ObservableProperty]
    private ProcedimentoItem? selectedProcedimento;

    partial void OnSelectedProcedimentoChanged(ProcedimentoItem? value)
    {
        if (value is null) return;
        CaricaDettagliProcedimento(value);
    }

    partial void OnFiltroRicercaChanged(string value) => ApplicaFiltri();

    public ProcedimentoViewModel(
        string tribunale,
        string registro,
        Action tornaAllaHome,
        Action<string> apriAiConPrompt)
    {
        TribunaleTitolo = string.IsNullOrWhiteSpace(tribunale) ? "TRIBUNALE ORDINARIO DI ASCOLI PICENO" : tribunale.ToUpperInvariant();
        RegistroTitolo = string.IsNullOrWhiteSpace(registro) ? "Contenzioso Civile" : registro;
        _tornaAllaHome = tornaAllaHome;
        _apriAiConPrompt = apriAiConPrompt;

        CaricaDatiIniziali();
    }

    private void CaricaDatiIniziali()
    {
        TuttiProcedimenti.Add(new ProcedimentoItem
        {
            Rg = "2026-492",
            Stato = "Allarme",
            StatoIcon = "🔴",
            StatoBadgeColor = "#FEE2E2",
            Nome = "MONDAGNESCO ADRIANO",
            Anno = "2026",
            Giudice = "AGOSTINI RAFFAELE",
            CoCtu = "",
            Ricorrente = "MONDAGNESCO ADRIANO",
            Resistente = "SARA ASSICURAZIONI S.P.A.",
            Note = "Anticipo fatturato a MONDAGNESCO ADRIANO, per un importo di 1.500 euro, come stabilito dal Tribunale ordinario di Ascoli Piceno. 18/12/2026"
        });

        TuttiProcedimenti.Add(new ProcedimentoItem
        {
            Rg = "2024-1763",
            Stato = "Fatturabile",
            StatoIcon = "💶",
            StatoBadgeColor = "#DCFCE7",
            Nome = "CAPODARCA M.",
            Anno = "2024",
            Giudice = "FERRARI MARCO",
            CoCtu = "DOTT.SSA ROSSI",
            Ricorrente = "CAPODARCA MARIO",
            Resistente = "GENERALI ITALIA S.P.A.",
            Note = "Relazione peritale depositata telematicamente. In attesa di decreto di liquidazione."
        });

        ApplicaFiltri();
        SelectedProcedimento = ProcedimentiFiltrati.FirstOrDefault();
    }

    private void CaricaDettagliProcedimento(ProcedimentoItem proc)
    {
        Comunicazioni.Clear();
        Comunicazioni.Add(new ComunicazioneTelematicaItem
        {
            Data = "27/11/26",
            Da = "tribunale.ascolipiceno@civile.ptel.giustizia.it",
            Oggetto = "Tribunale Ordinario di Ascoli Piceno Notifica...",
            Dettagli = "ACCOGLIMENTO TOTALE",
            Cartella = "INBOX (fabio.fagiolari@...)"
        });
        Comunicazioni.Add(new ComunicazioneTelematicaItem
        {
            Data = "27/10/26",
            Da = "tribunale.ascolipiceno@civile.ptel.giustizia.it",
            Oggetto = "Tribunale Ordinario di Ascoli Piceno Notifica...",
            Dettagli = "ACCOGLIMENTO TOTALE",
            Cartella = "INBOX"
        });
        Comunicazioni.Add(new ComunicazioneTelematicaItem
        {
            Data = "14/07/26",
            Da = "tribunale.ascolipiceno@civile.ptel.giustizia.it",
            Oggetto = "ACCETTAZIONE DEPOSITO (20260714...)",
            Dettagli = "-IDBUSTA: 65410717 Accettazione deposito...",
            Cartella = "INBOX"
        });
        Comunicazioni.Add(new ComunicazioneTelematicaItem
        {
            Data = "14/07/26",
            Da = "tribunale.ascolipiceno@civile.ptel.giustizia.it",
            Oggetto = "ESITO CONTROLLI AUTOMATICI DEPOSITO",
            Dettagli = "-IDBUSTA: 65438360 Controlli terminati...",
            Cartella = "INBOX"
        });

        AlberoFascicolo.Clear();
        var root = new CartellaFascicoloNode
        {
            Titolo = proc.Rg.Replace("2026-", "492-2026"),
            Icona = "📂"
        };
        root.SottoCartelle.Add(new CartellaFascicoloNode { Titolo = "Informazioni", Icona = "📁" });
        root.SottoCartelle.Add(new CartellaFascicoloNode { Titolo = "Documenti", Icona = "📁" });
        root.SottoCartelle.Add(new CartellaFascicoloNode { Titolo = "Eventi", Icona = "📁" });
        root.SottoCartelle.Add(new CartellaFascicoloNode { Titolo = "Comunicazioni", Icona = "📁" });
        root.SottoCartelle.Add(new CartellaFascicoloNode { Titolo = "Istanze", Icona = "📁" });
        root.SottoCartelle.Add(new CartellaFascicoloNode { Titolo = "Scadenze", Icona = "📁" });
        root.SottoCartelle.Add(new CartellaFascicoloNode { Titolo = "Cronologia", Icona = "📁" });

        var locale = new CartellaFascicoloNode { Titolo = "Locale", Icona = "📂" };
        locale.SottoCartelle.Add(new CartellaFascicoloNode { Titolo = "CTU", Icona = "📁" });
        locale.SottoCartelle.Add(new CartellaFascicoloNode { Titolo = "Istanze Liquidazione", Icona = "📁" });
        locale.SottoCartelle.Add(new CartellaFascicoloNode { Titolo = "Buste", Icona = "📁" });
        locale.SottoCartelle.Add(new CartellaFascicoloNode { Titolo = "Fatture", Icona = "📁" });
        locale.SottoCartelle.Add(new CartellaFascicoloNode { Titolo = "Giuramento Telematico", Icona = "📁" });
        locale.SottoCartelle.Add(new CartellaFascicoloNode { Titolo = "Visita", Icona = "📁" });

        root.SottoCartelle.Add(locale);
        AlberoFascicolo.Add(root);
    }

    private void ApplicaFiltri()
    {
        ProcedimentiFiltrati.Clear();
        var q = FiltroRicerca?.Trim() ?? string.Empty;

        foreach (var p in TuttiProcedimenti)
        {
            bool matchStato = FiltroStatoAttivo == "Tutti" ||
                              p.Stato.Equals(FiltroStatoAttivo, StringComparison.OrdinalIgnoreCase);

            bool matchTesto = string.IsNullOrEmpty(q) ||
                              p.Rg.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                              p.Nome.Contains(q, StringComparison.OrdinalIgnoreCase);

            if (matchStato && matchTesto)
                ProcedimentiFiltrati.Add(p);
        }
    }

    [RelayCommand]
    private void FiltraPerStato(string stato)
    {
        FiltroStatoAttivo = (FiltroStatoAttivo == stato) ? "Tutti" : stato;
        ApplicaFiltri();
        StatusBarMessage = FiltroStatoAttivo == "Tutti"
            ? "Filtro stato rimosso"
            : $"Filtro attivo: {FiltroStatoAttivo}";
    }

    [RelayCommand]
    private void TornaHome() => _tornaAllaHome.Invoke();

    [RelayCommand]
    private void NuovoProcedimento()
    {
        var nuovo = new ProcedimentoItem
        {
            Rg = $"2026-{Random.Shared.Next(500, 999)}",
            Stato = "Da fare",
            StatoIcon = "📝",
            StatoBadgeColor = "#FEF3C7",
            Nome = "NUOVO PERIZIANDO",
            Anno = "2026",
            Giudice = "AGOSTINI RAFFAELE",
            Ricorrente = "NUOVO RICORRENTE",
            Resistente = "CONTROPARTE S.P.A.",
            Note = "Nuovo fascicolo creato."
        };
        TuttiProcedimenti.Insert(0, nuovo);
        ApplicaFiltri();
        SelectedProcedimento = nuovo;
        StatusBarMessage = $"Creato nuovo procedimento {nuovo.Rg}";
    }

    [RelayCommand]
    private void EliminaProcedimento()
    {
        if (SelectedProcedimento is null) return;
        var rg = SelectedProcedimento.Rg;
        TuttiProcedimenti.Remove(SelectedProcedimento);
        ApplicaFiltri();
        SelectedProcedimento = ProcedimentiFiltrati.FirstOrDefault();
        StatusBarMessage = $"Procedimento {rg} rimosso dalla lista.";
    }

    [RelayCommand]
    private void SalvaProcedimento()
    {
        if (SelectedProcedimento is null) return;
        StatusBarMessage = $"💾 Procedimento {SelectedProcedimento.Rg} ({SelectedProcedimento.Nome}) salvato alle {DateTime.Now:HH:mm:ss}";
    }

    [RelayCommand]
    private void RiassumiComunicazioneAi(ComunicazioneTelematicaItem? item)
    {
        if (item is null) return;
        _apriAiConPrompt.Invoke($"Riassumi in modo semplice questa comunicazione PEC del {item.Data} ({item.Oggetto}): {item.Dettagli}");
    }

    [RelayCommand]
    private void ApriAssistenteAi()
    {
        var rg = SelectedProcedimento?.Rg ?? "";
        _apriAiConPrompt.Invoke($"Analizza lo stato e le scadenze del procedimento RG {rg}");
    }
}
