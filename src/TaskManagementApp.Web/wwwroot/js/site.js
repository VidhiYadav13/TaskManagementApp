(function () {
    // Theme toggle
    const themeBtn = document.getElementById('themeToggleBtn');
    const themeIcon = document.getElementById('themeToggleIcon');

    function syncThemeIcon(theme) {
        if (!themeIcon) return;
        themeIcon.className = theme === 'dark' ? 'bi bi-sun-fill text-warning' : 'bi bi-moon-stars-fill';
    }

    syncThemeIcon(document.documentElement.getAttribute('data-theme') || 'light');

    if (themeBtn) {
        themeBtn.addEventListener('click', () => {
            const current = document.documentElement.getAttribute('data-theme') || 'light';
            const next = current === 'dark' ? 'light' : 'dark';
            document.documentElement.setAttribute('data-theme', next);
            localStorage.setItem('taskflow-theme', next);
            syncThemeIcon(next);
        });
    }

    // Mobile sidebar drawer
    const sidebar = document.getElementById('appSidebar');
    const openBtn = document.getElementById('openSidebarBtn');
    const closeBtn = document.getElementById('closeSidebarBtn');
    if (openBtn && sidebar) openBtn.addEventListener('click', () => sidebar.classList.add('open'));
    if (closeBtn && sidebar) closeBtn.addEventListener('click', () => sidebar.classList.remove('open'));

    // Toast notification helper
    window.showToast = function (message, type = 'success') {
        const container = document.getElementById('toastContainer');
        if (!container) return;

        const toast = document.createElement('div');
        toast.className = `tf-toast toast-${type}`;
        const icon = type === 'error'
            ? '<i class="bi bi-exclamation-circle-fill text-danger fs-5"></i>'
            : '<i class="bi bi-check-circle-fill text-success fs-5"></i>';

        toast.innerHTML = `${icon}<div class="small fw-medium flex-grow-1"></div><button type="button" class="btn-close btn-sm" aria-label="Close"></button>`;
        toast.querySelector('.small').textContent = message;
        toast.querySelector('.btn-close').addEventListener('click', () => toast.remove());
        container.appendChild(toast);

        setTimeout(() => {
            toast.style.opacity = '0';
            toast.style.transform = 'translateX(20px)';
            toast.style.transition = 'all 0.25s ease';
            setTimeout(() => toast.remove(), 260);
        }, 4000);
    };

    // KPI Count-Up Animation
    document.querySelectorAll('[data-countup]').forEach(el => {
        const target = parseFloat(el.getAttribute('data-countup') || '0');
        const isDecimal = el.hasAttribute('data-decimal');
        const suffix = el.getAttribute('data-suffix') || '';
        const duration = 850;
        const start = performance.now();

        function tick(now) {
            const elapsed = Math.min((now - start) / duration, 1);
            const eased = 1 - Math.pow(1 - elapsed, 3);
            const val = target * eased;
            el.textContent = (isDecimal ? val.toFixed(1) : Math.round(val).toString()) + suffix;
            if (elapsed < 1) requestAnimationFrame(tick);
        }
        requestAnimationFrame(tick);
    });

    // Progress Ring Animation
    document.querySelectorAll('.ring-progress[data-percent]').forEach(circle => {
        const pct = parseFloat(circle.getAttribute('data-percent') || '0');
        const r = parseFloat(circle.getAttribute('r') || '48');
        const circumference = 2 * Math.PI * r;
        circle.style.strokeDasharray = `${circumference}`;
        circle.style.strokeDashoffset = `${circumference}`;
        requestAnimationFrame(() => {
            setTimeout(() => {
                circle.style.strokeDashoffset = `${circumference - (pct / 100) * circumference}`;
            }, 120);
        });
    });

    // Confetti Burst on Task Completion
    window.taskflowConfetti = function () {
        const canvas = document.getElementById('confetti-canvas');
        if (!canvas) return;
        const ctx = canvas.getContext('2d');
        canvas.width = window.innerWidth;
        canvas.height = window.innerHeight;

        const colors = ['#6366f1', '#10b981', '#0ea5e9', '#f59e0b', '#ec4899'];
        const particles = Array.from({ length: 60 }, () => ({
            x: canvas.width * (0.35 + Math.random() * 0.3),
            y: canvas.height * 0.35,
            vx: (Math.random() - 0.5) * 12,
            vy: -Math.random() * 10 - 3,
            size: Math.random() * 6 + 4,
            color: colors[Math.floor(Math.random() * colors.length)],
            alpha: 1,
            rot: Math.random() * Math.PI
        }));

        let frame = 0;
        function render() {
            ctx.clearRect(0, 0, canvas.width, canvas.height);
            particles.forEach(p => {
                p.x += p.vx;
                p.y += p.vy;
                p.vy += 0.35;
                p.rot += 0.1;
                p.alpha -= 0.015;
                if (p.alpha <= 0) return;
                ctx.save();
                ctx.globalAlpha = Math.max(p.alpha, 0);
                ctx.translate(p.x, p.y);
                ctx.rotate(p.rot);
                ctx.fillStyle = p.color;
                ctx.fillRect(-p.size / 2, -p.size / 2, p.size, p.size * 0.6);
                ctx.restore();
            });
            frame++;
            if (frame < 75) requestAnimationFrame(render);
            else ctx.clearRect(0, 0, canvas.width, canvas.height);
        }
        requestAnimationFrame(render);
    };

    // Shake invalid forms on submit
    document.querySelectorAll('form[data-validate-shake]').forEach(form => {
        form.addEventListener('submit', () => {
            setTimeout(() => {
                if (form.querySelector('.input-validation-error, .field-validation-error:not(:empty)')) {
                    form.classList.remove('shake-error');
                    void form.offsetWidth;
                    form.classList.add('shake-error');
                }
            }, 20);
        });
    });
})();
