const token = localStorage.getItem("daymark.token");
if (!token) window.location.replace("/login.html");

const state = { tasks: [], categories: [], dashboard: null, view: "dashboard", searchTimer: null };
const byId = (id) => document.getElementById(id);
const taskList = byId("task-list");

function escapeHtml(value = "") {
  return String(value).replace(/[&<>"']/g, (character) => ({
    "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;"
  })[character]);
}

async function api(path, options = {}) {
  const headers = new Headers(options.headers || {});
  headers.set("Authorization", `Bearer ${token}`);
  if (options.body && !headers.has("Content-Type")) headers.set("Content-Type", "application/json");
  const response = await fetch(path, { ...options, headers });
  if (response.status === 401) {
    localStorage.removeItem("daymark.token");
    localStorage.removeItem("daymark.user");
    window.location.replace("/login.html");
    throw new Error("Your session has expired. Please sign in again.");
  }
  if (response.status === 204) return null;
  const data = await response.json().catch(() => null);
  if (!response.ok) {
    const message = data?.message || data?.title || "Something went wrong. Please try again.";
    throw new Error(message);
  }
  return data;
}

function showToast(message, isError = false) {
  const toast = document.createElement("div");
  toast.className = `toast${isError ? " is-error" : ""}`;
  toast.textContent = message;
  byId("toast-region").append(toast);
  window.setTimeout(() => toast.remove(), 3600);
}

function setLoading(isLoading) {
  byId("list-loading").hidden = !isLoading;
  taskList.hidden = isLoading;
  byId("empty-state").hidden = true;
  byId("list-error").hidden = true;
}

function setListError(message) {
  byId("list-loading").hidden = true;
  taskList.hidden = true;
  byId("empty-state").hidden = true;
  byId("list-error").hidden = false;
  byId("error-copy").textContent = message;
}

function dateKey(value) {
  return value ? String(value).slice(0, 10) : "";
}

function localToday() {
  const now = new Date();
  return `${now.getFullYear()}-${String(now.getMonth() + 1).padStart(2, "0")}-${String(now.getDate()).padStart(2, "0")}`;
}

function formatDueDate(value) {
  const key = dateKey(value);
  if (!key) return "No due date";
  const [year, month, day] = key.split("-").map(Number);
  return new Intl.DateTimeFormat(undefined, { month: "short", day: "numeric" }).format(new Date(year, month - 1, day));
}

function statusLabel(status) {
  return status === "InProgress" ? "In progress" : status;
}

function renderStats() {
  const summary = state.dashboard || {};
  byId("stat-total").textContent = summary.totalTasks ?? 0;
  byId("stat-pending").textContent = summary.pendingTasks ?? 0;
  byId("stat-progress").textContent = summary.inProgressTasks ?? 0;
  byId("stat-completed").textContent = summary.completedTasks ?? 0;
  byId("nav-task-count").textContent = summary.totalTasks ?? 0;
  byId("notification-dot").hidden = !(summary.overdueTasks > 0);
}

function renderCategorySelects() {
  const filter = byId("category-filter");
  const taskCategory = byId("task-category");
  const selectedFilter = filter.value;
  const selectedTaskCategory = taskCategory.value;
  const options = state.categories.map((category) =>
    `<option value="${escapeHtml(category.id)}">${escapeHtml(category.name)}</option>`).join("");
  filter.innerHTML = `<option value="">All categories</option>${options}`;
  taskCategory.innerHTML = `<option value="">No category</option>${options}`;
  filter.value = selectedFilter;
  taskCategory.value = selectedTaskCategory;
}

function visibleTasks() {
  const today = localToday();
  if (state.view === "today") return state.tasks.filter((task) => task.status !== "Completed" && dateKey(task.dueDate) === today);
  if (state.view === "upcoming") return state.tasks.filter((task) => task.status !== "Completed" && dateKey(task.dueDate) > today);
  if (state.view === "completed") return state.tasks.filter((task) => task.status === "Completed");
  if (state.view === "pending") return state.tasks.filter((task) => task.status === "Pending");
  if (state.view === "progress") return state.tasks.filter((task) => task.status === "InProgress");
  return state.tasks;
}

function taskRow(task) {
  const completed = task.status === "Completed";
  const due = dateKey(task.dueDate);
  const overdue = due && due < localToday() && !completed;
  const priorityClass = `priority-${String(task.priority).toLowerCase()}`;
  const statusClass = `status-${String(task.status).toLowerCase()}`;
  return `<article class="task-row" data-task-id="${escapeHtml(task.id)}">
    <div class="task-main"><button class="task-check${completed ? " is-complete" : ""}" data-task-action="toggle" aria-label="${completed ? "Mark as pending" : "Mark as completed"}" title="${completed ? "Mark as pending" : "Mark as completed"}">${completed ? "✓" : ""}</button><div class="task-copy"><p class="task-title${completed ? " is-complete" : ""}" title="${escapeHtml(task.title)}">${escapeHtml(task.title)}</p><p class="task-description">${escapeHtml(task.description || "No description")}</p></div></div>
    <div class="task-category-cell"><span class="category-chip">${escapeHtml(task.categoryName || "Uncategorized")}</span></div>
    <div class="task-priority-cell"><span class="priority-chip ${priorityClass}">${escapeHtml(task.priority)}</span></div>
    <div class="task-status-cell"><span class="status-chip ${statusClass}">${escapeHtml(statusLabel(task.status))}</span></div>
    <div class="task-date-cell task-date${overdue ? " is-overdue" : ""}">${overdue ? "Overdue · " : ""}${formatDueDate(task.dueDate)}</div>
    <div class="task-actions"><button class="task-action" data-task-action="edit" aria-label="Edit ${escapeHtml(task.title)}" title="Edit task">✎</button><button class="task-action delete" data-task-action="delete" aria-label="Delete ${escapeHtml(task.title)}" title="Delete task">×</button></div>
  </article>`;
}

function renderTasks() {
  const tasks = visibleTasks();
  taskList.innerHTML = tasks.map(taskRow).join("");
  taskList.hidden = tasks.length === 0;
  byId("empty-state").hidden = tasks.length > 0;
  byId("list-loading").hidden = true;
  byId("list-error").hidden = true;
  byId("list-result-count").textContent = `${tasks.length} ${tasks.length === 1 ? "task" : "tasks"}`;
  const emptyCopy = {
    today: "Nothing due today. Enjoy the breathing room.",
    upcoming: "No upcoming tasks. Add a due date when plans take shape.",
    completed: "Finished tasks will find their way here.",
    pending: "You're all caught up on pending tasks.",
    progress: "Start a task and move it here when you begin."
  };
  byId("empty-heading").textContent = tasks.length === 0 && state.tasks.length > 0 && ["today", "upcoming", "completed", "pending", "progress"].includes(state.view)
    ? "No tasks in this view"
    : "A clear page is a good place to start.";
  byId("empty-copy").textContent = emptyCopy[state.view] || "Add a task when something comes to mind.";
}

function getTaskQuery() {
  const params = new URLSearchParams();
  const search = byId("search-input").value.trim();
  const status = byId("status-filter").value || (state.view === "completed" ? "Completed" : state.view === "pending" ? "Pending" : state.view === "progress" ? "InProgress" : "");
  const priority = byId("priority-filter").value;
  const categoryId = byId("category-filter").value;
  if (search) params.set("search", search);
  if (status) params.set("status", status);
  if (priority) params.set("priority", priority);
  if (categoryId) params.set("categoryId", categoryId);
  if (byId("overdue-filter").checked) params.set("overdue", "true");
  if (byId("sort-filter").value) params.set("sort", byId("sort-filter").value);
  return params.toString();
}

async function loadTasks() {
  setLoading(true);
  try {
    const query = getTaskQuery();
    state.tasks = await api(`/api/tasks${query ? `?${query}` : ""}`);
    renderTasks();
  } catch (error) {
    setListError(error.message);
  }
}

async function loadDashboard() {
  try {
    state.dashboard = await api("/api/dashboard");
    renderStats();
  } catch (error) {
    showToast(error.message, true);
  }
}

async function loadCategories() {
  try {
    state.categories = await api("/api/categories");
    renderCategorySelects();
    renderCategories();
  } catch (error) {
    showToast(error.message, true);
  }
}

async function loadProfile() {
  try {
    const user = await api("/api/profile");
    localStorage.setItem("daymark.user", JSON.stringify(user));
    const firstName = user.name.trim().split(/\s+/)[0] || "there";
    byId("welcome-heading").textContent = `Good to see you, ${firstName}.`;
    byId("sidebar-name").textContent = user.name;
    byId("sidebar-email").textContent = user.email;
    byId("sidebar-avatar").textContent = user.name.charAt(0).toUpperCase();
    byId("header-avatar").textContent = user.name.charAt(0).toUpperCase();
  } catch (error) {
    showToast(error.message, true);
  }
}

function renderCategories() {
  const grid = byId("category-grid");
  grid.innerHTML = state.categories.map((category) => `<article class="category-card" data-category-id="${escapeHtml(category.id)}"><div class="category-card-top"><span class="category-icon">◇</span><div class="category-actions"><button class="task-action" data-category-action="edit" aria-label="Edit ${escapeHtml(category.name)}">✎</button><button class="task-action delete" data-category-action="delete" aria-label="Delete ${escapeHtml(category.name)}">×</button></div></div><h3>${escapeHtml(category.name)}</h3><p>${category.taskCount} ${category.taskCount === 1 ? "task" : "tasks"}</p></article>`).join("");
  byId("category-empty").hidden = state.categories.length > 0;
  grid.hidden = state.categories.length === 0;
}

function setView(view) {
  state.view = view;
  document.querySelectorAll(".nav-link[data-view]").forEach((link) => link.classList.toggle("is-active", link.dataset.view === view));
  const labels = { dashboard: "Dashboard", tasks: "My tasks", today: "Today", upcoming: "Upcoming", completed: "Completed", categories: "Categories", pending: "Pending", progress: "In progress" };
  byId("view-breadcrumb").textContent = labels[view] || "Dashboard";
  byId("list-heading").textContent = view === "dashboard" ? "All tasks" : labels[view] || "All tasks";
  byId("task-section").hidden = view === "categories";
  byId("category-section").hidden = view !== "categories";
  byId("sidebar").classList.remove("is-open");
  if (view === "categories") loadCategories();
  else loadTasks();
}

function openTaskDialog(task = null) {
  byId("task-form").reset();
  byId("task-form-error").hidden = true;
  byId("task-id").value = task?.id || "";
  byId("task-dialog-title").textContent = task ? "Edit task" : "New task";
  byId("task-title").value = task?.title || "";
  byId("task-description").value = task?.description || "";
  byId("task-category").value = task?.categoryId || "";
  byId("task-priority").value = task?.priority || "Medium";
  byId("task-status").value = task?.status || "Pending";
  byId("task-due").value = dateKey(task?.dueDate);
  byId("task-dialog").showModal();
  byId("task-title").focus();
}

function openCategoryDialog(category = null) {
  byId("category-form").reset();
  byId("category-form-error").hidden = true;
  byId("category-id").value = category?.id || "";
  byId("category-name").value = category?.name || "";
  byId("category-dialog-title").textContent = category ? "Edit category" : "New category";
  byId("category-dialog").showModal();
  byId("category-name").focus();
}

async function saveTask(event) {
  event.preventDefault();
  const title = byId("task-title").value.trim();
  const error = byId("task-form-error");
  if (!title) { error.textContent = "Add a task name to continue."; error.hidden = false; return; }
  const id = byId("task-id").value;
  const due = byId("task-due").value;
  const payload = {
    title,
    description: byId("task-description").value.trim(),
    categoryId: byId("task-category").value || null,
    priority: byId("task-priority").value,
    status: byId("task-status").value,
    dueDate: due ? `${due}T00:00:00` : null
  };
  const button = byId("task-save-button");
  button.disabled = true;
  button.textContent = "Saving…";
  try {
    await api(id ? `/api/tasks/${id}` : "/api/tasks", { method: id ? "PUT" : "POST", body: JSON.stringify(payload) });
    byId("task-dialog").close();
    showToast(id ? "Task updated." : "Task created.");
    await Promise.all([loadTasks(), loadDashboard()]);
  } catch (saveError) {
    error.textContent = saveError.message;
    error.hidden = false;
  } finally {
    button.disabled = false;
    button.textContent = "Save task";
  }
}

async function saveCategory(event) {
  event.preventDefault();
  const name = byId("category-name").value.trim();
  const error = byId("category-form-error");
  if (!name) { error.textContent = "Add a category name to continue."; error.hidden = false; return; }
  const id = byId("category-id").value;
  const button = byId("category-save-button");
  button.disabled = true;
  button.textContent = "Saving…";
  try {
    await api(id ? `/api/categories/${id}` : "/api/categories", { method: id ? "PUT" : "POST", body: JSON.stringify({ name }) });
    byId("category-dialog").close();
    showToast(id ? "Category updated." : "Category created.");
    await Promise.all([loadCategories(), loadTasks()]);
  } catch (saveError) {
    error.textContent = saveError.message;
    error.hidden = false;
  } finally {
    button.disabled = false;
    button.textContent = "Save category";
  }
}

async function handleTaskAction(event) {
  const button = event.target.closest("[data-task-action]");
  if (!button) return;
  const row = button.closest("[data-task-id]");
  const task = state.tasks.find((item) => item.id === row?.dataset.taskId);
  if (!task) return;
  if (button.dataset.taskAction === "edit") openTaskDialog(task);
  if (button.dataset.taskAction === "toggle") {
    const status = task.status === "Completed" ? "Pending" : "Completed";
    try {
      await api(`/api/tasks/${task.id}`, { method: "PUT", body: JSON.stringify({ ...task, status, dueDate: task.dueDate }) });
      showToast(status === "Completed" ? "Task completed." : "Task moved back to pending.");
      await Promise.all([loadTasks(), loadDashboard()]);
    } catch (error) { showToast(error.message, true); }
  }
  if (button.dataset.taskAction === "delete" && window.confirm(`Delete “${task.title}”? This can't be undone.`)) {
    try {
      await api(`/api/tasks/${task.id}`, { method: "DELETE" });
      showToast("Task deleted.");
      await Promise.all([loadTasks(), loadDashboard()]);
    } catch (error) { showToast(error.message, true); }
  }
}

async function handleCategoryAction(event) {
  const button = event.target.closest("[data-category-action]");
  if (!button) return;
  const card = button.closest("[data-category-id]");
  const category = state.categories.find((item) => item.id === card?.dataset.categoryId);
  if (!category) return;
  if (button.dataset.categoryAction === "edit") openCategoryDialog(category);
  if (button.dataset.categoryAction === "delete" && window.confirm(`Delete “${category.name}”? Tasks in this category will remain uncategorized.`)) {
    try {
      await api(`/api/categories/${category.id}`, { method: "DELETE" });
      showToast("Category deleted.");
      await Promise.all([loadCategories(), loadTasks()]);
    } catch (error) { showToast(error.message, true); }
  }
}

function setupEvents() {
  document.querySelectorAll(".nav-link[data-view]").forEach((button) => button.addEventListener("click", () => setView(button.dataset.view)));
  document.querySelectorAll("[data-stat-view]").forEach((button) => button.addEventListener("click", () => {
    const view = button.dataset.statView;
    byId("status-filter").value = "";
    setView(view);
  }));
  ["status-filter", "priority-filter", "category-filter", "sort-filter", "overdue-filter"].forEach((id) => byId(id).addEventListener("change", loadTasks));
  byId("search-input").addEventListener("input", () => {
    window.clearTimeout(state.searchTimer);
    state.searchTimer = window.setTimeout(loadTasks, 250);
  });
  ["add-task-button", "add-task-button-secondary", "empty-add-button"].forEach((id) => byId(id).addEventListener("click", () => openTaskDialog()));
  ["add-category-button", "category-empty-add", "manage-categories-button"].forEach((id) => byId(id).addEventListener("click", () => {
    if (id === "manage-categories-button") setView("categories");
    else openCategoryDialog();
  }));
  byId("task-form").addEventListener("submit", saveTask);
  byId("category-form").addEventListener("submit", saveCategory);
  taskList.addEventListener("click", handleTaskAction);
  byId("category-grid").addEventListener("click", handleCategoryAction);
  document.querySelectorAll("[data-close]").forEach((button) => button.addEventListener("click", () => byId(button.dataset.close).close()));
  byId("retry-button").addEventListener("click", loadTasks);
  byId("logout-button").addEventListener("click", () => {
    localStorage.removeItem("daymark.token");
    localStorage.removeItem("daymark.user");
    window.location.replace("/login.html");
  });
  byId("menu-button").addEventListener("click", () => byId("sidebar").classList.toggle("is-open"));
  byId("notifications-button").addEventListener("click", async () => {
    try {
      const overdue = await api("/api/tasks?overdue=true&sort=due");
      showToast(overdue.length ? `${overdue.length} overdue ${overdue.length === 1 ? "task needs" : "tasks need"} your attention.` : "You're all caught up on due dates.");
    } catch (error) { showToast(error.message, true); }
  });
  byId("search-input").addEventListener("keydown", (event) => {
    if (event.key === "Enter") { window.clearTimeout(state.searchTimer); loadTasks(); }
  });
  document.addEventListener("keydown", (event) => {
    if ((event.ctrlKey || event.metaKey) && event.key.toLowerCase() === "k") {
      event.preventDefault();
      byId("search-input").focus();
    }
  });
}

function initialize() {
  byId("current-date").textContent = new Intl.DateTimeFormat(undefined, { weekday: "long", month: "long", day: "numeric", year: "numeric" }).format(new Date());
  byId("footer-year").textContent = new Date().getFullYear();
  byId("today-label").textContent = new Intl.DateTimeFormat(undefined, { weekday: "long" }).format(new Date()).toUpperCase() + " · YOUR DAY, IN FOCUS";
  setupEvents();
  Promise.all([loadDashboard(), loadCategories(), loadProfile(), loadTasks()]);
}

initialize();