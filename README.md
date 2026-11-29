# PowerQuest Hebrew

Hebrew (right-to-left) text for adventure games made with [PowerQuest](https://powerquest.powerhoof.com), Powerhoof's free point-and-click toolkit for Unity, plus a playable demo: PowerQuest's own template adventure translated into Hebrew.

PowerQuest draws text with Unity's `TextMesh`, which lays letters out left to right in the order they are stored. Hebrew therefore comes out backwards. This add-on fixes that from the game side, without changing any PowerQuest file.

This is an unofficial project. It is not made, endorsed or supported by Powerhoof.

**Download:** [latest release](https://github.com/mtklng/powerquest-hebrew/releases/latest)

![Hebrew dialog options in the demo, aligned to the right](docs/images/screenshot.png)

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

Other versions and templates are untested. The add-on reads some private members of PowerQuest's `QuestText`, so a PowerQuest update that renames them will show a compile error in `QuestTextRtl.cs`.

## Before you import: pick the right package

| Package | What is in it | Use it for |
|---|---|---|
| **Add-on**: the folder `Assets/PowerQuestHebrew`, or `PowerQuestHebrew.unitypackage` | Only the Hebrew add-on | Your own game, new or existing |
| **Demo template**: `HebrewGameTemplate.unitypackage` | The whole translated demo game, plus the add-on | A new, empty project only |

> [!WARNING]
> **Never import the demo template into a project that has your game in it.** It replaces the files that define a game, including `PowerQuest.prefab`, `QuestScriptAutos.cs`, `GlobalScript.cs` and `SystemText.prefab`. In a test on an existing game it overwrote 53 files, dropped the game's own characters, items, rooms and dialog from PowerQuest, and left it failing to compile, with at least 40 different errors. Only version control or a backup brings the game back. To add Hebrew to your game, use the add-on.

Neither package contains PowerQuest itself, so install PowerQuest first. Both packages are attached to the [releases](https://github.com/mtklng/powerquest-hebrew/releases).

## Unity 6: settings PowerQuest needs

PowerQuest 0.20.13 turns on its Unity 6 fixes only when the symbol `UNITY_6000_OR_NEWER` is defined, and Unity does not define it. Without it the console shows a `TextField` exception when prefabs load. Add the symbol in **Edit > Project Settings > Player > Other Settings > Scripting Define Symbols**, for every platform you build for. Neither package can set this for you. The demo project in this repository already has it for desktop, WebGL, Android and iOS.

A new Unity 6 project also needs these before PowerQuest runs: remove the **Visual Scripting** package, set **Active Input Handling** to **Both**, and accept Unity's script update prompt when importing PowerQuest.

## Install the add-on in your own game

1. Back up your project, or commit it to version control.
2. Copy the folder `Assets/PowerQuestHebrew`, **including its `.meta` files**, into your project's `Assets` folder (or import the add-on package).
3. In Unity choose **Tools > PowerQuest Hebrew** and pick one:
   - **Set up, with Hebrew as the language written in the scripts**: Hebrew becomes the first language.
   - **Set up, with Hebrew as a translation**: Hebrew is added after your existing languages.

The setup command changes three things, and can be run again safely:

- **Language list** (Tools > Game Text Tools > Languages): adds `HE` and marks it right-to-left with the Custom Data entry `rtl`.
- **SystemText prefab**: adds a *Language Fonts* list and gives Hebrew the bundled Heebo font.
- **Dialog tree gui prefab and room prefabs**: adds small helpers that right-align the option list, keep its rows apart, and keep text inside rooms smooth.

Tested on one existing game: importing the add-on only added files, and the setup command then changed three prefabs without removing anything.

Switch language in game code as usual: `Settings.Language = "HE";`

### Updating the add-on, and avoiding duplicates

- Importing a newer add-on **overwrites any edits you made to its scripts**. Your font settings are kept, because they live in your own SystemText prefab.
- If you moved the add-on's files to another folder, Unity updates them where they are, and files that are new in the update can land in `Assets/PowerQuestHebrew`. The project still works with the files in two places.
- Keep **one copy** of the scripts. A second copy, for example `.cs` files copied by hand without their `.meta` files, causes `already contains a definition` compile errors. Delete the extra copy.

## Install the demo template in a new project

Only for a new project with nothing of yours in it.

1. Create a 2D Unity project and import PowerQuest.
2. In the PowerQuest window choose the **Default** template and press **Set it up!** Do this first: the button also adds PowerQuest's shaders and the room scenes to your build settings, which importing a package does not do.
3. On Unity 6, apply the settings in the Unity 6 section above.
4. Import `HebrewGameTemplate.unitypackage` and accept all files. It replaces the English demo, and the game then starts in Hebrew.

Do not import it into a project set up with the 9-Verb, HD or Text Parser template: it shares many files with them, and the mix is untested.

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

This copy of PowerQuest leaves out its four game template packages and three of the template's fonts, so its **Set it up!** button cannot create a new game here. To start a game of your own, download PowerQuest from [Powerhoof](https://powerquest.powerhoof.com).

## Licences and credits

- The add-on in `Assets/PowerQuestHebrew` (code and tests), the Hebrew translation and the documentation: MIT, see [LICENSE](LICENSE) and [NOTICE.md](NOTICE.md).
- PowerQuest and its template demo: © Powerhoof Pty Ltd, shared under PowerQuest's licence (MIT with notes), see `Assets/PowerQuest/Licence.txt`.
- Heebo: © The Heebo Project Authors, SIL Open Font License 1.1, see `Assets/PowerQuestHebrew/Fonts/Heebo-OFL.txt`.
- Pixel fonts in `Assets/Fonts`, with details in `Licence.txt` and `LicenceReadMe.txt` there:
  - Beneath a Steel Sky, LucasArts SCUMM and Sierra fonts by [Goatmeal](https://fontstruct.com/fontstructors/140159/goatmeal): [CC BY-NC-SA 3.0](http://creativecommons.org/licenses/by-nc-sa/3.0/), **non-commercial only**.
  - Lucasfont Alternate by Patrick H. Lauke: [CC BY 3.0](http://creativecommons.org/licenses/by/3.0/).
  - Crawl fonts: © Powerhoof.
- The demo draws its English text with the Beneath a Steel Sky and Crawl fonts. Replace the non-commercial ones before using it commercially.
