document.addEventListener('DOMContentLoaded', function () {
    // Фильтрация бронирований по вкладкам
    const filterTabs = document.querySelectorAll('.filter-tab');
    const bookingCards = document.querySelectorAll('.booking-card');
    const emptyState = document.getElementById('empty-bookings');

    filterTabs.forEach(tab => {
        tab.addEventListener('click', function () {
            // Убрать активный класс у всех вкладок
            filterTabs.forEach(t => t.classList.remove('active'));
            // Добавить активный класс текущей вкладке
            this.classList.add('active');

            const filter = this.dataset.filter;
            let visibleCount = 0;

            // Показать/скрыть карточки в зависимости от фильтра
            bookingCards.forEach(card => {
                if (filter === 'all' || card.dataset.status === filter) {
                    card.style.display = 'block';
                    visibleCount++;
                } else {
                    card.style.display = 'none';
                }
            });

            // Показать/скрыть пустое состояние
            if (visibleCount === 0) {
                emptyState.style.display = 'block';
            } else {
                emptyState.style.display = 'none';
            }
        });
    });

    // Обработка кнопок действий
    const cancelButtons = document.querySelectorAll('.booking-actions .btn-outline:nth-child(2)');
    cancelButtons.forEach(btn => {
        btn.addEventListener('click', function () {
            const card = this.closest('.booking-card');
            const statusDiv = card.querySelector('.booking-status');

            if (confirm('Вы уверены, что хотите отменить бронирование?')) {
                statusDiv.textContent = 'Отменено';
                statusDiv.className = 'booking-status status-cancelled';
                statusDiv.style.backgroundColor = '#f8d7da';
                statusDiv.style.color = '#721c24';

                // Изменить статус карточки
                card.dataset.status = 'cancelled';

                // Обновить статистику
                updateStats();
            }
        });
    });

    // Функция обновления статистики (заглушка)
    function updateStats() {
        console.log('Статистика обновлена');
    }

    // Поиск по бронированиям
    const searchInput = document.querySelector('.search-bookings input');
    searchInput.addEventListener('input', function () {
        const searchTerm = this.value.toLowerCase();

        bookingCards.forEach(card => {
            const masterName = card.querySelector('h4').textContent.toLowerCase();
            const service = card.querySelector('.master-details p').textContent.toLowerCase();

            if (masterName.includes(searchTerm) || service.includes(searchTerm)) {
                card.style.display = 'block';
            } else {
                card.style.display = 'none';
            }
        });
    });
});