// Public entry point for the reusable PDF form editor. Framework-agnostic: it only needs a
// container element and a URL to the PDF bytes. The host app wires save/load/export around it.
//
//   const editor = await mount({ container, pdfUrl, initialValues, onChange });
//   editor.getValues();   // { fieldName: value }
//   editor.setValues({...});
//   editor.getSession();  // FormSession-shaped object (sans host metadata)

import * as pdfjsLib from '/lib/pdfjs/4.7.76/pdf.min.mjs';
import { renderPageCanvas } from './renderer.js';
import { buildFieldModel } from './fieldModel.js';
import { buildPageOverlay } from './overlay.js';
import { FieldController } from './sync.js';

pdfjsLib.GlobalWorkerOptions.workerSrc = '/lib/pdfjs/4.7.76/pdf.worker.min.mjs';

export async function mount({ container, pdfUrl, password = '', initialValues = null, scale = 1.5, onChange = null }) {
    const buf = await (await fetch(pdfUrl)).arrayBuffer();
    const pdfDoc = await pdfjsLib.getDocument({ data: buf, password }).promise;

    const model = await buildFieldModel(pdfDoc);

    if (initialValues) {
        for (const [name, value] of Object.entries(initialValues)) {
            const f = model.byName.get(name);
            if (f) f.value = value == null ? '' : String(value);
        }
    }

    const fireChange = () => { if (onChange) onChange(getValues()); };
    const controllers = new Map();
    for (const field of model.byName.values()) {
        controllers.set(field.name, new FieldController(field, fireChange));
    }

    const pagesEl = document.createElement('div');
    pagesEl.className = 'pfe-pages';
    container.appendChild(pagesEl);

    // Lay out (or re-lay-out) every page at the current scale. Controllers keep the field
    // values, so re-rendering at a new zoom preserves what the user typed.
    async function layout() {
        for (const c of controllers.values()) c.controls.length = 0;
        pagesEl.replaceChildren();
        for (let p = 1; p <= pdfDoc.numPages; p++) {
            const page = await pdfDoc.getPage(p);
            const { canvas, viewport } = await renderPageCanvas(page, scale);
            const pageEl = document.createElement('div');
            pageEl.className = 'pfe-page';
            pageEl.style.width = `${viewport.width}px`;
            pageEl.style.height = `${viewport.height}px`;
            pageEl.appendChild(canvas);
            pagesEl.appendChild(pageEl);
            buildPageOverlay(pageEl, viewport, model, p - 1, controllers);
        }
    }
    await layout();

    async function setScale(newScale) {
        scale = newScale;
        await layout();
    }

    function destroy() {
        pagesEl.remove();
    }

    function getValues() {
        const out = {};
        for (const f of model.byName.values()) out[f.name] = f.value;
        return out;
    }

    function setValues(values) {
        for (const [name, value] of Object.entries(values || {})) {
            controllers.get(name)?.setValue(value);
        }
    }

    function getSession() {
        return {
            schemaVersion: 1,
            fields: [...model.byName.values()].map(f => ({
                name: f.name,
                type: f.type,
                value: f.value,
                multiLine: f.multiLine,
                maxLen: f.maxLen,
                comb: f.comb,
                readOnly: f.readOnly,
                da: f.da ? { fontSize: f.da.fontSize, fontName: f.da.fontName, fontColor: f.da.fontColor } : null,
                widgets: f.widgets.map(w => ({
                    id: String(w.id),
                    pageIndex: w.pageIndex,
                    rect: [w.rect[0], w.rect[1], w.rect[2], w.rect[3]],
                })),
            })),
        };
    }

    return {
        getValues,
        setValues,
        getSession,
        setScale,
        destroy,
        getModel: () => model,
        doc: pdfDoc,
        pageCount: pdfDoc.numPages,
    };
}
