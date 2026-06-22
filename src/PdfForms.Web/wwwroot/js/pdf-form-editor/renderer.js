// Renders a PDF page to a canvas. PDF.js draws ONLY the page graphics here — its interactive
// form/annotation layer is never built; we overlay our own controls instead.

export async function renderPageCanvas(page, scale) {
    const dpr = window.devicePixelRatio || 1;
    const viewport = page.getViewport({ scale });

    const canvas = document.createElement('canvas');
    // Backing store scaled for HiDPI sharpness; CSS size stays in viewport px so overlay
    // coordinates (also viewport px) line up exactly.
    canvas.width = Math.floor(viewport.width * dpr);
    canvas.height = Math.floor(viewport.height * dpr);
    canvas.style.width = `${viewport.width}px`;
    canvas.style.height = `${viewport.height}px`;

    const ctx = canvas.getContext('2d');
    await page.render({
        canvasContext: ctx,
        viewport,
        transform: dpr !== 1 ? [dpr, 0, 0, dpr, 0, 0] : null,
    }).promise;

    return { canvas, viewport };
}
