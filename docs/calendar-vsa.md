# CalendarApp vertical slices

CalendarApp is a Blazor Server app organized by feature. The pattern comes from the LivingMessiah PWA at `LivingMessiah/PWA` on `main`, adapted for this host. The agent checklist is the `calendar-vsa` skill (`.grok/skills/calendar-vsa/SKILL.md`). This file is the map and the record of how the layout was chosen.

## What the PWA contributed

The PWA groups each route with the components that exist for that route:

```
PWA/Features/<Feature>/
```

`FeastDayPlanner` is the example that also has data access. Its `Data/ServiceCollectionExtensions.cs` exposes `AddFeastDayPlanner()`, and `PWA/Program.cs` calls that method. Pages stay in the feature. Shared chrome stays in `Layout/` and `Components/`.

Components that more than one app renders, and that do not use CalendarApp types, live in the `RCL` Razor Class Library (`Microsoft.NET.Sdk.Razor`). The PWA imports them with `@using RCL.Components`. `TableTemplate`, `SelectorDropDown`, and `LoadingComponent` are the library components. `PageHeader` renders the title and links for Home, About, Constellations, and Month Days Diff. It takes `Nav`, so it stays in `CalendarApp/Components`.

The PWA project itself is Blazor WebAssembly. CalendarApp was already Blazor Server (`Microsoft.NET.Sdk.Web`, interactive server components). This migration kept that host. These PWA pieces were not brought over:

- Service worker and PWA updater
- Serilog browser console
- Aspire service discovery and the Azure Functions HTTP client
- The LivingMessiah `RCL` packages for blob storage

## Resulting layout

`CalendarConjunction.sln` contains `CalendarApp` and `RCL`. The library does not reference the app.

```
RCL/Components/
  LoadingComponent.razor
  SelectorDropDown.razor
  TableTemplate.razor

CalendarApp/
  _Imports.razor                 imports, including RCL.Components
  Program.cs
  Components/                    host shell and app-shared widgets
    App.razor
    Routes.razor
    DatePickerFilterModal.razor
    PageHeader.razor
    RoshKodeshCoordinates.razor   moonrise and moonset for one Rosh Kodesh; Planner renders it
    Layout/
    Pages/Error.razor
    Pages/NotFound.razor
  Features/
    Home/Index.razor             /
    Home/MonthCalendar.razor     month grid
    Home/NewMoon.razor           New Moon modal from the Rosh Kodesh erev icon (last visible, invisible, declared at sunset)
    Home/NewMoonSteps.cs         three-row table for that modal
    Home/FooterParashaCard.razor Saturday parasha rows for the month on screen
    Home/PrintParashaWeek.razor  print-only Torah, Haftorah, Brit beside each Saturday
    Home/Data/HebrewCalendar.cs  month grid for YearHelper.MinDate through MaxDate
    YearSummary/Index.razor      /summary and /summary/{year}; year defaults to the current Gregorian year (Nav.YearSummary links to /summary)
    YearSummary/PreviousOrNextButton.razor  previous and next Gregorian year (icon only); feature-local Enums/Direction
    YearSummary/Data.cs          feast and Rosh Kodesh rows for that Gregorian year
    About/Index.razor            /about
    Constellations/Index.razor   /constellations
    Constellations/Enums/        ConstellationSign (12 signs + Decans overview image); album Direction
    MonthDaysDiff/Index.razor    /MonthDaysDiff
    NewMoonSmokeTest/NewMoonSmokeTest.razor  /NewMoonSmokeTest; Moons.cs vs InvisibleMoonIndex day gap; Gregorian Year Filter defaults to the current year (DatePickerFilterModal)
    Roshkodesh/Index.razor       /roshkodesh
  Enums/  Constants/  Models/  Services/  NewMoon.Data.cs is generated for 2023-2033 (through Tevet 2033-12-22)

tools/NewMoonGen                 writes CalendarApp/Constants/NewMoon.Data.cs

CalendarApp.Tests/               mirrors CalendarApp and RCL relative paths; no Layout, Components, or Razor copies
  Constants/NewMoonTests.cs
  Features/NewMoonSmokeTest/DataTests.cs
  Features/YearSummary/DataTests.cs
  Features/Home/LunarDateSmokeTests.cs
  Enums/FeastDayBadgeTests.cs
  RCL/Features/Parasha/TriennialForDateTests.cs
```

`_Imports.razor` sits next to `CalendarApp.csproj`. A copy under `Components/` would not apply to `Features/`, so there is one file.

`CalendarApp.Tests` namespaces match folders under that project (`CalendarApp.Tests.Features.YearSummary`, `CalendarApp.Tests.RCL.Features.Parasha`). Put a new test next to the production type it covers. Types in `RCL` use the `RCL/` prefix because `CalendarApp.Tests` is the only test project.

## Where each former page went

| Was | Now | Why |
| --- | --- | --- |
| `Components/Pages/Home.razor` | `Features/Home/Index.razor` | Route `/` |
| `Components/FilterCard.razor`, `EventFilterModal.razor`, `Pages/PlannerTable.razor`, `Pages/MonthCalendar.razor` | `Features/Home/` | Only Home renders them. Month view is a Home toggle, not its own route. |
| `Components/Pages/About.razor` | `Features/About/Index.razor` | Route `/about` |
| `Components/Pages/Constellations.razor` and its tables and photo album | `Features/Constellations/` | Route `/constellations`. The page file is `Index.razor`. `MainTable` and `PhotoAlbum` read `ConstellationSign`. |
| `Models/ConstellationDTO.cs`, `DecanDTO.cs`, `BibleNamedConstellationsDTO.cs`, `Helpers/KeyVerseHelper.cs` | `Features/Constellations/` | `ConstellationDTO` was replaced by `Enums/ConstellationSign.cs`. `DecanTableDTO` looks up `ConstellationSign` by name. `BibleNamedConstellationsDTO` and `KeyVerseHelper` stay in the feature. Namespace is `CalendarApp.Features.Constellations` (enums: `.Enums`). |
| `Components/Pages/MonthDaysDiff.razor` | `Features/MonthDaysDiff/Index.razor` | Route `/MonthDaysDiff` |
| `Components/Pages/PageHeader.razor` | `Components/PageHeader.razor` | Home, About, Constellations, and Month Days Diff render it. It takes `Nav`, a CalendarApp type. |
| `Components/TableTemplate.razor`, `Components/SelectorDropDown.razor` | `RCL/Components/` | Used across features, no CalendarApp types. `LoadingComponent.razor` is there too. |
| (new) | `Enums/Nav.cs` | SmartEnum of every `@page` route. `PageHeader` reads its title and icon. `YearSummary` is `/summary`, title Year Summary, icon `fa-solid fa-list`. |
| `Features/Home/PrintYearSummary.razor`, `PrintYearSummary.razor.css`, `PrintYearSummaryData.cs` | `Features/YearSummary/Index.razor`, `Index.razor.css`, `PreviousOrNextButton.razor`, `Data.cs` | Own route `/summary/{Year:int?}`. Missing year uses the current Gregorian year. Tests live at `CalendarApp.Tests/Features/YearSummary/DataTests.cs`. |
| `Components/DatePickerFilterModal.razor` | unchanged | Home and Month Days Diff both open it, and it uses `YearHelper` |
| `Components/Pages/Error.razor`, `NotFound.razor`, `Layout/`, `App.razor`, `Routes.razor` | unchanged | Host shell. `Routes.razor` still binds `Pages.NotFound`. |
| `Enums/`, `Constants/`, `Models/CalendarGridRow.cs`, `Models/MonthSpan.cs`, `Services/ConstantCalendar.cs` | unchanged | Planner and Month Days Diff use this calendar data. Home's month grid reads it through `Features/Home/Data/HebrewCalendar.cs` |

Keep existing URLs when moving a page. Year Summary is an exception: it moved from `/{year}/summary` to `/summary/{year}` so the year can be omitted and default to the current Gregorian year.

## Adding another feature

Run `/calendar-vsa`, or ask to add a page. The skill tells the agent to put the route in `CalendarApp/Features/<Feature>/`, to put a shared host-agnostic component in `RCL/Components`, and to register a feature service with an `Add*` extension called from `Program.cs`. No feature has a service yet, so `Program.cs` has no `Add*` call. Update the tree in this file when a feature or a shared component is added. Put tests in `CalendarApp.Tests` at the same relative path as the type they cover.
