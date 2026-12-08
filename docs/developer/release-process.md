# Release process

**Audience:** maintainers shipping Finance Overhaul to the Steam Workshop. Adapted from the Trackpad
Camera Control release process (same author, same Mac setup). Paste-ready store text:
[Workshop storefront](./workshop-storefront.md).

## Version and build identity

| Surface                              | Value                                        |
| ------------------------------------ | -------------------------------------------- |
| Options and Content Manager title    | `package.json` semver (`0.3.0`)              |
| `AssemblyVersion`                    | `Major.Minor.*` (Cities reloads on change)   |
| Dev identity (`--dev` installs only) | assembly build/revision and the Built footer |

Release builds (`./scripts/install-mod-local.sh` without `--dev`) never include the dev-only pieces:
the game UI test runner, frame capture, the Test Stock (TST) option and the many-stocks stress test.

Options are split in two. **Preferences** (how a shipped feature looks or behaves: ticker style,
brightness, info views, order lifetime, Chirper notices) show in every build. **Feature flags**
(whether a feature exists at all: each order type, the Stock Monitor, share charts, Index stock,
city bonds, the test stock) show only in dev builds under "Feature flags (dev builds only)"; release
builds use `ModSettings.PinReleaseFlags`: every shipped feature on (orders, Stock Monitor, share
charts, Index stock, city bonds, the Investments list), the test stock off. Local IPOs is a
preference since 0.2.0 (on by default; players updating from 0.1.0 are asked once), so the pin
leaves it alone.

## Pre-ship checklist

1. `npm run hooks:agent-validate` passes (layer lint, Market and Mod tests, csharpier, docs).
2. `CHANGELOG.md` has the new version; `package.json` carries the same version.
3. In game with a release install: Options title reads **Finance Overhaul <version>**, no Built
   footer, no feature-flags group (preferences only); Content Manager shows the preview image; a
   city loads with no mod warnings. Without driving the desktop: `options-window open release` in a
   dev build opens the real Options window as a release build shows it, and a release install loaded
   live logs `mod enabled product=<version>` with no warnings.
4. `mod/PreviewImage.png` is 512×512 (at most 644×644) and shows the current build, or the owner
   chose to keep it (0.2.0 and 0.3.0 keep 0.1.0's).
5. The player guide (`docs/client`) matches the release; it publishes to
   [GitHub Pages](https://betsalel-williamson.github.io/CSL-Finance-Overhaul/) on push (Astro
   Starlight in `site/`; preview locally with `npm --prefix site run dev`).

## 1. GitHub Release (the build we share)

Every Workshop upload comes from a GitHub Release, so what players get is always a tagged,
downloadable build.

```bash
scripts/package-release.sh            # release build, zipped to dist/FinanceOverhaul-<version>.zip
git tag -a v<version> -m "Finance Overhaul <version>" && git push origin v<version>
gh release create v<version> dist/FinanceOverhaul-<version>.zip \
  --title "Finance Overhaul <version>" --notes-file <RELEASE-NOTES.md from the zip>
```

The zip holds everything the Workshop update needs:

| Path               | Contents                                                                                                                                        |
| ------------------ | ----------------------------------------------------------------------------------------------------------------------------------------------- |
| `FinanceOverhaul/` | The mod: `FinanceOverhaul.dll`, `FinanceOverhaul.Core.dll`, `CitiesHarmony.API.dll`, `PreviewImage.png` (what goes into the staging `Content/`) |
| `Steam/`           | `PreviewImage.png`, the [Workshop images](./workshop-storefront.md#images-030) in upload order , and the storefront text as `.txt` files        |
| `Guide/`           | The player guide (`docs/client`) as Markdown with its pictures                                                                                  |
| `RELEASE-NOTES.md` | This version's `CHANGELOG.md` section, also the GitHub release notes                                                                            |

`scripts/release-texts.mjs` writes the `.txt` files from
[Workshop storefront](./workshop-storefront.md) and fails if the version's change note, announcement
or long description is missing. The long description (`Steam/workshop-page-description.txt`) is
written in Steam's markup (`[h2]`, `[list]` with `[*]`, `[b]`, `[url=…]`, `[hr][/hr]`): the tags to
use are listed under [Long description](./workshop-storefront.md#long-description), and the script
fails on a description without the version's `[h2]New in <version>[/h2]` heading. 0.1.0 shipped the
mod folder only:
[v0.1.0](https://github.com/betsalel-williamson/CSL-Finance-Overhaul/releases/tag/v0.1.0).

## 2. Install the release build locally

```bash
scripts/install-release.sh            # latest release; or: scripts/install-release.sh v0.1.0
```

Downloads the release zip with `gh`, moves the current (dev) install out of the Mods folder to
`Cities_Skylines/FinanceOverhaul-backups/<timestamp>`, and installs the release into
`Addons/Mods/FinanceOverhaul`. Back to dev afterwards: `scripts/install-mod-local.sh --dev`.

## 3. First publish (Share), done once

The first upload creates the Workshop item. After that, always **Update** the same item.

1. Step 2 (release installed locally).
2. Cities → Content Manager → Mods → **Finance Overhaul** (local) → **Share**.
3. The dialog fills the title from the folder name (`FinanceOverhaul`): change it to **Finance
   Overhaul**. Description (plain text), change note and tags from
   [Workshop storefront](./workshop-storefront.md); the preview is taken from `PreviewImage.png`.
   Publish.
4. On the Steam page: set visibility (hidden or friends only for the soft launch), add **Harmony**
   as a required item, check the description renders.
5. Record the published file ID in [Workshop storefront](./workshop-storefront.md) and commit.
6. Subscribe to the item, then move the local `Addons/Mods/FinanceOverhaul` folder aside so only the
   Workshop copy loads (two copies of the same mod conflict; from 0.2.0 the mod asks which to keep
   when both are switched on, `DuplicateCopyAlert`).

## 4. Later releases: Update the same item

Do **not** Share again: that creates a second item. **Share** shows only on a _local_ mod (a folder
in `Addons/Mods`); **Update** shows only on the row of the Workshop item you are subscribed to. If
the Finance Overhaul row offers Share, it is the local copy: stop, and move
`Addons/Mods/FinanceOverhaul` out first. `scripts/package-release.sh` never installs into
`Addons/Mods`, so after it the only copy is the one you put there. (0.2.0 was first Shared by
mistake as a second item, 3848645191, then deleted.)

1. Step 1 (GitHub Release) for the new version. Skip step 2: it puts a local copy in `Addons/Mods`.
2. Quit Cities. Move `Addons/Mods/FinanceOverhaul` out of the Mods folder (to
   `FinanceOverhaul-backups/`) and stay subscribed to the item, so its Workshop copy is the only
   one.
3. Add the Steam launch option `--refreshWorkshop` (exact spelling) and start Cities. Content
   Manager → Mods: the Finance Overhaul row must offer **Update** (the Workshop copy, item
   `3840721874`). Click it; it creates `WorkshopStagingArea/3840721874/`.
4. Replace everything in `WorkshopStagingArea/3840721874/Content/` with the zip's `FinanceOverhaul/`
   folder (delete files the new version no longer ships, such as `FinanceOverhaul.Market.dll`), with
   `PreviewImage.png` also beside `Content/`, not only inside it.
5. In the dialog, paste `Steam/change-note.txt` and click **Update**; wait for "Committing changes".
   On the Steam page (same ID, "Updated" today): paste `Steam/workshop-page-description.txt` (Steam
   markup: check the headings, lists and links render after saving), upload `Steam/images/` in
   order, check Harmony is still a required item. Remove `--refreshWorkshop`.

Patching `steamapps/workshop/content/…` only changes what this Mac loads; it never uploads.

## Related

- [Live reload](./live-reload.md)
- [Testing](./testing.md)
- [Save compatibility](../features/save-compatibility.md)
