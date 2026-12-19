using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Penelope6.Models;

namespace Penelope6.Services;

public class PenelopeAiService
{
    public async Task<string> ChiediAsync(string domanda, IEnumerable<EventoProcedimento> eventi, string ufficioSelezionato)
    {
        await Task.Delay(350);

        if (string.IsNullOrWhiteSpace(domanda))
            return "Scrivi o detta una domanda (es. 'Riassumi gli ultimi eventi' oppure 'Filtra Ascoli Piceno').";

        var q = domanda.Trim().ToLowerInvariant();
        var lista = eventi.Where(e => !e.IsNascosto).ToList();

        if (q.Contains("riassum") || q.Contains("spiega") || q.Contains("comunica"))
        {
            var ultimo = lista.FirstOrDefault();
            if (ultimo == null)
                return "Non ci sono eventi visibili da riassumere al momento.";

            return $@"📋 Sintesi AI per RG {ultimo.Rg} ({ultimo.Ufficio}):
" +
                   $@"• Tipo: {ultimo.Evento} del {ultimo.Data}
" +
                   $"• Dettaglio: {ultimo.RiassuntoAi}";
        }

        if (q.Contains("quanti") || q.Contains("totale") || q.Contains("nuov"))
        {
            var perUfficio = lista.Count(e => e.Ufficio.Equals(ufficioSelezionato, StringComparison.OrdinalIgnoreCase));
            return $"Hai {lista.Count} eventi attivi in totale, di cui {perUfficio} presso {ufficioSelezionato}.";
        }

        var match = lista.Where(e =>
            e.Rg.Contains(q, StringComparison.OrdinalIgnoreCase) ||
            e.Note.Contains(q, StringComparison.OrdinalIgnoreCase) ||
            e.Ufficio.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();

        if (match.Count > 0)
        {
            var righe = string.Join("", match.Take(3).Select(m => $"• {m.Data} | RG {m.Rg} - {m.Evento} ({m.Note})"));
            return $"Ho trovato {match.Count} corrispondenze: {righe}";
        }

        return $"Ho analizzato i procedimenti per {ufficioSelezionato}. Puoi chiedermi di riassumere una comunicazione, cercare un numero RG o filtrare per tribunale.";
    }
}
