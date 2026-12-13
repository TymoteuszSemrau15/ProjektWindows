function val(id) {
    return document.getElementById(id).value;
}

function show(el, text, cls) {
    el.textContent = text;
    el.className = "msg" + (cls ? " " + cls : "");
}

async function api(url, method, body) {
    const res = await fetch(url, {
        method: method || "GET",
        headers: body ? { "Content-Type": "application/json" } : undefined,
        credentials: "same-origin",
        body: body ? JSON.stringify(body) : undefined
    });
    const text = await res.text();
    let data = {};
    try { data = text ? JSON.parse(text) : {}; } catch { data = {}; }
    if (!res.ok) {
        throw new Error(data.error || ("Błąd (" + res.status + ")."));
    }
    return data;
}

async function currentUser() {
    try {
        return await api("/api/auth/ja", "GET");
    } catch {
        return null;
    }
}

async function logout() {
    try { await api("/api/auth/logout", "POST", {}); } catch {}
    location.href = "/Konto/Logowanie";
}