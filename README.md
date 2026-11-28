# PowerQuest Hebrew

Hebrew (right-to-left) text for adventure games made with [PowerQuest](https://powerquest.powerhoof.com), Powerhoof's free point-and-click toolkit for Unity, plus a playable demo: PowerQuest's own template adventure translated into Hebrew.

PowerQuest draws text with Unity's `TextMesh`, which lays letters out left to right in the order they are stored. Hebrew therefore comes out backwards. This add-on fixes that from the game side, without changing any PowerQuest file.

**Play the demo:** link to be added when the repository is published.

## What it does

- Hebrew lines read right to left in speech, narrator boxes, dialog options, hover text, menus and labels.
- Numbers, English words and names inside a Hebrew line keep their own order; brackets face the right way.
- Long lines wrap correctly: the first words are on the top line.
- A font per language. Hebrew can use a smooth, high-resolution font while English keeps its pixel font.
- The dialog option list is right-aligned in Hebrew and left-aligned in other languages.
- It works with PowerQuest's own text tools: text ids, translations, and switching language while the game runs.

## Tested with

- Unity 6000.3.13f1
- PowerQuest beta 0.20.13, default (one/two-click) template
- Editor play mode on macOS and a WebGL build in a Chromium browser

Other versions are untested. The add-on reads some private members of PowerQuest's `QuestText`, so a PowerQuest update that renames them will show a compile error in `QuestTextRtl.cs`.

## Install in your own PowerQuest project

1. Copy the folder `Assets/PowerQuestHebrew` into your project's `Assets` folder (or import the `.unitypackage` from the releases page).
2. In Unity choose **Tools > PowerQuest Hebrew** and pick one:
   - **Set up, with Hebrew as the language written in the scripts**: Hebrew becomes the first language.
   - **Set up, with Hebrew as a translation**: Hebrew is added after your existing languages.

The setup command changes three things, and can be run again safely:

- **Language list** (Tools > Game Text Tools > Languages): adds `HE` and marks it right-to-left with the Custom Data entry `rtl`.
- **SystemText prefab**: adds a *Language Fonts* list and gives Hebrew the bundled Heebo font.
- **Dialog tree gui prefab and room prefabs**: adds small helpers that right-align the option list, keep its rows apart, and keep text inside rooms smooth.

Switch language in game code as usual: `Settings.Language = "HE";`

## Writing Hebrew

- Write Hebrew straight into the quest scripts: `yield return C.Dave.Say("שלום");`. Script names (`Dave`, `Kitchen`) stay in Latin letters; the names players see are the descriptions, which can be Hebrew.
- **Never use the keyboard's double quote inside a line.** PowerQuest's *Process Text From Scripts* turns an escaped `\"` into a bare quote and the script stops compiling. For abbreviations use the Hebrew gershayim `״` (U+05F4) and geresh `׳` (U+05F3).
- A line that carries a value cannot use C# interpolation once it is translated. Use `string.Format( SystemText.Localize("לחצת {0} פעמים"), count )`.
- Put each `SystemText.Localize("...")` on its own line of code. Game Text Tools reads several on one line as a single text.
- Export to CSV with the **Google Sheets** (UTF-8) encoding. The Excel option destroys Hebrew.

## Fonts

Select the SystemText prefab and find **Language Fonts**. Each entry has:

| Setting | Meaning |
|---|---|
| Language Code | The code from the language list, for example `HE` |
| Font | Any font asset that contains the language's letters |
| Smooth | On: letters are drawn at screen resolution. Off: the text keeps its prefab's style, which suits a pixel font |
| Resolution Scale | How many times finer than the game's pixel grid the letters are drawn (4 suits a 180 pixel high game) |
| Size Scale | Text size compared with the prefab's own font |
| Line Spacing Scale | Distance between lines compared with the font's own |

A language with no entry keeps the font each text prefab already has. The bundled font is Heebo Regular, which also contains gershayim and geresh.

## Limits

- **Typewriter effect:** switched off for text that contains Hebrew; the line appears at once.
- **Vowel points (nikud):** not supported. `TextMesh` cannot position them.
- **Arabic:** letters are reordered but not joined, so Arabic is not supported.
- **Text input fields and the text parser:** not adapted.
- **Lip-sync:** PowerQuest's Rhubarb launcher is Windows-only and uses an English recognizer; nothing here changes that.
- **Row spacing of the dialog list** is set through a private field of PowerQuest's dialog gui. If a PowerQuest update renames it, the helper logs one warning and switches itself off.

## How it works

- `BidiText` turns each wrapped line into display order, following the implicit rules of the Unicode Bidirectional Algorithm. It has 15 Edit Mode tests (Window > General > Test Runner).
- `QuestTextRtl` is a partial class of PowerQuest's `QuestText`. It listens for the end of `SetText`, applies the language's font, and replaces what the `TextMesh` and its outline copies show.
- `LanguageFonts`, `RtlAlignText`, `DialogOptionSpacing` and `SmoothRoomText` are small components the setup command adds.

## The demo

The project in this repository is PowerQuest's template demo with every line translated (`docs/hebrew-translation.md` has the full table). Hebrew is written in the scripts and the original English is the second language; the Options menu (F1) switches between them. The two characters are shown as משה and יוסי.

Open `Assets/Game/Rooms/Title/SceneRoomTitle.unity` and press Play.

## Licences and credits

- The add-on in `Assets/PowerQuestHebrew` (code and tests): MIT, see `LICENSE`.
- PowerQuest, its template demo and art: © Powerhoof Pty Ltd, MIT, see `Assets/PowerQuest/Licence.txt`.
- Heebo: © The Heebo Project Authors, SIL Open Font License 1.1, see `Assets/PowerQuestHebrew/Fonts/Heebo-OFL.txt`.
- The template's pixel fonts in `Assets/Fonts` have their own licences, some of them non-commercial: see `Assets/Fonts/_FontNotes.txt` and `Assets/Fonts/LicenceReadMe.txt`.
