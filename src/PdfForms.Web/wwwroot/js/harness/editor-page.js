// Harness glue: the ONLY file that knows about this MVC app's routes. It mounts the reusable
// editor and wires the Save / Export toolbar to the server endpoints.
import { mount } from '/js/pdf-form-editor/index.js';

const host = document.getElementById('pdf-editor');
const pdfUrl = host.dataset.pdfUrl;
const pdfId = host.dataset.pdfId;
const fileName = host.dataset.pdfFilename;
let sessionId = host.dataset.sessionId || null;

const titleInput = document.getElementById('pfe-title');
const saveBtn = document.getElementById('pfe-save');
const exportBtn = document.getElementById('pfe-export');
const status = document.getElementById('pfe-status');

function setStatus(msg) { if (status) status.textContent = msg; }

// Load saved values first (if reopening a draft), then mount pre-filled.
let initialValues = null;
if (sessionId) {
    try {
        const res = await fetch(`/api/sessions/${sessionId}`);
        if (res.ok) {
            const s = await res.json();
            initialValues = {};
            for (const f of s.fields) initialValues[f.name] = f.value;
            if (titleInput && s.title) titleInput.value = s.title;
            setStatus('Loaded saved draft.');
        }
    } catch { setStatus('Could not load saved draft.'); }
}

const editor = await mount({ container: host, pdfUrl, initialValues });
setStatus(`Ready · ${editor.pageCount} page(s).`);

const zoom = document.getElementById('pfe-zoom');
zoom?.addEventListener('change', async () => {
    await editor.setScale(parseFloat(zoom.value));
});

function buildSession() {
    const session = editor.getSession();
    session.sessionId = sessionId || '';
    session.sourcePdfId = pdfId;
    session.sourcePdfFileName = fileName;
    session.title = titleInput ? titleInput.value : null;
    return session;
}

saveBtn?.addEventListener('click', async () => {
    setStatus('Saving…');
    try {
        const res = await fetch('/api/sessions', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(buildSession()),
        });
        if (!res.ok) throw new Error(await res.text());
        const saved = await res.json();
        sessionId = saved.sessionId;
        host.dataset.sessionId = sessionId;
        // reflect the session id in the URL so a refresh reopens the draft
        const url = new URL(window.location.href);
        url.searchParams.set('sessionId', sessionId);
        window.history.replaceState(null, '', url);
        setStatus(`Saved at ${new Date().toLocaleTimeString()}.`);
    } catch (e) {
        setStatus('Save failed: ' + e.message);
    }
});

exportBtn?.addEventListener('click', async () => {
    setStatus('Generating flattened PDF…');
    try {
        const res = await fetch(`/api/export/${pdfId}`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(buildSession()),
        });
        if (!res.ok) throw new Error(await res.text());
        const blob = await res.blob();
        const a = document.createElement('a');
        a.href = URL.createObjectURL(blob);
        a.download = `${pdfId}-filled.pdf`;
        document.body.appendChild(a);
        a.click();
        a.remove();
        setStatus('Flattened PDF downloaded.');
    } catch (e) {
        setStatus('Export failed: ' + e.message);
    }
});
