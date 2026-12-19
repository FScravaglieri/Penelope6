# Penelope 6 - .NET 10 + Avalonia 12.2.2 Cross-Platform

Progetto strutturato sul modello `CalypsoMobile`, aggiornato a **Avalonia UI 12.2.2** e **.NET 10** con **CommunityToolkit.Mvvm**, pronto per **Visual Studio 2026**.

## Struttura della Soluzione
- **Penelope6**: Libreria condivisa (`net10.0`) con ViewModels, Modelli, Servizi (`PenelopeAiService`) e Viste adattive (`MainView.axaml`).
- **Penelope6.Desktop**: Progetto eseguibile per **Windows** e **macOS** (Apple Silicon & Intel).
- **Penelope6.Android**: Progetto mobile per **Android** (smartphone e tablet) aggiornato alle API di Avalonia 12 (`AvaloniaMainActivity` senza metodi rimossi).
- **Penelope6.iOS**: Progetto mobile per **iPhone**, **iPad** e **Mac Catalyst**.

## Aggiornamenti Specifici Avalonia 12.x applicati
1. **Pacchetti 12.2.2** centralizzati in `Directory.Build.props`.
2. **DevTools 12**: utilizzo di `AvaloniaUI.DiagnosticsSupport` al posto del rimosso `Avalonia.Diagnostics`.
3. **Android 12**: `MainActivity.cs` aggiornato rimuovendo `CustomizeAppBuilder` (rimosso nelle breaking changes di Avalonia 12) e configurando `AppBuilder` tramite `Program` / `App`.
4. **Compiled Bindings**: abilitati di default con `x:DataType` espliciti su tutte le viste e i template.
