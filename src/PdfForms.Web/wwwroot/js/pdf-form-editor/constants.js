// Layout constants shared with the server flattener (PdfForms.Core/Pdf/FormLayout.cs).
// These MUST stay in sync: the browser measures fit at `scale`, the server measures fit in
// points, and because every length scales by the same factor the fit decisions match — so
// text that fits on screen also fits when flattened.
export const PADDING_PT = 2.0;
export const LINE_HEIGHT_FACTOR = 1.15;
export const DEFAULT_FONT_PT = 9.0;

// The single bundled font (PdfForms.Core/Pdf/FormFont.cs). Loaded via @font-face in editor.css.
export const FONT_FAMILY = 'PdfFormMono';
