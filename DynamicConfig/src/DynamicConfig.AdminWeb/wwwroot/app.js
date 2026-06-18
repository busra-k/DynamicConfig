const apiBase = '/api/configurations';

const mainContent = document.getElementById('main-content');
const modal = document.getElementById('form-modal');
const modalTitle = document.getElementById('modal-title');
const form = document.getElementById('config-form');
const itemIdInput = document.getElementById('item-id');
const nameInput = document.getElementById('name');
const typeInput = document.getElementById('type');
const valueInput = document.getElementById('value');
const applicationNameInput = document.getElementById('applicationName');
const isActiveInput = document.getElementById('isActive');
const saveButton = document.getElementById('save-button');
const openCreateButton = document.getElementById('open-create-button');
const filterInput = document.getElementById('filter-input');
const itemsBody = document.getElementById('items-body');
const toast = document.getElementById('toast');

let allItems = [];
let sortKey = 'id';
let sortDirection = 'asc';
let scrollPosition = 0;
let toastTimeout;

async function loadItems() {
    const response = await fetch(apiBase);
    allItems = await response.json();
    renderItems();
    updateSortIcons();
}

function getFilteredAndSortedItems() {
    const filter = filterInput.value.trim().toLowerCase();
    const filtered = allItems.filter(item =>
        item.name.toLowerCase().includes(filter));

    return filtered.sort((a, b) => compareItems(a, b, sortKey, sortDirection));
}

function compareItems(a, b, key, direction) {
    let left = a[key];
    let right = b[key];

    if (key === 'updatedAt') {
        left = new Date(left).getTime();
        right = new Date(right).getTime();
    }

    if (typeof left === 'boolean') {
        left = left ? 1 : 0;
        right = right ? 1 : 0;
    }

    if (typeof left === 'string') {
        left = left.toLowerCase();
        right = String(right).toLowerCase();
    }

    if (left < right) return direction === 'asc' ? -1 : 1;
    if (left > right) return direction === 'asc' ? 1 : -1;
    return 0;
}

function updateSortIcons() {
    document.querySelectorAll('.sort-button').forEach(button => {
        const icon = button.querySelector('.sort-icon');
        const key = button.dataset.sort;

        if (key === sortKey) {
            icon.textContent = sortDirection === 'asc' ? '▲' : '▼';
            button.classList.add('active');
        } else {
            icon.textContent = '↕';
            button.classList.remove('active');
        }
    });
}

function renderItems() {
    const items = getFilteredAndSortedItems();

    itemsBody.innerHTML = items.map(item => `
        <tr>
            <td>${item.id}</td>
            <td>${escapeHtml(item.name)}</td>
            <td>${escapeHtml(item.type)}</td>
            <td>${escapeHtml(item.value)}</td>
            <td>${item.isActive ? 'true' : 'false'}</td>
            <td>${escapeHtml(item.applicationName)}</td>
            <td>${new Date(item.updatedAt).toLocaleString('tr-TR')}</td>
            <td><button type="button" class="edit-button" data-id="${item.id}">Düzenle</button></td>
        </tr>
    `).join('');

    document.querySelectorAll('.edit-button').forEach(button => {
        button.addEventListener('click', (e) => {
            e.preventDefault();
            openEditModal(Number(button.dataset.id));
        });
    });
}

function escapeHtml(value) {
    return String(value)
        .replaceAll('&', '&amp;')
        .replaceAll('<', '&lt;')
        .replaceAll('>', '&gt;')
        .replaceAll('"', '&quot;');
}

function isFormValid() {
    return nameInput.value.trim() !== ''
        && typeInput.value.trim() !== ''
        && valueInput.value.trim() !== ''
        && applicationNameInput.value.trim() !== '';
}

function updateSaveButtonState() {
    saveButton.disabled = !isFormValid();
}

function showToast(message) {
    toast.textContent = message;
    toast.classList.add('show');

    clearTimeout(toastTimeout);
    toastTimeout = setTimeout(() => {
        toast.classList.remove('show');
    }, 3000);
}

function openModal() {
    scrollPosition = window.scrollY;
    modal.classList.add('is-open');
    modal.setAttribute('aria-hidden', 'false');
    document.body.classList.add('modal-open');
    document.body.style.top = `-${scrollPosition}px`;
    mainContent.setAttribute('inert', '');
}

function closeModal() {
    modal.classList.remove('is-open');
    modal.setAttribute('aria-hidden', 'true');
    document.body.classList.remove('modal-open');
    document.body.style.top = '';
    window.scrollTo(0, scrollPosition);
    mainContent.removeAttribute('inert');
    form.reset();
    itemIdInput.value = '';
    isActiveInput.checked = true;
    updateSaveButtonState();
}

function openCreateModal() {
    modalTitle.textContent = 'Yeni Kayıt';
    saveButton.textContent = 'Kaydet';
    itemIdInput.value = '';
    form.reset();
    isActiveInput.checked = true;
    openModal();
    updateSaveButtonState();
    setTimeout(() => nameInput.focus({ preventScroll: true }), 50);
}

function openEditModal(id) {
    const item = allItems.find(x => x.id === id);
    if (!item) return;

    modalTitle.textContent = 'Kayıt Düzenle';
    saveButton.textContent = 'Güncelle';
    itemIdInput.value = String(item.id);
    nameInput.value = item.name;
    typeInput.value = item.type;
    valueInput.value = item.value;
    applicationNameInput.value = item.applicationName;
    isActiveInput.checked = item.isActive;
    openModal();
    updateSaveButtonState();
    setTimeout(() => nameInput.focus({ preventScroll: true }), 50);
}

form.addEventListener('submit', async (event) => {
    event.preventDefault();

    const payload = {
        name: nameInput.value.trim(),
        type: typeInput.value,
        value: valueInput.value,
        isActive: isActiveInput.checked,
        applicationName: applicationNameInput.value.trim()
    };

    const id = itemIdInput.value;
    const url = id ? `${apiBase}/${id}` : apiBase;
    const method = id ? 'PUT' : 'POST';

    const response = await fetch(url, {
        method,
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
    });

    if (!response.ok) {
        alert(id ? 'Kayıt güncellenemedi.' : 'Kayıt eklenemedi.');
        return;
    }

    closeModal();
    showToast(id ? 'Kayıt başarıyla güncellendi.' : 'Kayıt başarıyla eklendi.');
    await loadItems();
});

[nameInput, typeInput, valueInput, applicationNameInput].forEach(input => {
    input.addEventListener('input', updateSaveButtonState);
    input.addEventListener('change', updateSaveButtonState);
});

document.querySelectorAll('[data-close-modal]').forEach(el => {
    el.addEventListener('click', closeModal);
});

document.querySelectorAll('.sort-button').forEach(button => {
    button.addEventListener('click', () => {
        const key = button.dataset.sort;
        if (sortKey === key) {
            sortDirection = sortDirection === 'asc' ? 'desc' : 'asc';
        } else {
            sortKey = key;
            sortDirection = 'asc';
        }
        renderItems();
        updateSortIcons();
    });
});

document.addEventListener('keydown', (event) => {
    if (event.key === 'Escape' && modal.classList.contains('is-open')) {
        closeModal();
    }
});

openCreateButton.addEventListener('click', (e) => {
    e.preventDefault();
    openCreateModal();
});

filterInput.addEventListener('input', renderItems);

loadItems().catch(() => alert('Kayıtlar yüklenemedi.'));
