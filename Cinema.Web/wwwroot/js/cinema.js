// Cinema Booking System - Main JavaScript

document.addEventListener('DOMContentLoaded', function () {

    // Active navbar link
    const currentPath = window.location.pathname;
    document.querySelectorAll('.cinema-navbar .nav-link').forEach(link => {
        if (link.getAttribute('href') === currentPath) {
            link.classList.add('active');
            link.style.color = '#fff';
        }
    });

    // Smooth scroll for anchor links
    document.querySelectorAll('a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
            const href = this.getAttribute('href');
            // Bỏ qua nếu href chỉ là "#" (thường dùng cho Dropdown Bootstrap)
            if (href === '#') return;
            const target = document.querySelector(href);
            if (target) {
                e.preventDefault();
                target.scrollIntoView({ behavior: 'smooth' });
            }
        });
    });

    // Navbar scroll effect
    const navbar = document.querySelector('.cinema-navbar');
    if (navbar) {
        window.addEventListener('scroll', function () {
            if (window.scrollY > 60) {
                navbar.style.background = 'rgba(11,11,11,0.99)';
                navbar.style.boxShadow = '0 2px 20px rgba(0,0,0,0.8)';
            } else {
                navbar.style.background = 'rgba(11,11,11,0.95)';
                navbar.style.boxShadow = 'none';
            }
        });
    }

    // Movie card animation on scroll
    const observerOptions = {
        threshold: 0.1,
        rootMargin: '0px 0px -50px 0px'
    };

    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.style.opacity = '1';
                entry.target.style.transform = 'translateY(0)';
                observer.unobserve(entry.target);
            }
        });
    }, observerOptions);

    document.querySelectorAll('.movie-card').forEach((card, index) => {
        card.style.opacity = '0';
        card.style.transform = 'translateY(30px)';
        card.style.transition = `all 0.5s ease ${index * 0.08}s`;
        observer.observe(card);
    });

    // Seat count display
    const seatCheckboxes = document.querySelectorAll('.seat-checkbox');
    if (seatCheckboxes.length > 0) {
        seatCheckboxes.forEach(cb => {
            cb.addEventListener('change', updateSeatCount);
        });
    }

    function updateSeatCount() {
        const selected = document.querySelectorAll('.seat-checkbox:checked').length;
        const el = document.getElementById('seatCount');
        if (el) el.textContent = selected;
    }

    // Auto-hide alerts
    document.querySelectorAll('.alert').forEach(alert => {
        setTimeout(() => {
            alert.style.opacity = '0';
            alert.style.transition = 'opacity 0.5s';
            setTimeout(() => alert.remove(), 500);
        }, 4000);
    });
});
