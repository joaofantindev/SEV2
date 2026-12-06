document.addEventListener("DOMContentLoaded", () => {
  const onlyDigits = (v) => (v || "").replace(/\D/g, "");
  const maskCpf = (v) => {
    const d = onlyDigits(v).slice(0, 11);
    return d.replace(/(\d{3})(\d)/, "$1.$2").replace(/(\d{3})(\d)/, "$1.$2").replace(/(\d{3})(\d{1,2})$/, "$1-$2");
  };
  const maskPhone = (v) => {
    const d = onlyDigits(v).slice(0, 11);
    if (d.length <= 10) return d.replace(/(\d{2})(\d)/, "($1) $2").replace(/(\d{4})(\d)/, "$1-$2");
    return d.replace(/(\d{2})(\d)/, "($1) $2").replace(/(\d{5})(\d)/, "$1-$2");
  };
  const maskCep = (v) => onlyDigits(v).slice(0,8).replace(/(\d{5})(\d)/, "$1-$2");
  const missingMarker = (v) => {
    const t = (v || "").trim().toLowerCase();
    return t === "" || ["-","--","n/a","na","n/d","nd","null","vazio","sem","nenhum","nenhuma","faltante","faltando","nao informado","não informado","ausente"].includes(t);
  };

  const validCpf = (v) => {
    const d = onlyDigits(v);
    if (d.length !== 11 || /^(\d)\1{10}$/.test(d)) return false;
    for (let pos = 0; pos < 2; pos++) {
      let sum = 0;
      for (let i = 0; i < 9 + pos; i++) sum += Number(d[i]) * (10 + pos - i);
      let digit = (sum * 10) % 11;
      if (digit === 10) digit = 0;
      if (digit !== Number(d[9 + pos])) return false;
    }
    return true;
  };

  document.querySelectorAll("[data-mask='cpf']").forEach(el => {
    el.addEventListener("input", e => {
      e.target.value = maskCpf(e.target.value);
      const digits = onlyDigits(e.target.value);
      const invalid = digits.length === 11 && !validCpf(digits);
      e.target.classList.toggle("is-invalid", invalid);
      e.target.setCustomValidity(invalid ? "CPF inválido." : "");
    });
  });
  document.querySelectorAll("[data-mask='phone']").forEach(el => el.addEventListener("input", e => {
    if (missingMarker(e.target.value) && onlyDigits(e.target.value).length === 0) { e.target.value = e.target.value.trim(); return; }
    e.target.value = maskPhone(e.target.value);
  }));
  document.querySelectorAll("[data-mask='cep']").forEach(el => el.addEventListener("input", e => {
    if (missingMarker(e.target.value) && onlyDigits(e.target.value).length === 0) { e.target.value = e.target.value.trim(); return; }
    e.target.value = maskCep(e.target.value);
  }));

  const btn = document.getElementById("notifBtn");
  const panel = document.getElementById("notifPanel");
  const content = document.getElementById("notifContent");
  const dot = document.getElementById("notifDot");
  const clearBtn = document.getElementById("notifClearBtn");
  if (!btn || !panel || !content || !dot || !clearBtn) return;

  const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
  const token = tokenInput ? tokenInput.value : null;

  async function loadSummary() {
    try {
      const res = await fetch("/Notificacoes/Summary", { headers: { "Accept": "application/json" } });
      if (!res.ok) throw new Error();
      const data = await res.json();
      const changed = Number(data.changedData ?? data.ChangedData ?? 0);
      const clients = Number(data.affectedClients ?? data.AffectedClients ?? 0);
      dot.style.display = changed > 0 ? "block" : "none";
      content.replaceChildren();
      if (changed > 0) {
        const clientsLine = document.createElement("div");
        const clientsValue = document.createElement("strong");
        clientsValue.textContent = String(clients);
        clientsLine.append(clientsValue, document.createTextNode(" cliente(s) com dados modificados"));

        const changedLine = document.createElement("div");
        const changedValue = document.createElement("strong");
        changedValue.textContent = String(changed);
        changedLine.append(changedValue, document.createTextNode(" alteração(ões) registrada(s)"));

        content.append(clientsLine, changedLine);
      } else {
        const empty = document.createElement("div");
        empty.textContent = "Nenhuma notificação nova.";
        content.append(empty);
      }
    } catch {
      content.textContent = "Não foi possível carregar notificações.";
    }
  }

  btn.addEventListener("click", async () => {
    panel.style.display = panel.style.display === "none" ? "block" : "none";
    if (panel.style.display === "block") await loadSummary();
  });

  clearBtn.addEventListener("click", async () => {
    try {
      const headers = {};
      if (token) headers["RequestVerificationToken"] = token;
      await fetch("/Notificacoes/Clear", { method: "POST", headers });
      await loadSummary();
    } catch { }
  });

  document.addEventListener("click", (e) => {
    if (!panel.contains(e.target) && !btn.contains(e.target)) panel.style.display = "none";
  });

  loadSummary();
});
