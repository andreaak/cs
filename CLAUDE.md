# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Repository layout

This is a personal monorepo of independent C# sandbox/learning projects, not one product. Each top-level folder (`HtmlParser`, `SocialNetwork`, `ASPMVCTest`, `CS_TDD`, `Patterns`, `Note`, `Utils`, `WorkTools/*`, ...) has its own `.sln` and its own `packages/` folder (old-style NuGet `packages.config`). There is no root solution, no CI, no lint config, and no README. Work inside a single project folder and build its `.sln`.

Most projects are legacy .NET Framework (csproj in the old non-SDK style, with explicit `<Compile Include>` entries and `HintPath` references into `..\packages`). Because of that:
- A new `.cs` file must also be added to the `.csproj`, or it is not compiled.
- Build with Visual Studio's MSBuild after restoring packages, for example `nuget restore <sln>` then `msbuild <sln> /p:Configuration=Debug`. `dotnet build` does not work for these old-style projects.
- The exception is `HtmlParser/HtmlParserCore`, which is SDK-style (`net8.0`) and builds with `dotnet build` / `dotnet run`.
- Tests, where they exist (`ASPMVCTest/TaskManager.Web.Tests`, `SocialNetwork/UnitTests`, `SocialNetwork/IntegrationTests`, `Utils/Utils_Test`, `CS_TDD`), run through Visual Studio Test Explorer or `vstest.console.exe <test dll>`. Use `/Tests:<name>` to run a single test.

## HtmlParser (the actively developed project)

`HtmlParser/HtmlParser.sln` contains two projects:
- `HtmlParser/HtmlParser` is a .NET Framework 4.8 console app. It is a personal toolkit that scrapes dictionaries and calls OpenAI to build German/English vocabulary data. All of the current work is here.
- `HtmlParser/HtmlParserCore` is an older/smaller `net8.0` console app with its own `Program.cs`, `LinkParser` and `MonolitParser`.

### How it runs
`Program.Main` has no CLI arguments. It reads `list.txt` from the working directory, which is normally `bin/Debug`.
- The **first line** is a command line, parsed by `ParametersProvider.Parse`. It is the action name (for example `deru`, `dwds`, `dicleo`, `gpt_desc`, `gpt_audio`, `enru`) followed by flags such as `ord`/`noord`, word types (`verb`, `subst`, `adj`, `adv`, `präp`, `konj`, `pron`, `all`, `complex`) and language flags. Word types combine as a `WordType` flags enum.
- The **remaining lines** are the input words, passed to `ILanguageParser.Parse(IList<string>)`.
- `gpt_desc verb de prep` (`GetDeRuAIDescParser` with the `prep` flag) takes tab-separated lines `verb<TAB>[sich]<TAB>preposition` and writes a GPT description card of that verb with that preposition (`AIPrompt.CreateVerbPrepDescription`). `example verb prep` (`GetDeRuExampleParser`) does the same for examples (`CreateVerbPrepExample`).
- Output goes to files in the working directory (`out.txt`, `notFound.txt` and similar).
- The `switch (parameters.Action)` in `Program.GetParser` is the registry of actions. A new action means a new parser class plus a `case` there.

### Architecture
- **Parsers** in `Language/*.cs` each implement `ILanguageParser` (declared in `Language/HTMLClients/LanguageParser.cs`). They usually derive from `LanguageParser`, which derives from `HtmlReader`. Examples are `TranslateDeRuParser`, `TranslateCollinsVocabularyParser` and `TranslateDWDSVocabularyParser`.
- **Containers** in `Language/Containers/*TranslationContainerFactory.cs` hold the per-site scraping logic. Each factory turns a site's HTML (Pons, Collins, DWDS, DicLeo, Verbformen, Wiki, Cambridge, WortBedeutung) into `TranslationContainer` / item models under `Language/Model/Words` (`DeRuItem`, `DWDSItem`, `CollinsItem`, ...). New site support goes in a new factory, which a parser then consumes.
- **HTML fetching** is in `Language/HTMLClients`. `IHtmlClient` has `DefaultHtmlClient` and `LeoHtmlClient` (Selenium-based) implementations. Pages are parsed with HtmlAgilityPack.
- **AI layer** is `Language/Extensions/AIProvider.cs`, `AIPrompt.cs` and `GPT.cs`. `AIProvider` chooses a prompt per `WordType` and language. `AIPrompt` holds the prompt text, formerly `GermanVerbExamplesPrompt`. `GPT` wraps the OpenAI SDK for chat and for TTS (`GenerateSound`, which merges audio with NAudio and writes mp3s to a hardcoded `D:\Speech to Text\` path).
- Several paths and settings are hardcoded to the author's machine (`D:\...` paths, the model name `gpt-4.1-mini`). Check the code before running parsers.

### OpenAI key
`GPT.cs` reads the key from the `OPENAI_API_KEY` environment variable, or from `OpenAIApiKey` in `HtmlParser/HtmlParser/secrets.config` (git-ignored, referenced from `App.config`; copy `secrets.config.example`). The program throws at startup of `GPT` if neither is set. Never hardcode a key.
