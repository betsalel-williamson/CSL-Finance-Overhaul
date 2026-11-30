# Game UI test framework

**Audience:** Cities: Skylines (CS1) modders who want automated tests that drive their mod's real UI
inside the running game, and Finance Overhaul contributors who want to know how ours works. For this
repo's commands and step list, see [Testing](./testing.md).

Finance Overhaul tests its UI with plain-text scenarios that the mod runs inside the game. A
scenario clicks buttons, types into fields, advances game days, checks what is on screen and takes
screenshots. A shell script hands the scenario to the game and reads back PASS or FAIL. It needs no
macOS Accessibility or Screen Recording permission and no extra tool in the game: the mod drives
itself. About 90 scenarios cover this mod's windows, dialogs, options and Harmony patches.

The code is MIT licensed. Copy the pattern or the files into your own mod.

## How it works

```text
scripts/game-ui-test.sh                         the running game (--dev build of the mod)
───────────────────────                         ───────────────────────────────────────────
1. note the mod log's length
2. copy x.uitest to the trigger file  ───────▶  3. UiTestRunner.Update() sees the file
   (next to the mod's settings file)               (checks once a second), reads it,
                                                   deletes it, starts a coroutine
                                                4. runs each step: drive the UI, wait
                                                   frames or seconds, check the result
                                                5. runs every line after "cleanup:"
                                                6. puts the player's state back
7. read the log from step 1's offset  ◀───────  7. logs "uitest: PASS name" or
   until PASS or FAIL (or a timeout)               "uitest: FAIL name step N 'line': why"
8. exit 1 if any scenario failed
```

Three parts:

| Part                                | What it is                                                                                                                                                   |
| ----------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Scenario (`tests/game-ui/*.uitest`) | A text file: one step per line, `#` comments, an optional `cleanup:` line after which every step always runs.                                                |
| Runner (`mod/Dev/UiTestRunner*.cs`) | A `MonoBehaviour` in the mod. It polls for the trigger file and runs the scenario as a Unity coroutine, so a step can wait for frames, seconds or game days. |
| Driver (`scripts/game-ui-test.sh`)  | Copies each scenario to the trigger file, waits for its result line in the mod's own log file, prints the step lines and the result, and sets the exit code. |

The game and the shell share nothing but two files: the trigger file and the mod's log. Nothing
listens on a port, and the test needs no window focus, so you can keep working while it runs.

### A scenario

```text
# A limit buy at or above the price fills on the next day's price.
name a limit at or above the price fills on the next daily price
remember Oil
show-buy Oil
click FinanceOverhaulOrderTab-Limit
type FinanceOverhaulShareAmountField 3
type FinanceOverhaulLimitPriceField 100000
click Button
expect-orders-delta 1
run-days 2
expect-log orders: filled
expect-owned-delta Oil 3
cleanup:
cancel-new-orders
sell-back Oil 3
close-dialog
```

`scripts/game-ui-test.sh tests/game-ui/05-limit-fills-next-day.uitest` prints each step as it
passes, then `PASS  tests/game-ui/05-limit-fills-next-day.uitest`. With no argument it runs every
scenario in order.

### Steps

A step is a command word and up to two arguments; the rest of the line is the last argument. The
runner asks each step group in turn (`UiTestRunner.Trading.cs`, `.Expect.cs`, `.Monitor.cs` and so
on, one file per area) until one knows the command; none knowing it fails the step with "unknown
step". The generic steps, worth having in any mod:

| Step                               | What it does                                                                                        |
| ---------------------------------- | --------------------------------------------------------------------------------------------------- |
| `name TEXT`                        | The scenario's title in the result line.                                                            |
| `click CONTROL`                    | `SimulateClick()` on the shown control with that `name`.                                            |
| `type FIELD TEXT`                  | Focus the text field, set its text, unfocus it: what a player's typing and Tab leave behind.        |
| `keys FIELD TOKENS`                | Real key presses, one a frame, through the field's own key handling (caret, selection, filters).    |
| `wheel CONTROL NOTCHES`            | The mouse wheel over a control, delivered as the game delivers it (negative is down).               |
| `hover CONTROL FX FY`              | A simulated mouse at that fraction of a control (see [Seams](#seams-for-what-the-game-cant-fake)).  |
| `game-escape`                      | The game's own Esc handling.                                                                        |
| `wait SECONDS`                     | Real time, unscaled, so it works while the game is paused.                                          |
| `run-days N`                       | Unpauses the simulation until the game date moves N days, then pauses it again if it was.           |
| `expect-visible` / `expect-hidden` | The control is shown (it and every parent visible) or not.                                          |
| `expect-text-is CONTROL TEXT`      | A label, button or field reads exactly that.                                                        |
| `expect-log TEXT`                  | The mod's log has that text since the scenario started: checks what has no UI.                      |
| `expect-no-overflow [CONTROL]`     | No shown child sits outside the control (default: the open dialog), and no label cuts its text off. |
| `expect-no-overlap A B`            | Two controls' boxes do not overlap.                                                                 |
| `capture LABEL`                    | `Application.CaptureScreenshot` to `<Mod>-uitest-LABEL.png` beside the settings file.               |

The rest are this mod's own (orders, bonds, the ticker, local IPOs): they set up game state and
check it. [Testing](./testing.md) lists them.

## Driving the UI like a player

The runner calls the same code the game's input would call, so a scenario exercises the mod's real
handlers. Some things it does that are not obvious from the ColossalFramework API:

- **Find controls by name.** `FindControl` looks in the open dialog first, then in every
  `UIComponent` in the scene (`Object.FindObjectsOfType<UIComponent>()`), and takes the first one
  with that `name` whose parents are all visible. Give every control you create a unique, stable
  name (`FinanceOverhaulLimitPriceField`): it is also what makes a scenario readable.
- **Clicks** use `UIComponent.SimulateClick()`, which raises `eventClick` and the `OnClick` virtual
  as the game would. It does not test hit-testing: a click lands even if another window covers the
  button. Check that with `expect-no-overlap` or a `capture`.
- **Typing.** Setting `UITextField.text` skips the field's key handling. `keys` builds a
  `UIKeyEventParameter` (its constructor is not public; found by reflection) and calls the field's
  `OnKeyDown` or `OnKeyPress`, so the caret, selection and any filtering your mod adds run as for a
  player. Wait two frames after each key if the mod reacts to text changes.
- **The mouse wheel** goes through `UIComponent.OnMouseWheelEvenIfInactive` with a
  `UIMouseEventParameter` carrying the notches, which is what the game sends to the control under
  the mouse; it bubbles to parents like the real wheel.
- **Game time.** `run-days` sets `SimulationManager.instance.SimulationPaused = false` and waits for
  the mod's day counter to move, with a deadline. A modal window (the Pause Menu opens on Esc) stops
  the simulation even when unpaused; the failure message says so (`UIView.HasModalInput()`), and
  `game-escape` closes it.
- **Waiting.** Each step is a coroutine: `yield return null` waits one frame,
  `new WaitForSeconds(…)` waits game-time seconds. Wait after anything that animates or refreshes on
  a timer; a step that checks too soon passes on a fast frame and fails on a slow one.

### Seams for what the game can't fake

Some input cannot be simulated through the UI API: the mouse position for a custom hover, for one.
Give the mod a small seam that tests can set and the player never does:

```csharp
internal static class FoPointer
{
    public static Vector2? Test; // set by a test; null means the real mouse

    // Mouse(): Input.mousePosition converted to UI units (y down)

    public static Vector2 Position
    {
        get { return Test ?? Mouse(); }
    }
}
```

The mod's hover code reads `FoPointer.Position`; `hover CONTROL 0.5 0.5` sets `Test`, and the runner
clears it when the scenario ends. Every `Test…` field in this mod follows the same rule: static,
null when unused, reset by the runner at the end whatever happened.

## Keeping the player's city safe

Scenarios run in a real save, usually your own city. The runner treats everything that was there
before the scenario as the player's:

- **`cleanup:` always runs**, even after a failed step. A step that throws fails that step instead
  of killing the coroutine, so cleanup still runs (a scenario once died mid-run and left its changes
  in the city).
- **Snapshot, then restore.** At the start the runner records what a scenario might change (open
  orders, bonds, settings, the info view, the city's cash); at the end it puts each back whether the
  scenario passed or failed, and saves the settings file so a test value never reaches the next
  load.
- **Freeze what is the player's.** Advancing days would fill or expire the player's own orders, so
  the runner freezes every order that existed before the scenario. Notices (Chirper) and pop-up
  dialogs are muted while a scenario runs.
- **Set the state up, never assume it.** A scenario that needs shares buys them and sells them back;
  one that needs a price fixes it with a test-only control. This mod has a test stock (TST) for
  that; `$owned:SYMBOL` reads the current holding when the scenario needs it.

## Players never get it

The runner is compiled into every build but only attached in dev builds. The build writes a
`BuildInfo.ShowDevBuildIdentity` constant from an MSBuild property (`DevBuildIdentity=true`, set by
`scripts/install-mod-local.sh --dev`), and the mod adds `UiTestRunner`, the capture and the recorder
to its root object only when it is true. A release build never polls for the trigger file. If you
would rather not ship the code at all, put the `Dev/` files behind a `<Compile Remove>` for release
builds instead.

## Hot reload

Cities reloads a mod when its `AssemblyVersion` changes (`Major.Minor.*`, see
[Live reload](./live-reload.md)). The runner lives on the mod's one root `GameObject`, which the mod
destroys and recreates on every load, so after a rebuild the next scenario runs the new code in the
same city, with no restart. The loop is: edit, `install-mod-local.sh --dev`, run the scenario.
Reproduce a bug as a scenario first, then fix it until the scenario passes.

## Adding it to your mod

The smallest useful version is one class and one script. Start with this and add steps as you need
them:

```csharp
using System;
using System.Collections;
using System.IO;
using ColossalFramework.IO; // DataLocation
using ColossalFramework.UI;
using UnityEngine;

public class UiTestRunner : MonoBehaviour
{
    // Next to your settings file, e.g. ~/Library/Application Support/Colossal Order/Cities_Skylines
    static string Trigger => Path.Combine(DataLocation.localApplicationData, "MyMod.uitest");
    float nextCheck;
    bool running;

    void Update()
    {
        if (running || Time.unscaledTime < nextCheck) return;
        nextCheck = Time.unscaledTime + 1f;
        if (!File.Exists(Trigger)) return;
        string script = File.ReadAllText(Trigger);
        File.Delete(Trigger);
        running = true;
        StartCoroutine(Run(script));
    }

    IEnumerator Run(string script)
    {
        string name = "scenario", failure = null;
        var steps = new System.Collections.Generic.List<string>();
        var cleanup = new System.Collections.Generic.List<string>();
        var target = steps;
        foreach (string raw in script.Split('\n'))
        {
            string line = raw.Trim();
            if (line.Length == 0 || line.StartsWith("#")) continue;
            if (line == "cleanup:") { target = cleanup; continue; }
            if (line.StartsWith("name ")) { name = line.Substring(5); continue; }
            target.Add(line);
        }

        for (int i = 0; i < steps.Count && failure == null; i++)
        {
            string[] error = { null };
            yield return StartCoroutine(Safe(steps[i], error));
            if (error[0] != null) failure = "step " + (i + 1) + " '" + steps[i] + "': " + error[0];
        }

        foreach (string line in cleanup)
        {
            yield return StartCoroutine(Safe(line, new string[1]));
        }

        // Put back anything the steps changed here.
        Log(failure == null ? "uitest: PASS " + name : "uitest: FAIL " + name + " " + failure);
        running = false;
    }

    // Runs one step; an exception fails the step, never the whole run (cleanup must still run).
    IEnumerator Safe(string line, string[] error)
    {
        IEnumerator step = Step(line, error);
        while (true)
        {
            try { if (!step.MoveNext()) yield break; }
            catch (Exception ex) { error[0] = "threw " + ex.Message; yield break; }
            yield return step.Current;
        }
    }

    IEnumerator Step(string line, string[] error)
    {
        string[] w = line.Split(new[] { ' ' }, 3, StringSplitOptions.RemoveEmptyEntries);
        string a = w.Length > 1 ? w[1] : null, b = w.Length > 2 ? w[2] : null;
        UIComponent c = a == null ? null : Find(a);
        switch (w[0])
        {
            case "click":
                if (c == null) { error[0] = "no visible control " + a; yield break; }
                c.SimulateClick();
                yield return null;
                break;
            case "type":
                var field = c as UITextField;
                if (field == null) { error[0] = "no visible text field " + a; yield break; }
                field.Focus(); yield return null;
                field.text = b ?? ""; yield return null;
                field.Unfocus(); yield return null;
                break;
            case "wait":
                yield return new WaitForSeconds(float.Parse(a, System.Globalization.CultureInfo.InvariantCulture));
                break;
            case "expect-visible":
                if (c == null) error[0] = a + " is not shown";
                break;
            case "expect-text-is":
                string text = (c as UILabel)?.text ?? (c as UIButton)?.text ?? (c as UITextField)?.text;
                if (text != b) error[0] = a + " reads '" + text + "', expected '" + b + "'";
                break;
            case "capture":
                Application.CaptureScreenshot(Path.Combine(DataLocation.localApplicationData, "MyMod-uitest-" + a + ".png"));
                yield return new WaitForSeconds(0.5f);
                break;
            default:
                error[0] = "unknown step";
                break;
        }
    }

    static UIComponent Find(string name)
    {
        foreach (UIComponent c in FindObjectsOfType<UIComponent>())
        {
            if (c.name == name && Shown(c)) return c;
        }
        return null;
    }

    static bool Shown(UIComponent c)
    {
        for (; c != null; c = c.parent) if (!c.isVisibleSelf) return false;
        return true;
    }

    // Your mod's own log file: the driver reads it from the byte offset it noted before.
    static void Log(string line)
    {
        File.AppendAllText(Path.Combine(Path.GetTempPath(), "mymod.log"), line + Environment.NewLine);
    }
}
```

Then:

1. **Attach it in dev builds only.** In `OnLevelLoaded` (or wherever your mod creates its objects),
   `AddComponent<UiTestRunner>()` on a `GameObject` you destroy in `OnLevelUnloading` and on hot
   reload, behind a dev-build flag.
2. **Log to your own file.** The driver needs a log it can read from an offset; the game's own
   output log is shared with every mod and lives elsewhere on each platform. Write the result line
   there; writing each passed step (`uitest: ok click …`) as well makes failures easy to follow.
3. **Copy the driver.** `scripts/game-ui-test.sh` is 40 lines of bash: change the data folder, the
   log path and the trigger file name (`FO_GAME_DATA`, `LOG`, `FinanceOverhaul.uitest`).
4. **Name your controls** so steps can find them.
5. **Write one scenario per behaviour**, its `name` saying what should happen, with comments for
   why. Run it against the bug before you fix it: a scenario that never failed proves nothing.

The minimal runner above has no snapshot and restore. Add it before a scenario changes anything a
player keeps (settings, money, buildings): record the value in the first step that changes it, put
it back after `cleanup:`.

## Limits

- It needs the game running with a city loaded; it is not something CI can run. Keep the logic in a
  library that unit tests can reach (this repo's `FinanceOverhaul.Core`), and use game UI scenarios
  for the hooks, layout and flow.
- One scenario at a time. The driver waits up to `FO_UITEST_TIMEOUT` seconds (180) for a result.
- `SimulateClick` and the seams skip the real mouse and keyboard. Look at a `capture` (or the dev
  frame recorder in [Live reload](./live-reload.md)) when what matters is what the player sees.
- A scenario that depends on the loaded city (a building, a stock the city owns) passes in one save
  and fails in another. Set the state up in the scenario, or skip it by name (`*-tst-*` here needs
  the test stock).

## Related

- [Testing](./testing.md): this repo's commands and every step
- [Live reload](./live-reload.md): dev builds, captures and the frame recorder
- [Game code notes](./game-code-notes.md)
