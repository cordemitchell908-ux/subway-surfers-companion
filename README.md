# Subway Surfers Save Companion

A browser-based helper for backing up and inspecting a local Subway Surfers save file.

## Current features

- Select a local save-file copy.
- Download an unchanged backup.
- Inspect readable JSON or text files.
- Show a safe preview for unknown or binary formats without attempting to rewrite them.
- Optional Google Analytics, loaded only after consent.

## Important limitations

This project is currently a **save backup and inspection tool**, not a functioning game mod menu or save editor. It does not change coins, keys, characters, boards, scores, or progress. It does not connect to BlueStacks, inject into the game, or upload save-file contents.

Do not describe editing features as available until a version-specific save format has been verified and edits have been tested against disposable copies.

## Run locally

Open `index.html` in a modern browser. The file picker and backup/inspection features run in the browser.

## Publish with GitHub Pages

1. Open **Settings → Pages** for this repository.
2. Under **Build and deployment**, set **Source** to **GitHub Actions**.
3. Keep the workflow at `.github/workflows/pages.yml`.
4. Push a commit to `main`, or run **Publish static site** from the Actions tab.
5. Confirm the workflow completes successfully before sharing the Pages URL.

The current deployment workflow previously failed during **Configure Pages**. That step requires GitHub Pages to be enabled/configured for the repository; changing the HTML alone cannot resolve that repository setting.

## Privacy

Save files are read locally by the browser. The current page does not send save-file contents or file names to a server. Optional analytics is consent-based. See [privacy.html](privacy.html).
