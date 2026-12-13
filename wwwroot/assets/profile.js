const profileToken = localStorage.getItem("daymark.token");
if (!profileToken) window.location.replace("/login.html");

const profileForm = document.getElementById("profile-form");
const profileMessage = document.getElementById("profile-message");
const passwordForm = document.getElementById("password-form");
const passwordError = document.getElementById("password-form-error");

async function profileApi(path, options = {}) {
  const response = await fetch(path, {
    ...options,
    headers: {
      Authorization: `Bearer ${profileToken}`,
      ...(options.body ? { "Content-Type": "application/json" } : {}),
      ...options.headers
    }
  });
  if (response.status === 401) {
    localStorage.removeItem("daymark.token");
    window.location.replace("/login.html");
    throw new Error("Your session has expired.");
  }
  const data = await response.json().catch(() => null);
  if (!response.ok) throw new Error(data?.message || "We couldn't save your profile.");
  return data;
}

function setProfileMessage(text, success = false) {
  profileMessage.textContent = text;
  profileMessage.classList.toggle("success", success);
  profileMessage.hidden = false;
}

async function loadProfile() {
  try {
    const user = await profileApi("/api/profile");
    document.getElementById("profile-name").value = user.name;
    document.getElementById("profile-email").value = user.email;
  } catch (error) {
    setProfileMessage(error.message);
  }
}

profileForm.addEventListener("submit", async (event) => {
  event.preventDefault();
  profileMessage.hidden = true;
  if (!profileForm.reportValidity()) return;
  const button = document.getElementById("profile-save");
  button.disabled = true;
  button.textContent = "Saving…";
  try {
    const user = await profileApi("/api/profile", {
      method: "PUT",
      body: JSON.stringify({
        name: document.getElementById("profile-name").value.trim(),
        email: document.getElementById("profile-email").value.trim()
      })
    });
    localStorage.setItem("daymark.user", JSON.stringify(user));
    setProfileMessage("Your profile has been updated.", true);
  } catch (error) {
    setProfileMessage(error.message);
  } finally {
    button.disabled = false;
    button.textContent = "Save changes";
  }
});

document.getElementById("profile-logout").addEventListener("click", () => {
  localStorage.removeItem("daymark.token");
  localStorage.removeItem("daymark.user");
  window.location.replace("/login.html");
});

document.getElementById("change-password-button").addEventListener("click", () => {
  passwordForm.reset();
  passwordError.hidden = true;
  document.getElementById("password-dialog").showModal();
  document.getElementById("current-password").focus();
});

document.querySelectorAll("[data-close]").forEach((button) => {
  button.addEventListener("click", () => document.getElementById(button.dataset.close).close());
});

passwordForm.addEventListener("submit", async (event) => {
  event.preventDefault();
  passwordError.hidden = true;
  if (!passwordForm.reportValidity()) return;

  const currentPassword = document.getElementById("current-password").value;
  const newPassword = document.getElementById("new-password").value;
  const confirmation = document.getElementById("confirm-new-password").value;
  if (newPassword !== confirmation) {
    passwordError.textContent = "Those passwords do not match.";
    passwordError.hidden = false;
    return;
  }
  if (!/[a-z]/.test(newPassword) || !/[A-Z]/.test(newPassword) || !/\d/.test(newPassword)) {
    passwordError.textContent = "Use upper and lower case letters and at least one number.";
    passwordError.hidden = false;
    return;
  }

  const button = document.getElementById("password-save");
  button.disabled = true;
  button.textContent = "Updating…";
  try {
    const data = await profileApi("/api/profile/password", {
      method: "PUT",
      body: JSON.stringify({ currentPassword, newPassword })
    });
    document.getElementById("password-dialog").close();
    setProfileMessage(data.message, true);
  } catch (error) {
    passwordError.textContent = error.message;
    passwordError.hidden = false;
  } finally {
    button.disabled = false;
    button.textContent = "Update password";
  }
});

loadProfile();