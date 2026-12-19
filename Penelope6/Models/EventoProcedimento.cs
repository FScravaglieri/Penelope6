namespace Penelope6.Models;

public class EventoProcedimento
{
    public string Badge { get; set; } = "G";
    public string Data { get; set; } = string.Empty;
    public string Rg { get; set; } = string.Empty;
    public string Evento { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
    public string Ufficio { get; set; } = string.Empty;
    public string Registro { get; set; } = string.Empty;
    public string RiassuntoAi { get; set; } = string.Empty;
    public bool IsNascosto { get; set; }
}
