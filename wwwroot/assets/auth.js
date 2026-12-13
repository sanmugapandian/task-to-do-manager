const page = document.body.dataset.authPage;
const form = document.getElementById("auth-form");
const message = document.getElementById("auth-message");
const submitButton = document.getElementById("submit-button");

if (localStorage.getItem("daymark.token") && ["login", "register"].includes(page)) {
  window.location.replace("/");
}

function showMessage(text, success = false) {
  message.textContent = text;
  message.classList.toggle("success", success);
  message.hidden = false;
}

async function submitJson(path, payload) {
  const response = await fetch(path, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(payload)
  });
  const data = await response.json().catch(() => null);
  if (!response.ok) throw new Error(data?.message || Object.values(data?.errors || {}).flat()[0] || "Please check your details and try again.");
  return data;
}

form.addEventListener("submit", async (event) => {
  event.preventDefault();
  message.hidden = true;
  if (!form.reportValidity()) return;
  const originalLabel = submitButton.textContent;
  submitButton.disabled = true;
  submitButton.textContent = page === "forgot" ? "Sending…" : page === "reset" ? "Updating…" : "Please wait…";
  try {
    if (page === "login" || page === "register") {
      const payload = page === "login"
        ? { email: document.getElementById("email").value.trim(), password: document.getElementById("password").value }
        : { name: document.getElementById("name").value.trim(), email: document.getElementById("email").value.trim(), password: document.getElementById("password").value };
      const data = await submitJson(`/api/auth/${page}`, payload);
      localStorage.setItem("daymark.token", data.token);
      localStorage.setItem("daymark.user", JSON.stringify(data.user));
      window.location.replace("/");
      return;
    }
    if (page === "forgot") {
      const data = await submitJson("/api/auth/forgot-password", { email: document.getElementById("email").value.trim() });
      showMessage(data.message, true);
      return;
    }
    if (page === "reset") {
      const password = document.getElementById("password").value;
      const confirmation = document.getElementById("confirm-password").value;
      if (password !== confirmation) throw new Error("Those passwords don't match yet.");
      const data = await submitJson("/api/auth/reset-password", {
        email: document.getElementById("email").value,
        token: document.getElementById("reset-token").value,
        newPassword: password
      });
      showMessage(data.message, true);
      submitButton.textContent = "Password updated";
      window.setTimeout(() => window.location.assign("/login.html"), 1400);
    }
  } catch (error) {
    showMessage(error.message);
  } finally {
    if (document.body.dataset.authPage !== "reset" || submitButton.textContent !== "Password updated") {
      submitButton.disabled = false;
      submitButton.textContent = originalLabel;
    }
  }
});

if (page === "reset") {
  const params = new URLSearchParams(window.location.search);
  document.getElementById("email").value = params.get("email") || "";
  document.getElementById("reset-token").value = params.get("token") || "";
  if (!params.get("email") || !params.get("token")) showMessage("This reset link is incomplete. Request a new one.");
}