using System.Collections; // IEnumerator
using System.Collections.Generic; // List
// ColossalFramework.UI: UIButton, UIComponent, UIHitInfo, UILabel, UIMouseButton,
//   UIMouseEventParameter, UIPanel, UIScrollablePanel, UIScrollbar, UISlider, UITextField, UIView
using ColossalFramework.UI;
using FinanceOverhaul.Core; // IpoRules, IpoTuning, IpoUserPreset, ModSettings
using UnityEngine; // Color32, Mathf, Ray, Resources, Screen, Vector2, Vector3, WaitForSeconds

// Game classes used without a using (global namespace, Assembly-CSharp): OptionsMainPanel

namespace FinanceOverhaul
{
    /// <summary>Game UI test commands: the Local IPOs options (types, presets, the preview) and putting them back.</summary>
    public partial class UiTestRunner
    {
        private float rememberedScroll;

        /// <summary>The real Options window's page for this mod (its scroll area), or null when not open.</summary>
        private static UIScrollablePanel OptionsPage()
        {
            UIComponent box = FindControl(IpoOptions.ShowAllName);
            for (UIComponent c = box == null ? null : box.parent; c != null; c = c.parent)
            {
                var page = c as UIScrollablePanel;
                if (page != null)
                {
                    return page;
                }
            }

            return null;
        }

        private IEnumerator IpoOptionSteps(
            string line,
            string cmd,
            string a,
            string b,
            Context ctx,
            StepResult r
        )
        {
            switch (cmd)
            {
                case "options-window":
                {
                    // options-window open [release]|top|bottom|measure|expect-clear|remember|expect-moved|expect-still|focus NAME|close —
                    // the game's real Options window on
                    // this mod's page: opens it, logs the page's layout and its scroll bar
                    // (to compare with what the page holds), or closes it.
                    if (a == "open")
                    {
                        // open [release] — the page is rebuilt first, so it shows the settings as
                        // they are now; release: as a release build shows it (no feature flags,
                        // no Built footer), until options-window close.
                        ModBuildInfo.PreviewRelease = b == "release";
                        GameInternals.Options.RebuildModPages();
                        yield return null;
                        UIView.library.ShowModal("OptionsPanel"); // not shown: a game panel name
                        yield return new WaitForSeconds(0.5f);
                        foreach (
                            OptionsMainPanel panel in Resources.FindObjectsOfTypeAll<OptionsMainPanel>()
                        )
                        {
                            if (panel != null && panel.gameObject.scene.IsValid())
                            {
                                GameInternals.Options.SelectMod.Invoke(
                                    panel,
                                    new object[] { ModBuildInfo.OptionsTitle }
                                );
                            }
                        }

                        yield return new WaitForSeconds(0.8f);
                        break;
                    }

                    if (a == "remember" || a == "expect-moved" || a == "expect-still")
                    {
                        // remember the page's scroll; expect-moved / expect-still compare with it.
                        UIComponent near = FindControl(IpoOptions.ShowAllName, true);
                        UIScrollablePanel scrolled = null;
                        for (
                            UIComponent c = near == null ? null : near.parent;
                            c != null && scrolled == null;
                            c = c.parent
                        )
                        {
                            scrolled = c as UIScrollablePanel;
                        }

                        if (scrolled == null)
                        {
                            r.Error = "the Options window is not open on this mod's page";
                            break;
                        }

                        float y = scrolled.scrollPosition.y;
                        if (a == "remember")
                        {
                            rememberedScroll = y;
                        }
                        else if ((a == "expect-moved") == (Mathf.Abs(y - rememberedScroll) < 1f))
                        {
                            r.Error =
                                "the page "
                                + (a == "expect-moved" ? "did not scroll" : "scrolled")
                                + " ("
                                + rememberedScroll.ToString("0")
                                + " → "
                                + y.ToString("0")
                                + ")";
                        }

                        ModLog.Info(
                            "uitest: options page scroll "
                                + rememberedScroll.ToString("0")
                                + " → "
                                + y.ToString("0")
                        );
                        break;
                    }

                    if (a == "reveal")
                    {
                        // options-window reveal NAME — the page scrolls that control into view.
                        UIComponent shown = FindControl(b);
                        for (
                            UIComponent up = shown == null ? null : shown.parent;
                            up != null;
                            up = up.parent
                        )
                        {
                            var around = up as UIScrollablePanel;
                            if (around != null)
                            {
                                // The game's ScrollIntoView reads the control's position in its
                                // own parent; this one sits in groups, so measure from the page.
                                float down =
                                    shown.absolutePosition.y
                                    - around.absolutePosition.y
                                    + around.scrollPosition.y
                                    - around.height / 2f;
                                around.scrollPosition = new Vector2(
                                    around.scrollPosition.x,
                                    Mathf.Max(0f, down)
                                );
                                break;
                            }
                        }

                        yield return null;
                        break;
                    }

                    if (a == "press-beside")
                    {
                        // options-window press-beside NAME — a mouse press on the row around that
                        // control (its sentence and background), not on the control itself.
                        UIComponent near = FindControl(b);
                        if (near == null || near.parent == null)
                        {
                            r.Error = b + " is not shown";
                            break;
                        }

                        var press = new UIMouseEventParameter(
                            near.parent,
                            UIMouseButton.Left,
                            1,
                            new Ray(),
                            Vector2.zero,
                            Vector2.zero,
                            0f
                        );
                        GameInternals.Ui.MouseDown.Invoke(near.parent, new object[] { press });
                        yield return null;
                        break;
                    }

                    if (a == "unfocus")
                    {
                        // options-window unfocus NAME — that control lets go of focus.
                        UIComponent let = FindControl(b);
                        if (let != null)
                        {
                            let.Unfocus();
                        }

                        yield return null;
                        break;
                    }

                    if (a == "expect-selected" || a == "expect-unselected")
                    {
                        // options-window expect-selected|expect-unselected NAME — a slider has
                        // focus and looks selected (its handle in the accent colour), or neither.
                        var slider = FindControl(b) as UISlider;
                        if (slider == null)
                        {
                            r.Error = b + " is not a shown slider";
                            break;
                        }

                        bool want = a == "expect-selected";
                        Color32 thumb =
                            slider.thumbObject == null ? FoTheme.Clear : slider.thumbObject.color;
                        bool accent =
                            thumb.r == FoTheme.Accent.r
                            && thumb.g == FoTheme.Accent.g
                            && thumb.b == FoTheme.Accent.b;
                        if (slider.hasFocus != want || accent != want)
                        {
                            r.Error =
                                b
                                + " focus="
                                + slider.hasFocus
                                + " accent handle="
                                + accent
                                + ", expected "
                                + (want ? "selected" : "not selected");
                        }

                        break;
                    }

                    if (a == "focus")
                    {
                        // options-window focus NAME — gives that control focus, as a click would.
                        UIComponent target = FindControl(b);
                        if (target == null)
                        {
                            r.Error = b + " is not shown";
                            break;
                        }

                        target.Focus();
                        yield return null;
                        break;
                    }

                    if (a == "bottom" || a == "top")
                    {
                        UIComponent shown = FindControl(IpoOptions.ShowAllName);
                        UIScrollablePanel scroll = null;
                        for (
                            UIComponent c = shown == null ? null : shown.parent;
                            c != null && scroll == null;
                            c = c.parent
                        )
                        {
                            scroll = c as UIScrollablePanel;
                        }

                        if (scroll == null)
                        {
                            r.Error = "the Options window is not open on this mod's page";
                            break;
                        }

                        scroll.scrollPosition = new Vector2(
                            0f,
                            a == "top" ? 0f : scroll.CalculateViewSize().y
                        );
                        yield return new WaitForSeconds(0.3f);
                        break;
                    }

                    if (a == "close")
                    {
                        UIView.library.Hide("OptionsPanel"); // not shown: a game panel name
                        if (ModBuildInfo.PreviewRelease)
                        {
                            ModBuildInfo.PreviewRelease = false; // the dev page again
                            GameInternals.Options.RebuildModPages();
                        }

                        yield return new WaitForSeconds(0.3f);
                        break;
                    }

                    UIComponent box = FindControl(IpoOptions.ShowAllName);
                    if (box == null)
                    {
                        r.Error = "the Options window is not open on this mod's page";
                        break;
                    }

                    UIScrollablePanel page = null;
                    var chain = new System.Text.StringBuilder();
                    for (UIComponent c = box.parent; c != null; c = c.parent)
                    {
                        var asPanel = c as UIPanel;
                        chain
                            .Append(c.GetType().Name)
                            .Append(" '")
                            .Append(c.name)
                            .Append("' h=")
                            .Append(c.height.ToString("0"))
                            .Append(
                                asPanel != null && asPanel.autoLayout ? " autoLayout" : string.Empty
                            )
                            .Append(
                                asPanel != null && asPanel.autoFitChildrenVertically
                                    ? " autoFit"
                                    : string.Empty
                            )
                            .Append(" < ");
                        if (page == null && c is UIScrollablePanel)
                        {
                            page = (UIScrollablePanel)c;
                        }
                    }

                    ModLog.Info("uitest: options page chain " + chain);
                    if (page == null)
                    {
                        r.Error = "no scrollable page around the box";
                        break;
                    }

                    float content = 0f;
                    foreach (UIComponent child in page.components)
                    {
                        if (child.isVisible)
                        {
                            content = Mathf.Max(content, child.relativePosition.y + child.height);
                        }
                    }

                    UIScrollbar bar = page.verticalScrollbar;
                    // Anything on the page reaching right of the content area, over the bar?
                    float right = page.absolutePosition.x + page.width;
                    float barLeft = bar == null ? right : bar.absolutePosition.x;
                    float widest = 0f;
                    string widestName = null;
                    foreach (UIComponent c in page.GetComponentsInChildren<UIComponent>())
                    {
                        if (c == page || !c.isVisible || !c.isInteractive)
                        {
                            continue;
                        }

                        float edge = c.absolutePosition.x + c.width;
                        if (edge > widest)
                        {
                            widest = edge;
                            widestName =
                                c.GetType().Name + " '" + c.name + "' w=" + c.width.ToString("0");
                        }
                    }

                    // Every visible control of the window whose box overlaps the bar's (not the
                    // bar itself, its parts, or the panels it sits in).
                    if (bar != null)
                    {
                        Vector3 bp = bar.absolutePosition;
                        var over = new System.Text.StringBuilder();
                        UIComponent window = page.parent;
                        foreach (UIComponent c in window.GetComponentsInChildren<UIComponent>())
                        {
                            if (
                                !c.isVisible
                                || !c.isInteractive
                                || c == page // the scroll area itself: behind the bar (ray cast below)
                                || c == bar
                                || c.transform.IsChildOf(bar.transform)
                                || bar.transform.IsChildOf(c.transform)
                            )
                            {
                                continue;
                            }

                            Vector3 cp = c.absolutePosition;
                            bool overlaps =
                                cp.x < bp.x + bar.width
                                && cp.x + c.width > bp.x
                                && cp.y < bp.y + bar.height
                                && cp.y + c.height > bp.y;
                            if (overlaps)
                            {
                                over.Append(c.GetType().Name)
                                    .Append(" '")
                                    .Append(c.name)
                                    .Append("' x=")
                                    .Append(cp.x.ToString("0"))
                                    .Append("..")
                                    .Append((cp.x + c.width).ToString("0"))
                                    .Append(" y=")
                                    .Append(cp.y.ToString("0"))
                                    .Append("; ");
                            }
                        }

                        ModLog.Info(
                            "uitest: over the bar ("
                                + bp.x.ToString("0")
                                + ".."
                                + (bp.x + bar.width).ToString("0")
                                + "): "
                                + (over.Length == 0 ? "nothing" : over.ToString())
                        );
                        if (a == "expect-clear" && over.Length > 0)
                        {
                            r.Error = "over the scroll bar: " + over;
                            break;
                        }
                    }

                    // What a click lands on, down the middle of the bar: the game's own ray cast.
                    if (bar != null)
                    {
                        UIView view = UIView.GetAView();
                        var hits = new System.Text.StringBuilder();
                        int missed = 0;
                        float x = bar.absolutePosition.x + bar.width / 2f;
                        for (
                            float y = bar.absolutePosition.y + 6f;
                            y < bar.absolutePosition.y + bar.height - 6f;
                            y += 24f
                        )
                        {
                            // The UI scales with the screen's height (its width follows the aspect).
                            float k = Screen.height / (float)view.fixedHeight;
                            var screen = new Vector3(x * k, Screen.height - y * k, 0f);
                            ColossalFramework.PoolList<UIHitInfo> all = view.RaycastAll(
                                view.uiCamera.ScreenPointToRay(screen)
                            );
                            UIComponent top = null;
                            for (int i = 0; i < all.Count; i++)
                            {
                                UIComponent c = all[i].component;
                                if (
                                    c != null
                                    && c.isVisible
                                    && c.isInteractive
                                    && (top == null || c.renderOrder > top.renderOrder)
                                )
                                {
                                    top = c;
                                }
                            }

                            all.Release();

                            bool onBar =
                                top != null
                                && (top == bar || top.transform.IsChildOf(bar.transform));
                            if (!onBar)
                            {
                                missed++;
                                hits.Append(y.ToString("0"))
                                    .Append(':')
                                    .Append(top == null ? "none" : top.name)
                                    .Append("; ");
                            }
                        }

                        ModLog.Info(
                            "uitest: bar clicks that miss it: "
                                + missed
                                + (missed > 0 ? " (" + hits + ")" : string.Empty)
                        );
                        if (a == "expect-clear" && missed > 0)
                        {
                            r.Error = missed + " point(s) of the bar go to something else: " + hits;
                            break;
                        }
                    }

                    if (a == "expect-clear")
                    {
                        // Nothing over the scroll bar, and the bar covers the whole page.
                        if (widest > barLeft)
                        {
                            r.Error =
                                widestName
                                + " reaches over the scroll bar ("
                                + widest.ToString("0")
                                + " > "
                                + barLeft.ToString("0")
                                + ")";
                        }
                        else if (
                            bar != null
                            && Mathf.Abs(bar.maxValue - page.CalculateViewSize().y) > 2f
                        )
                        {
                            r.Error =
                                "the scroll bar ends at "
                                + bar.maxValue.ToString("0")
                                + ", the page at "
                                + page.CalculateViewSize().y.ToString("0");
                        }
                    }

                    ModLog.Info(
                        "uitest: options page edges: content right="
                            + right.ToString("0")
                            + " bar left="
                            + barLeft.ToString("0")
                            + " widest control right="
                            + widest.ToString("0")
                            + " ("
                            + widestName
                            + ")"
                    );
                    ModLog.Info(
                        "uitest: options page "
                            + a
                            + ": view="
                            + page.height.ToString("0")
                            + " content="
                            + content.ToString("0")
                            + " viewSize="
                            + page.CalculateViewSize().y.ToString("0")
                            + " scroll="
                            + page.scrollPosition.y.ToString("0")
                            + (
                                bar == null
                                    ? " no bar"
                                    : " bar min="
                                        + bar.minValue.ToString("0")
                                        + " max="
                                        + bar.maxValue.ToString("0")
                                        + " value="
                                        + bar.value.ToString("0")
                                        + " scrollSize="
                                        + bar.scrollSize.ToString("0")
                                        + " thumb="
                                        + (
                                            bar.thumbObject == null
                                                ? "none"
                                                : bar.thumbObject.height.ToString("0")
                                                    + "@"
                                                    + bar.thumbObject.relativePosition.y.ToString(
                                                        "0"
                                                    )
                                        )
                            )
                    );
                    break;
                }
                case "ipo-show-all":
                {
                    // ipo-show-all on|off — Options → "Show every Local IPOs value" for this
                    // scenario (put back when it ends).
                    ModSettings settings = Mod.EnsureSettings();
                    if (!ctx.IpoShowAllBefore.HasValue)
                    {
                        ctx.IpoShowAllBefore = settings.IpoShowAllValues;
                    }

                    settings.IpoShowAllValues = a == "on";
                    yield return null;
                    break;
                }
                case "ipo-option-type":
                {
                    // ipo-option-type KEY TEXT|restore — types TEXT into that option's number
                    // field in the Options preview and submits it (restore: the value it had
                    // before this scenario first typed into it). Logs the field afterwards.
                    string[] parts = line.Substring(cmd.Length).Trim().Split(new[] { ' ' }, 2);
                    IpoTuning t = IpoTuning.Find(parts[0]);
                    if (t == null || parts.Length < 2)
                    {
                        r.Error = "ipo-option-type KEY TEXT";
                        break;
                    }

                    ModSettings settings = Mod.EnsureSettings();
                    if (!typedBefore.ContainsKey(t.Key))
                    {
                        typedBefore[t.Key] = t.Get(settings.Ipo);
                    }

                    string text =
                        parts[1] == "restore" ? t.Shown(typedBefore[t.Key]).ToString() : parts[1];
                    string shown = IpoOptions.TestType(t.Key, text);
                    if (shown == null)
                    {
                        r.Error = "no number field for " + t.Key + " (options-window open first)";
                        break;
                    }

                    if (parts[1] == "restore")
                    {
                        typedBefore.Remove(t.Key);
                    }

                    ModLog.Info(
                        "uitest: typed '" + text + "' into " + t.Key + "; it shows " + shown
                    );
                    break;
                }
                case "expect-ipo-option":
                {
                    // expect-ipo-option KEY VALUE — the option's value as the player sees it,
                    // in the settings, in its label and in its number field.
                    string[] parts = line.Substring(cmd.Length).Trim().Split(' ');
                    IpoTuning t = IpoTuning.Find(parts[0]);
                    int want;
                    if (t == null || parts.Length != 2 || !int.TryParse(parts[1], out want))
                    {
                        r.Error = "expect-ipo-option KEY VALUE";
                        break;
                    }

                    int have = t.Shown(t.Get(Mod.EnsureSettings().Ipo));
                    UITextField field =
                        FindControl(IpoOptions.FieldPrefix + t.Key, true) as UITextField;
                    if (have != want)
                    {
                        r.Error = t.Key + " is " + have + ", expected " + want;
                    }
                    else if (field == null || field.text != t.FieldText(Mod.EnsureSettings().Ipo))
                    {
                        r.Error =
                            t.Key + "'s field reads '" + (field == null ? "-" : field.text) + "'";
                    }

                    break;
                }
                case "ipo-options-keep":
                case "ipo-options-put-back":
                {
                    // ipo-options-keep — remembers the player's Local IPOs values and saved
                    // presets; ipo-options-put-back puts them back (and the page shows them).
                    ModSettings settings = Mod.EnsureSettings();
                    if (cmd == "ipo-options-keep")
                    {
                        keptValues = new IpoRules();
                        foreach (IpoTuning t in IpoTuning.All)
                        {
                            t.Set(keptValues, t.Get(settings.Ipo));
                        }

                        keptPresets = new List<IpoUserPreset>(settings.IpoUserPresets);
                    }
                    else if (keptValues != null)
                    {
                        IpoOptions.TestPutBack(keptValues, keptPresets);
                        keptValues = null;
                    }

                    break;
                }
                case "ipo-section":
                {
                    // ipo-section GROUP LessLikely|Default|MoreLikely — clicks that section's button.
                    string[] parts = line.Substring(cmd.Length).Trim().Split(' ');
                    UIButton sectionButton =
                        parts.Length == 2
                            ? FindControl(
                                IpoOptions.SectionButtonPrefix + parts[0] + "-" + parts[1],
                                true
                            ) as UIButton
                            : null;
                    if (sectionButton == null)
                    {
                        r.Error = "no such section button (options-window open first)";
                        break;
                    }

                    sectionButton.SimulateClick();
                    break;
                }
                case "ipo-preset-save":
                {
                    // ipo-preset-save NAME — Save as…, types NAME and clicks OK.
                    string name = line.Substring(cmd.Length).Trim();
                    UIButton save = FindControl(IpoOptions.SaveAsName, true) as UIButton;
                    if (save == null)
                    {
                        r.Error = "no Save as… button (options-window open first)";
                        break;
                    }

                    save.SimulateClick();
                    yield return new WaitForSeconds(0.3f);
                    if (FoNameDialog.Field == null)
                    {
                        r.Error = "the name dialog did not open";
                        break;
                    }

                    FoNameDialog.Field.text = name;
                    FoNameDialog.TestOkOpen();
                    yield return new WaitForSeconds(0.3f);
                    if (FoNameDialog.IsOpen)
                    {
                        ModLog.Info("uitest: the name dialog stayed open for '" + name + "'");
                        FoNameDialog.Close();
                    }

                    break;
                }
                case "ipo-preset-delete":
                {
                    UIButton delete = FindControl(IpoOptions.DeleteName, true) as UIButton;
                    if (delete == null)
                    {
                        r.Error = "no Delete button (options-window open first)";
                        break;
                    }

                    delete.SimulateClick();
                    break;
                }
                case "expect-ipo-preset":
                {
                    // expect-ipo-preset NAME — the presets dropdown shows NAME.
                    string want = line.Substring(cmd.Length).Trim();
                    string shown = IpoOptions.ShownPreset;
                    ModLog.Info("uitest: preset shown: " + shown);
                    if (shown != want)
                    {
                        r.Error = "the preset shown is '" + shown + "', expected '" + want + "'";
                    }

                    break;
                }
                case "expect-ipo-options":
                {
                    // expect-ipo-options N — the Options window's page shows N Local IPOs sliders (visible
                    // ones), each label saying its value.
                    UIComponent root = OptionsPage();
                    if (root == null)
                    {
                        r.Error = "options-window open first";
                        break;
                    }

                    int found = 0;
                    foreach (UISlider s in root.GetComponentsInChildren<UISlider>())
                    {
                        // Only what the player sees: a hidden group's sliders do not count.
                        if (!s.name.StartsWith("FinanceOverhaulIpoOption-") || !s.isVisible)
                        {
                            continue;
                        }

                        found++;
                        UITextField field = s.parent.Find<UITextField>(
                            IpoOptions.FieldPrefix
                                + s.name.Substring("FinanceOverhaulIpoOption-".Length)
                        );
                        if (field == null)
                        {
                            r.Error = s.name + " has no number field";
                            break;
                        }

                        UILabel label = s.parent.Find<UILabel>("Label");
                        IpoTuning t = IpoTuning.Find(
                            s.name.Substring("FinanceOverhaulIpoOption-".Length)
                        );
                        string want = t == null ? null : t.Label(CompanyDesk.Current);
                        if (label == null || label.text != want)
                        {
                            r.Error =
                                s.name + " reads '" + (label == null ? "-" : label.text) + "'";
                            break;
                        }
                    }

                    ModLog.Info("uitest: " + found + " Local IPOs slider(s) with their values");
                    if (r.Error == null && found != (int)ParseFloat(a, -1f))
                    {
                        r.Error = found + " Local IPOs sliders, expected " + a;
                    }

                    break;
                }
                default:
                    r.Unknown = true; // not one of this group's commands
                    yield break;
            }
        }
    }
}
