// Writes the release's text files for the zip: the Steam Workshop text (from
// docs/developer/workshop-storefront.md) and the release notes (this version's CHANGELOG.md section).
// Usage: node scripts/release-texts.mjs VERSION OUT_DIR
// OUT_DIR gets RELEASE-NOTES.md and Steam/*.txt; fails if any text is missing for VERSION.
import { readFileSync, writeFileSync, mkdirSync } from "node:fs";
import { join, dirname } from "node:path";
import { fileURLToPath } from "node:url";

const [version, out] = process.argv.slice(2);
if (!version || !out) {
  console.error("Usage: node scripts/release-texts.mjs VERSION OUT_DIR");
  process.exit(1);
}
const root = join(dirname(fileURLToPath(import.meta.url)), "..");
const storefront = readFileSync(join(root, "docs/developer/workshop-storefront.md"), "utf8");
const changelog = readFileSync(join(root, "CHANGELOG.md"), "utf8");

// The lines under a heading, up to the next heading of the same or a higher level.
function section(text, heading) {
  const lines = text.split("\n");
  const start = lines.findIndex((l) => l.trim() === heading);
  if (start < 0) throw new Error(`No "${heading}" heading`);
  const level = heading.match(/^#+/)[0].length;
  const rest = lines.slice(start + 1);
  const end = rest.findIndex((l) => {
    const m = l.match(/^(#+) /);
    return m && m[1].length <= level;
  });
  return (end < 0 ? rest : rest.slice(0, end)).join("\n");
}

// The first ```text block in a section.
function textBlock(heading) {
  const m = section(storefront, heading).match(/```text\n([\s\S]*?)\n```/);
  if (!m) throw new Error(`No text block under "${heading}"`);
  return m[1] + "\n";
}

const steam = join(out, "Steam");
mkdirSync(steam, { recursive: true });
const files = {
  "title.txt": textBlock("## Title"),
  "short-description.txt": textBlock("## Short description"),
  "share-dialog-description.txt": textBlock("## Plain text description"),
  "workshop-page-description.txt": textBlock("## Long description"),
  "change-note.txt": textBlock(`### ${version}`),
  "announcement.txt": textBlock(`## Announcement (${version})`),
  "tags.txt":
    section(storefront, "## Tags")
      .match(/`[^`]+`/g)
      .map((t) => t.slice(1, -1))
      .join("\n") + "\n",
};
// The Workshop page description is Steam markup (see "Long description" in the storefront doc).
const description = files["workshop-page-description.txt"];
if (!description.includes(`[h2]New in ${version}[/h2]`))
  throw new Error(`The Workshop page description has no "[h2]New in ${version}[/h2]" heading`);
if (/^\s*[•-] /m.test(description))
  throw new Error("The Workshop page description has plain bullets: use [list] and [*]");
for (const tag of ["h2", "b", "url", "list", "hr"]) {
  const opened = description.split(`[${tag}`).length - 1;
  const closed = description.split(`[/${tag}]`).length - 1;
  if (opened !== closed)
    throw new Error(
      `The Workshop page description opens [${tag}] ${opened} times, closes ${closed}`,
    );
}
if (Buffer.byteLength(description) > 8000)
  throw new Error("The Workshop page description is over Steam's 8000 bytes");
for (const [name, body] of Object.entries(files)) writeFileSync(join(steam, name), body);

const notes = section(changelog, `## ${version}`).trim();
if (!notes) throw new Error(`CHANGELOG.md has no ${version} section`);
writeFileSync(join(out, "RELEASE-NOTES.md"), `# Finance Overhaul ${version}\n\n${notes}\n`);
console.log(`Wrote RELEASE-NOTES.md and ${Object.keys(files).length} Steam texts`);
