# PdfForms — a custom PDF AcroForm editor (Telerik PDF Viewer replacement)

A .NET 10 MVC **test harness** wrapping two **extractable, production-ready components** you can
lift into your own application:

- **`wwwroot/js/pdf-form-editor/`** — a framework-agnostic browser library that renders a PDF
  with [PDF.js](https://mozilla.github.io/pdf.js/) and overlays editable form controls.
- **`PdfForms.Core`** — a .NET class library (no ASP.NET dependency) with the session model,
  a file-backed session store, and the PDF flattener.

The harness (`PdfForms.Web`) just demonstrates them: list forms → fill → save JSON → reload →
download a flattened PDF.

## Why it exists — the three Telerik limitations it fixes

1. **Duplicate field-name sync.** Every page's fields are enumerated up front and grouped by
   fully-qualified name, so typing in one widget updates all widgets of that name across all
   pages. (Verified: `Breed/Age/Colour/Sex` appear on pages 1 **and** 5 of `1261EHC_V6` and
   stay in lock-step.)
2. **Exact coordinates.** Each control is positioned with
   `viewport.convertToViewportRectangle(rect)` using the **same** PDF.js viewport that renders
   the page canvas, so overlays sit on the printed boxes by construction — no CSS fudging, and
   it holds at any zoom.
3. **Acrobat-style overflow cap.** You can't type or paste more than visibly fits — single-line
   by width, multiline by height — so the **saved value always equals what is on screen**. Over-
   long pastes are truncated to what fits (not hidden).

## Font consistency

The forms themselves declare inconsistent/broken fonts, so those are **ignored**. One bundled
monospace font (**JetBrains Mono**, OFL) is used everywhere: loaded in the browser via
`@font-face`, measured for overflow, and **embedded** in the flattened PDF. Display and output
are therefore identical on every OS and viewer. To change the typeface, drop a different `.ttf`
into `src/PdfForms.Core/Fonts/`, copy it to `wwwroot/fonts/`, and update `FormFont.cs` +
`editor.css`.

## The example forms

`example/*.pdf` are **AES-256 encrypted** AcroForms with an *empty user password* (the owner
password only restricts permissions). Both PDF.js and PdfSharp open them with the empty
password — **no owner password is needed anywhere**, and none is stored.

## Run it

```bash
dotnet run --project src/PdfForms.Web --urls http://localhost:5199
# open http://localhost:5199
```

Config (`src/PdfForms.Web/appsettings.json` → `PdfForms`): `BlankPdfDir` (defaults to
`../../example`) and `SessionDir` (`App_Data/sessions`). Saved drafts are one JSON file per
session, keyed by unique field name (see `FormSession`).

## Architecture

```
Browser:  pdf-form-editor/  index.js (orchestrator)
                            ├─ renderer.js   page → canvas (PDF.js form layer disabled)
                            ├─ fieldModel.js scan all pages → name → [widgets]      (fix #1)
                            ├─ overlay.js    convertToViewportRectangle positioning (fix #2)
                            ├─ sync.js       one value per name + overflow guard     (fix #1/#3)
                            └─ overflow.js   geometric fit helpers                    (fix #3)
          harness/editor-page.js  ← the only file that knows the MVC routes

Server:   PdfForms.Web        thin controllers (Pdf, Session, Export) + views
          PdfForms.Core       Models/, Sessions/ (ISessionStore), Pdf/ (IPdfFlattener)
```

**Flattening** (proven against the encrypted examples): open the blank with the empty user
password (Import mode), import each page into a fresh **unencrypted** document, strip the
`/Widget` annotations, and draw each value at its widget rectangle with the embedded font —
producing a non-editable PDF with no remaining form fields.

## Pinned third-party assets

- **PDF.js** `4.7.76` (Apache-2.0) — `wwwroot/lib/pdfjs/4.7.76/` (+ `LICENSE`).
- **JetBrains Mono** (OFL-1.1) — `src/PdfForms.Core/Fonts/` and `wwwroot/fonts/` (+ `OFL.txt`).
- **PDFsharp** `6.2.0` (MIT) — server-side flattening. (iText7/AGPL is deliberately avoided.)

## Extracting into production

- Copy `wwwroot/js/pdf-form-editor/` and `wwwroot/fonts/` + `editor.css`; call
  `mount({ container, pdfUrl, initialValues, onChange })`. Point the import paths/`workerSrc` at
  wherever you host the PDF.js build.
- Reference `PdfForms.Core` directly for `FormSession`, `ISessionStore`, and `IPdfFlattener`
  (swap `FileSessionStore` for a DB-backed store if desired).
- Keep `FormLayout.cs` (server) and `constants.js` (client) in sync — they encode the shared
  padding/line-height that makes "what you see is what you print" hold.
