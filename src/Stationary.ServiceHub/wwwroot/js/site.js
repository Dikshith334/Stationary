const routes = {
  health: "/health",
  token: "/api/auth/token",
  items: "/api/stationary/items",
  partnerRequests: "/api/stationary/partner-requests"
};

let accessToken = sessionStorage.getItem("stationary.jwt") || "";

const elements = {
  healthStatus: document.querySelector("#healthStatus"),
  healthText: document.querySelector("#healthText"),
  tokenState: document.querySelector("#tokenState"),
  authForm: document.querySelector("#authForm"),
  createForm: document.querySelector("#createForm"),
  partnerForm: document.querySelector("#partnerForm"),
  refreshItems: document.querySelector("#refreshItems"),
  inventoryRows: document.querySelector("#inventoryRows"),
  partnerResult: document.querySelector("#partnerResult")
};

async function api(path, options = {}) {
  const headers = new Headers(options.headers || {});

  if (options.body && !headers.has("Content-Type")) {
    headers.set("Content-Type", "application/json");
  }

  if (accessToken) {
    headers.set("Authorization", `Bearer ${accessToken}`);
  }

  const response = await fetch(path, { ...options, headers });

  if (!response.ok) {
    const text = await response.text();
    throw new Error(text || `${response.status} ${response.statusText}`);
  }

  if (response.status === 204) {
    return null;
  }

  return response.json();
}

function setHealth(ok, text) {
  elements.healthStatus.className = `status-dot ${ok ? "status-dot--ok" : "status-dot--bad"}`;
  elements.healthText.textContent = text;
}

function setTokenState() {
  elements.tokenState.textContent = accessToken ? "Token ready" : "No token";
  elements.tokenState.className = `pill ${accessToken ? "pill--ok" : "pill--muted"}`;
}

async function checkHealth() {
  try {
    const health = await api(routes.health);
    setHealth(true, health.mongo === "reachable" ? "MongoDB online" : "API online");
  } catch {
    setHealth(false, "API offline");
  }
}

async function loadItems() {
  if (!accessToken) {
    elements.inventoryRows.innerHTML = '<tr><td colspan="8" class="empty-cell">Sign in to load inventory.</td></tr>';
    return;
  }

  try {
    const items = await api(routes.items);

    if (!items.length) {
      elements.inventoryRows.innerHTML = '<tr><td colspan="8" class="empty-cell">No rows found.</td></tr>';
      return;
    }

    elements.inventoryRows.innerHTML = items.map(item => `
      <tr>
        <td><strong>${escapeHtml(item.catalogCode)}</strong><small>${escapeHtml(item.formatSize)}</small></td>
        <td>${escapeHtml(item.shelfLabel)}</td>
        <td>${escapeHtml(item.stationaryType)}</td>
        <td>${escapeHtml(item.writingSpec)}</td>
        <td>${escapeHtml(item.rackSlot)}</td>
        <td>${item.availableUnits}</td>
        <td>Rs. ${Number(item.retailRupees).toFixed(2)}</td>
        <td><button class="danger-button" type="button" data-delete-id="${escapeHtml(item.id)}">Delete</button></td>
      </tr>
    `).join("");
  } catch (error) {
    elements.inventoryRows.innerHTML = `<tr><td colspan="8" class="empty-cell">${escapeHtml(shortError(error))}</td></tr>`;
  }
}

async function signIn(event) {
  event.preventDefault();

  const request = {
    clientId: fieldValue("clientId"),
    clientSecret: fieldValue("clientSecret"),
    moduleName: "stationary-dashboard"
  };

  try {
    const token = await api(routes.token, {
      method: "POST",
      body: JSON.stringify(request)
    });

    accessToken = token.accessToken;
    sessionStorage.setItem("stationary.jwt", accessToken);
    setTokenState();
    await loadItems();
  } catch (error) {
    showPartnerMessage(shortError(error));
  }
}

async function createItem(event) {
  event.preventDefault();

  const request = {
    catalogCode: fieldValue("catalogCode"),
    shelfLabel: fieldValue("shelfLabel"),
    stationaryType: fieldValue("stationaryType"),
    materialGrade: fieldValue("materialGrade"),
    writingSpec: fieldValue("writingSpec"),
    formatSize: fieldValue("formatSize"),
    bundleCount: numberValue("bundleCount"),
    shadeSet: fieldValue("shadeSet"),
    rackSlot: fieldValue("rackSlot"),
    restockFloor: numberValue("restockFloor"),
    availableUnits: numberValue("availableUnits"),
    retailRupees: decimalValue("retailRupees"),
    examKitReady: document.querySelector("#examKitReady").checked
  };

  try {
    await api(routes.items, {
      method: "POST",
      body: JSON.stringify(request)
    });

    await loadItems();
  } catch (error) {
    showPartnerMessage(shortError(error));
  }
}

async function sendPartnerRequest(event) {
  event.preventDefault();

  const request = {
    moduleName: fieldValue("moduleName"),
    useCase: fieldValue("useCase"),
    requiredUnits: numberValue("requiredUnits"),
    preferredStationaryType: fieldValue("preferredStationaryType"),
    maxRetailRupees: decimalValue("maxRetailRupees")
  };

  try {
    const response = await api(routes.partnerRequests, {
      method: "POST",
      body: JSON.stringify(request)
    });

    const recommendations = response.recommendations.length
      ? `<ul>${response.recommendations.map(item => `<li>${escapeHtml(item.catalogCode)} - ${escapeHtml(item.shelfLabel)} - Rs. ${Number(item.retailRupees).toFixed(2)}</li>`).join("")}</ul>`
      : "<p>No matching stock.</p>";

    elements.partnerResult.innerHTML = `<strong>${escapeHtml(response.moduleName)}</strong>${recommendations}`;
  } catch (error) {
    showPartnerMessage(shortError(error));
  }
}

async function deleteItem(id) {
  try {
    await api(`${routes.items}/${encodeURIComponent(id)}`, { method: "DELETE" });
    await loadItems();
  } catch (error) {
    showPartnerMessage(shortError(error));
  }
}

function fieldValue(id) {
  return document.querySelector(`#${id}`).value.trim();
}

function numberValue(id) {
  return Number.parseInt(fieldValue(id), 10);
}

function decimalValue(id) {
  return Number.parseFloat(fieldValue(id));
}

function escapeHtml(value) {
  return String(value ?? "")
    .replaceAll("&", "&amp;")
    .replaceAll("<", "&lt;")
    .replaceAll(">", "&gt;")
    .replaceAll('"', "&quot;")
    .replaceAll("'", "&#039;");
}

function shortError(error) {
  try {
    const parsed = JSON.parse(error.message);
    return parsed.title || parsed.message || error.message;
  } catch {
    return error.message;
  }
}

function showPartnerMessage(message) {
  elements.partnerResult.innerHTML = `<span class="toast-line">${escapeHtml(message)}</span>`;
}

elements.authForm.addEventListener("submit", signIn);
elements.createForm.addEventListener("submit", createItem);
elements.partnerForm.addEventListener("submit", sendPartnerRequest);
elements.refreshItems.addEventListener("click", loadItems);
elements.inventoryRows.addEventListener("click", event => {
  const button = event.target.closest("[data-delete-id]");
  if (button) {
    deleteItem(button.dataset.deleteId);
  }
});

setTokenState();
checkHealth();
loadItems();
