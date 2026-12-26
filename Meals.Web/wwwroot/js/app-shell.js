(() => {
    const toggle = document.querySelector('.sidebar-toggle');
    const sidebar = document.getElementById('app-sidebar');
    const close = () => {
        document.body.classList.remove('navigation-open');
        toggle?.setAttribute('aria-expanded', 'false');
        if (sidebar) sidebar.inert = window.innerWidth < 992;
    };
    if (sidebar) sidebar.inert = window.innerWidth < 992;
    toggle?.addEventListener('click', () => {
        const open = !document.body.classList.contains('navigation-open');
        document.body.classList.toggle('navigation-open', open);
        toggle.setAttribute('aria-expanded', String(open));
        if (sidebar) sidebar.inert = !open && window.innerWidth < 992;
        if (open) sidebar?.querySelector('a')?.focus();
    });
    document.querySelector('[data-sidebar-close]')?.addEventListener('click', close);
    document.addEventListener('keydown', event => {
        if (event.key === 'Escape' && document.body.classList.contains('navigation-open')) { close(); toggle?.focus(); }
        if (event.key === 'Tab' && document.body.classList.contains('navigation-open')) {
            const items = sidebar?.querySelectorAll('a[href], button:not([disabled])');
            if (!items?.length) return;
            const first = items[0], last = items[items.length - 1];
            if (event.shiftKey && document.activeElement === first) { event.preventDefault(); last.focus(); }
            else if (!event.shiftKey && document.activeElement === last) { event.preventDefault(); first.focus(); }
        }
    });
    window.addEventListener('resize', close);
    document.querySelectorAll('.sidebar-link.is-active').forEach(link => link.setAttribute('aria-current', 'page'));
    // Keep every source table scrollable on narrow screens without changing its actions.
    document.querySelectorAll('table').forEach(table => {
        if (table.parentElement?.classList.contains('table-responsive')) return;
        const wrapper = document.createElement('div');
        wrapper.className = 'table-responsive';
        table.parentNode.insertBefore(wrapper, table); wrapper.appendChild(table);
    });
})();
