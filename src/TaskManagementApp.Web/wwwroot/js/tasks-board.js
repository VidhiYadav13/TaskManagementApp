(function () {
    let draggedCard = null;

    function updateColumnCounts() {
        document.querySelectorAll('.kanban-column').forEach(col => {
            const count = col.querySelectorAll('.task-card').length;
            const badge = col.querySelector('.kanban-col-count');
            if (badge) badge.textContent = count;
        });
    }

    async function patchTaskStatus(taskId, newStatus) {
        const res = await fetch(`/api/tasks/${taskId}/status`, {
            method: 'PATCH',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ status: newStatus })
        });
        if (!res.ok) {
            const payload = await res.json().catch(() => ({}));
            throw new Error(payload.error || 'Could not update task status.');
        }
        return await res.json();
    }

    // Drag & Drop for Kanban cards
    document.querySelectorAll('.task-card[draggable="true"]').forEach(card => {
        card.addEventListener('dragstart', e => {
            draggedCard = card;
            card.classList.add('dragging');
            e.dataTransfer.effectAllowed = 'move';
            e.dataTransfer.setData('text/plain', card.dataset.taskId || '');
        });

        card.addEventListener('dragend', () => {
            card.classList.remove('dragging');
            draggedCard = null;
            document.querySelectorAll('.kanban-column').forEach(c => c.classList.remove('drag-over'));
        });
    });

    document.querySelectorAll('.kanban-column').forEach(col => {
        const dropzone = col.querySelector('.kanban-dropzone');
        if (!dropzone) return;

        col.addEventListener('dragover', e => {
            e.preventDefault();
            col.classList.add('drag-over');
        });

        col.addEventListener('dragleave', e => {
            if (!col.contains(e.relatedTarget)) {
                col.classList.remove('drag-over');
            }
        });

        col.addEventListener('drop', async e => {
            e.preventDefault();
            col.classList.remove('drag-over');
            if (!draggedCard) return;

            const newStatus = col.dataset.status;
            const oldStatus = draggedCard.dataset.status;
            if (!newStatus || newStatus === oldStatus) return;

            const cardRef = draggedCard;
            const originalParent = cardRef.parentElement;
            dropzone.prepend(cardRef);
            cardRef.dataset.status = newStatus;
            updateColumnCounts();

            try {
                await patchTaskStatus(cardRef.dataset.taskId, newStatus);
                window.showToast(`Task moved to ${col.dataset.label}`, 'success');
                if (newStatus === 'Completed' && window.taskflowConfetti) {
                    window.taskflowConfetti();
                }
            } catch (err) {
                originalParent.prepend(cardRef);
                cardRef.dataset.status = oldStatus;
                updateColumnCounts();
                window.showToast(err.message, 'error');
            }
        });
    });

    // Quick status dropdown in List View
    document.querySelectorAll('.js-quick-status').forEach(select => {
        select.addEventListener('change', async () => {
            const taskId = select.dataset.taskId;
            const newStatus = select.value;
            const prev = select.dataset.currentStatus;
            try {
                await patchTaskStatus(taskId, newStatus);
                select.dataset.currentStatus = newStatus;
                window.showToast('Task status updated via Stored Procedure!', 'success');
                if (newStatus === 'Completed' && window.taskflowConfetti) {
                    window.taskflowConfetti();
                }
            } catch (err) {
                select.value = prev;
                window.showToast(err.message, 'error');
            }
        });
    });

    // Delete confirmation modal wiring
    const deleteModalEl = document.getElementById('deleteTaskModal');
    if (deleteModalEl) {
        deleteModalEl.addEventListener('show.bs.modal', event => {
            const btn = event.relatedTarget;
            if (!btn) return;
            const taskId = btn.getAttribute('data-task-id');
            const taskTitle = btn.getAttribute('data-task-title');
            deleteModalEl.querySelector('#deleteTaskTitle').textContent = taskTitle;
            deleteModalEl.querySelector('#deleteTaskForm').setAttribute('action', `/Tasks/Delete/${taskId}`);
        });
    }
})();
