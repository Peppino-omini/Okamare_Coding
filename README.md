# Okamare – Demo survival horror a telecamere fisse

Demo di un survival horror in terza persona ispirato ai primi Resident Evil, sviluppata in **Unity** con **C#**.
Questo repository raccoglie gli script principali che ho scritto per il progetto.

![Screenshot del gioco](<img width="1280" height="719" alt="Screenshot 2026-12-03 151505" src="https://github.com/user-attachments/assets/cb670cec-383f-4e4c-8bce-41c96a57e54e" />)

▶️ **Video di gameplay:** [https://www.youtube.com/watch?v=o6Ue-6Mgzmg]

## Caratteristiche principali

- **Telecamere fisse dinamiche:** il passaggio tra le telecamere avviene tramite zone trigger e tiene conto della direzione del giocatore
- **Controlli "tank" classici:** movimento e rotazione rispetto al personaggio, corsa e girata rapida di 180° (quick turn)
- **Sistema di mira e sparo:** layer di animazione dedicato alla mira, con fusione graduale, gestione delle munizioni e aggiornamento della UI
- **Inventario a slot:** raccolta delle armi, equipaggiamento dall'inventario e pausa del gioco mentre è aperto
- **Interazioni ambientali:** esame di oggetti e porte con descrizioni testuali, porte chiuse a chiave
- **Passi dinamici:** il suono dei passi cambia in base alla superficie, rilevata con un raycast

## Script

| Script | Cosa fa |
|---|---|
| `GameManager.cs` | Gestore centrale (singleton): interazioni, inventario, pausa, UI, audio dei passi, contatore FPS |
| `PlayerManager.cs` | Movimento basato su Rigidbody, animazioni (Animator), mira e sparo |
| `Controls.cs` | Lettura dell'input del giocatore, con supporto a tastiera e mouse |
| `CameraSwitch.cs` | Cambio di telecamera tramite trigger |
| `Door.cs` | Interazione con le porte, porte chiuse e chiavi richieste |
| `PropInteraction.cs` | Esame degli oggetti con testo descrittivo |
| `Weapon.cs` | Dati delle armi raccoglibili |

## Controlli

| Azione | Tasto |
|---|---|
| Movimento / rotazione | W A S D |
| Corsa | Shift + W |
| Girata rapida | Q (o indietro + Azione) |
| Interagisci | E |
| Mira / Spara | Tasto destro / Tasto sinistro del mouse |
| Inventario | Tab |
| Pausa | Esc |

## Tecnologie

- Unity [6.000.3.5f2] · C#
- Animator (layer, crossfade, animation event)
- Fisica Unity (Rigidbody, trigger, OverlapSphere, Raycast)
- Coroutine per le transizioni della UI

## Note

Progetto a scopo formativo e di portfolio, non pubblicato. Il repository contiene solo il codice che ho scritto. Gli asset di terze parti non sono inclusi.

## Autore

**Giuseppe Vicedomini** – Junior C# Developer | Unity
📧 g.vicedomini3@libero.it
