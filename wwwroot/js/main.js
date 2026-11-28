// Give-AID — main.js

document.addEventListener('DOMContentLoaded', () => {

  // ── Mobile Nav ─────────────────────────────────
  const toggle = document.querySelector('.nav-toggle');
  const navMenu = document.querySelector('.nav-menu');
  const navActions = document.querySelector('.nav-actions');
  if (toggle) {
    toggle.addEventListener('click', () => {
      navMenu?.classList.toggle('open');
      navActions?.classList.toggle('open');
    });
  }

  // ── Active nav link ─────────────────────────────
  const path = window.location.pathname.toLowerCase();
  document.querySelectorAll('.nav-link').forEach(link => {
    const href = link.getAttribute('href')?.toLowerCase() || '';
    if (href !== '/' && path.includes(href.replace('.html', ''))) {
      link.classList.add('active');
    } else if (href === '/' && (path === '/' || path === '/home/index')) {
      link.classList.add('active');
    }
  });

  // ── Counter Animation ───────────────────────────
  const counters = document.querySelectorAll('.counter');
  const observer = new IntersectionObserver((entries) => {
    entries.forEach(entry => {
      if (entry.isIntersecting) {
        animateCounter(entry.target);
        observer.unobserve(entry.target);
      }
    });
  }, { threshold: 0.4 });
  counters.forEach(c => observer.observe(c));

  function animateCounter(el) {
    const target = parseInt(el.dataset.target || el.textContent.replace(/\D/g, ''), 10);
    const suffix = el.dataset.suffix || '';
    const prefix = el.dataset.prefix || '';
    let current = 0;
    const step = Math.ceil(target / 70);
    const timer = setInterval(() => {
      current += step;
      if (current >= target) { current = target; clearInterval(timer); }
      el.textContent = prefix + current.toLocaleString() + suffix;
    }, 20);
  }

  // ── Progress Bars ───────────────────────────────
  const bars = document.querySelectorAll('.cause-progress-bar');
  const barObserver = new IntersectionObserver((entries) => {
    entries.forEach(entry => {
      if (entry.isIntersecting) {
        const bar = entry.target;
        bar.style.width = bar.dataset.width + '%';
        barObserver.unobserve(bar);
      }
    });
  }, { threshold: 0.3 });
  bars.forEach(b => { b.style.width = '0'; barObserver.observe(b); });

  // ── Donation Amount Selector ─────────────────────
  document.querySelectorAll('.amount-btn').forEach(btn => {
    btn.addEventListener('click', () => {
      document.querySelectorAll('.amount-btn').forEach(b => b.classList.remove('selected'));
      btn.classList.add('selected');
      const amountInput = document.getElementById('Amount');
      if (amountInput && btn.dataset.amount) {
        amountInput.value = btn.dataset.amount;
      }
    });
  });

  // ── Donation Type Selector ───────────────────────
  document.querySelectorAll('.type-btn').forEach(btn => {
    btn.addEventListener('click', () => {
      document.querySelectorAll('.type-btn').forEach(b => b.classList.remove('active'));
      btn.classList.add('active');
      const inp = document.getElementById('DonationType');
      if (inp) inp.value = btn.dataset.type;
    });
  });

  // ── Dashboard Tab Switcher ───────────────────────
  document.querySelectorAll('.dash-nav-link[data-panel]').forEach(link => {
    link.addEventListener('click', (e) => {
      e.preventDefault();
      document.querySelectorAll('.dash-nav-link').forEach(l => l.classList.remove('active'));
      document.querySelectorAll('.dash-panel').forEach(p => p.classList.remove('active'));
      link.classList.add('active');
      const panel = document.getElementById(link.dataset.panel);
      if (panel) panel.classList.add('active');
    });
  });
  // Activate first panel
  const firstPanel = document.querySelector('.dash-nav-link[data-panel]');
  if (firstPanel) firstPanel.click();

  // ── FAQ Accordion ───────────────────────────────
  document.querySelectorAll('.faq-question').forEach(q => {
    q.addEventListener('click', () => {
      const answer = q.nextElementSibling;
      const icon = q.querySelector('.icon');
      const isOpen = answer.classList.contains('open');
      document.querySelectorAll('.faq-answer.open').forEach(a => a.classList.remove('open'));
      document.querySelectorAll('.faq-question .icon').forEach(i => i.textContent = '+');
      if (!isOpen) {
        answer.classList.add('open');
        if (icon) icon.textContent = '−';
      }
    });
  });

  // ── Invite Modal ─────────────────────────────────
  const inviteBtn  = document.getElementById('inviteBtn');
  const inviteModal = document.getElementById('inviteModal');
  if (inviteBtn && inviteModal) {
    inviteBtn.addEventListener('click', () => inviteModal.classList.add('active'));
    document.getElementById('closeInvite')?.addEventListener('click', () => inviteModal.classList.remove('active'));
    inviteModal.addEventListener('click', e => { if (e.target === inviteModal) inviteModal.classList.remove('active'); });
  }

  // ── Invite Form Submit ───────────────────────────
  const inviteForm = document.getElementById('inviteForm');
  if (inviteForm) {
    inviteForm.addEventListener('submit', async (e) => {
      e.preventDefault();
      const email = document.getElementById('friendEmail').value;
      const btn = inviteForm.querySelector('button[type=submit]');
      btn.textContent = 'Sending…'; btn.disabled = true;
      try {
        const res = await fetch('/Home/InviteFriend', {
          method: 'POST',
          headers: { 'Content-Type': 'application/x-www-form-urlencoded', 'RequestVerificationToken': document.querySelector('[name=__RequestVerificationToken]')?.value || '' },
          body: `friendEmail=${encodeURIComponent(email)}`
        });
        const data = await res.json();
        document.getElementById('inviteResult').textContent = data.message;
        if (data.success) inviteForm.reset();
      } catch {
        document.getElementById('inviteResult').textContent = 'Failed to send. Try again.';
      }
      btn.textContent = 'Send Invitation'; btn.disabled = false;
    });
  }

  // ── Gallery Filter ───────────────────────────────
  document.querySelectorAll('.filter-btn').forEach(btn => {
    btn.addEventListener('click', () => {
      document.querySelectorAll('.filter-btn').forEach(b => b.classList.remove('active'));
      btn.classList.add('active');
      const cat = btn.dataset.cat;
      document.querySelectorAll('.gallery-item').forEach(item => {
        item.style.display = (cat === 'all' || item.dataset.cat === cat) ? '' : 'none';
      });
    });
  });

  // ── Contact Form ─────────────────────────────────
  const contactForm = document.querySelector('.contact-form');
  if (contactForm) {
    contactForm.addEventListener('submit', () => {
      const btn = contactForm.querySelector('[type=submit]');
      if (btn) { btn.textContent = 'Sending…'; btn.disabled = true; }
    });
  }

  // ── Globe Canvas (decorative) ────────────────────
  const canvas = document.getElementById('globe-canvas');
  if (canvas) {
    const ctx = canvas.getContext('2d');
    let w = canvas.width = canvas.offsetWidth;
    let h = canvas.height = canvas.offsetHeight;
    let angle = 0;

    const dots = [];
    for (let i = 0; i < 120; i++) {
      const lat = (Math.random() - .5) * Math.PI;
      const lon = Math.random() * Math.PI * 2;
      const r   = Math.min(w, h) / 2 - 10;
      dots.push({ lat, lon, r });
    }

    function drawGlobe() {
      ctx.clearRect(0, 0, w, h);
      const cx = w / 2, cy = h / 2;
      const radius = Math.min(w, h) / 2 - 10;

      // Globe circle
      ctx.beginPath();
      ctx.arc(cx, cy, radius, 0, Math.PI * 2);
      ctx.strokeStyle = 'rgba(249,115,22,.35)';
      ctx.lineWidth = 1.5;
      ctx.stroke();

      // Latitude lines
      for (let i = -60; i <= 60; i += 30) {
        const y = cy + (i / 90) * radius;
        const r = Math.sqrt(Math.max(0, radius * radius - (y - cy) * (y - cy)));
        ctx.beginPath();
        ctx.arc(cx, y, r, 0, Math.PI * 2);
        ctx.strokeStyle = 'rgba(255,255,255,.07)';
        ctx.lineWidth = .8;
        ctx.stroke();
      }

      // Longitude lines
      for (let i = 0; i < 180; i += 30) {
        const a = ((i + angle) * Math.PI) / 180;
        ctx.beginPath();
        ctx.ellipse(cx, cy, Math.abs(Math.cos(a)) * radius, radius, 0, 0, Math.PI * 2);
        ctx.strokeStyle = 'rgba(255,255,255,.07)';
        ctx.lineWidth = .8;
        ctx.stroke();
      }

      // Dots
      dots.forEach(d => {
        const lon2 = d.lon + angle * Math.PI / 180;
        const x = cx + radius * Math.cos(d.lat) * Math.sin(lon2);
        const y = cy + radius * Math.sin(d.lat);
        const z = Math.cos(d.lat) * Math.cos(lon2);
        if (z < 0) return;
        ctx.beginPath();
        ctx.arc(x, y, 2, 0, Math.PI * 2);
        ctx.fillStyle = `rgba(249,115,22,${z * .7 + .15})`;
        ctx.fill();
      });

      angle += .2;
      requestAnimationFrame(drawGlobe);
    }
    drawGlobe();
  }
});
