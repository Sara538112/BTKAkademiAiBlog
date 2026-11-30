/*!
 * error-page-09 - Colorlib. No jQuery, no framework.
 * Behaviours: own-script
 */
/* The page's own script, unchanged: it never needed jQuery. */
(() => {
  'use strict';

  const root = document.querySelector('.cl-error09');
  if (!root) return;
  const face = root.querySelector('[data-face]');
  const reduced = window.matchMedia('(prefers-reduced-motion: reduce)');

  
  const initEyes = () => {
    const pupils = [...root.querySelectorAll('[data-pupil]')];
    if (!pupils.length) return;
    let frame = 0;
    let target = null;

    const look = () => {
      frame = 0;
      if (!target) return;
      pupils.forEach((p) => {
        const eye = p.parentElement.getBoundingClientRect();
        const cx = eye.left + eye.width / 2;
        const cy = eye.top + eye.height / 2;
        const dx = target.x - cx;
        const dy = target.y - cy;
        const max = Math.max(1, eye.width / 2 - p.offsetWidth / 2 - 3);
        const dist = Math.hypot(dx, dy);
        const k = Math.min(max, dist / 6) / (dist || 1);
        p.style.setProperty('--cl-error09-x', `${(dx * k).toFixed(1)}px`);
        p.style.setProperty('--cl-error09-y', `${(dy * k).toFixed(1)}px`);
      });
    };
    const aim = (x, y) => {
      target = { x, y };
      if (!frame) frame = window.requestAnimationFrame(look);
    };

    document.addEventListener('pointermove', (e) => aim(e.clientX, e.clientY), { passive: true });
    document.addEventListener('focusin', (e) => {
      const r = e.target.getBoundingClientRect();
      aim(r.left + r.width / 2, r.top + r.height / 2);
    });
    window.addEventListener('scroll', () => { if (target) aim(target.x, target.y); }, { passive: true });

    
    const blink = () => {
      if (!reduced.matches && face) {
        face.classList.add('is-blink');
        window.setTimeout(() => face.classList.remove('is-blink'), 260);
      }
      window.setTimeout(blink, 2800 + Math.random() * 3200);
    };
    window.setTimeout(blink, 2000);
  };

  
  const initGame = () => {
    const game = root.querySelector('[data-game]');
    if (!game) return;
    const boxes = [...game.querySelectorAll('[data-box]')];
    const status = game.querySelector('[data-status]');
    const triesEl = game.querySelector('[data-tries]');
    const win = game.querySelector('[data-win]');
    const again = game.querySelector('[data-again]');
    const junk = ['a lost sock', 'last year’s CSS', 'a sleepy cat', 'three crumbs', 'a rubber duck', 'an old password', 'a missing semicolon'];
    const icons = {
      junk: '<svg viewBox="0 0 32 32" aria-hidden="true"><path d="M8 9c5-4 11 3 16-1M7 16c6-3 12 3 18-1M9 23c4-3 10 2 14 0" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linecap="round"/></svg>',
      page: '<svg viewBox="0 0 32 32" aria-hidden="true"><path d="M8 4h11l6 6v18H8z" fill="#fff" stroke="currentColor" stroke-width="2.2" stroke-linejoin="round"/><path d="M19 4v6h6M12 17h9M12 22h6" fill="none" stroke="#17140f" stroke-width="2.2" stroke-linecap="round"/></svg>',
    };
    let tries = 3;
    let pageAt = 0;
    let over = false;
    let contents = [];
    let moodTimer = 0;

    const mood = (name, ms) => {
      if (!face) return;
      face.classList.remove('is-sad', 'is-happy');
      if (name) face.classList.add(name);
      window.clearTimeout(moodTimer);
      if (ms) moodTimer = window.setTimeout(() => face.classList.remove(name), ms);
    };

    const shuffle = () => {
      const pool = junk.slice().sort(() => Math.random() - 0.5);
      pageAt = Math.floor(Math.random() * boxes.length);
      contents = boxes.map((_, i) => (i === pageAt ? 'the missing page' : pool.pop()));
    };

    const open = (i) => {
      const box = boxes[i];
      const found = i === pageAt;
      box.classList.add('is-open');
      if (found) box.classList.add('is-found');
      box.setAttribute('aria-disabled', 'true');
      box.setAttribute('aria-label', `Box ${i + 1}: ${contents[i]}`);
      const inside = box.querySelector('[data-inside]');
      inside.innerHTML = found ? icons.page : icons.junk;
      const label = document.createElement('span');
      label.textContent = found ? '404.html' : contents[i];
      inside.append(label);
    };

    const finish = (msg) => {
      over = true;
      status.textContent = msg;
      win.hidden = false;
      boxes.forEach((b) => b.setAttribute('aria-disabled', 'true'));
    };

    const reset = () => {
      tries = 3;
      over = false;
      shuffle();
      boxes.forEach((b, i) => {
        b.classList.remove('is-open', 'is-found');
        b.removeAttribute('aria-disabled');
        b.setAttribute('aria-label', `Look under box ${i + 1}`);
        b.querySelector('[data-inside]').textContent = '';
      });
      triesEl.textContent = String(tries);
      win.hidden = true;
      mood('');
      status.textContent = 'New game. The page has moved to a different box.';
    };

    boxes.forEach((box, i) => {
      box.addEventListener('click', () => {
        if (over || box.getAttribute('aria-disabled') === 'true') return;
        open(i);
        if (i === pageAt) {
          mood('is-happy');
          finish(`You found it! Page 404 was hiding under box ${i + 1}.`);
          return;
        }
        tries -= 1;
        triesEl.textContent = String(tries);
        if (tries > 0) {
          mood('is-sad', 900);
          status.textContent = `Nope, box ${i + 1} had ${contents[i]}. ${tries} ${tries === 1 ? 'try' : 'tries'} left.`;
          return;
        }
        open(pageAt);
        mood('is-happy');
        finish(`Out of tries. It was under box ${pageAt + 1} all along, sneaky thing.`);
      });
    });

    if (again) again.addEventListener('click', () => { reset(); boxes[0].focus(); });
    shuffle();
  };

  initEyes();
  initGame();
})();

