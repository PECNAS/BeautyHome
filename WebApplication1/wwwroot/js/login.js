
const toggleBtn = document.getElementById('toggle-password');
const passwordInput = document.getElementById('password');
const errorEl = document.getElementById('error-message');
const form = document.getElementById('login-form');

toggleBtn.addEventListener('click', () => {
    const isPassword = passwordInput.type === 'password';
passwordInput.type = isPassword ? 'text' : 'password';
toggleBtn.textContent = isPassword ? 'Скрыть' : 'Показать';
});

/*form.addEventListener('submit', (e) => {
    e.preventDefault();

    const login = document.getElementById('login').value.trim();
    const password = passwordInput.value.trim();

    if (!login || !password) {
        showError('Заполните все поля.');
        return;
    }


    //showError('Неверный email или пароль.');
});*/

function showError(message) {
    errorEl.textContent = message;
errorEl.style.display = 'block';
}