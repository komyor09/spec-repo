// Safar Travel — небольшие улучшения интерфейса без зависимостей.
(function () {
  'use strict';

  // Если фото тура не загрузилось — показываем градиентную заглушку.
  document.querySelectorAll('img[data-fallback]').forEach(function (img) {
    var fail = function () { img.closest('[data-media]')?.classList.add('img-fallback'); };
    if (img.complete && img.naturalWidth === 0) fail();
    img.addEventListener('error', fail);
  });

  // Счётчик мест и пересчёт стоимости на странице тура.
  document.querySelectorAll('[data-qty]').forEach(function (box) {
    var input = box.querySelector('input');
    var min = parseInt(input.min || '1', 10);
    var max = parseInt(input.max || '20', 10);
    var price = parseFloat(box.dataset.price || '0');
    var totalEls = document.querySelectorAll('[data-total]');
    var seatsEl = document.querySelector('[data-seats-label]');
    var fmt = new Intl.NumberFormat('ru-RU', { maximumFractionDigits: 0 });

    var update = function () {
      var value = Math.min(max, Math.max(min, parseInt(input.value || '1', 10) || min));
      input.value = value;
      totalEls.forEach(function (el) { el.textContent = '$' + fmt.format(price * value); });
      if (seatsEl) seatsEl.textContent = '$' + fmt.format(price) + ' × ' + value;
    };

    box.querySelectorAll('button[data-step]').forEach(function (btn) {
      btn.addEventListener('click', function () {
        input.value = (parseInt(input.value || '1', 10) || 1) + parseInt(btn.dataset.step, 10);
        update();
      });
    });
    input.addEventListener('change', update);
    update();
  });

  // Подтверждение опасных действий (отмена брони, снятие тура с продажи).
  document.querySelectorAll('form[data-confirm]').forEach(function (form) {
    form.addEventListener('submit', function (e) {
      if (!window.confirm(form.dataset.confirm)) e.preventDefault();
    });
  });

  // Автоотправка фильтров при изменении сортировки.
  document.querySelectorAll('[data-autosubmit]').forEach(function (el) {
    el.addEventListener('change', function () { el.form && el.form.submit(); });
  });

  // Быстрый вход демо-учётками на странице входа.
  document.querySelectorAll('[data-demo-login]').forEach(function (btn) {
    btn.addEventListener('click', function () {
      var form = btn.closest('form') || document.querySelector('form[data-login]');
      form.querySelector('[name="Input.Email"]').value = btn.dataset.email;
      form.querySelector('[name="Input.Password"]').value = btn.dataset.password;
      form.requestSubmit ? form.requestSubmit() : form.submit();
    });
  });

  // Галерея тура: просмотр фото во весь экран, стрелки и Esc на клавиатуре.
  document.querySelectorAll('[data-gallery]').forEach(function (gallery) {
    var box = document.querySelector('[data-lightbox]');
    if (!box) return;
    var items = Array.prototype.slice.call(gallery.querySelectorAll('[data-src]'));
    var img = box.querySelector('img');
    var caption = box.querySelector('[data-caption]');
    var credit = box.querySelector('[data-credit]');
    var current = 0;
    var lastFocus = null;

    var show = function (index) {
      current = (index + items.length) % items.length;
      var item = items[current];
      img.src = item.dataset.src;
      img.alt = item.dataset.caption || '';
      caption.textContent = item.dataset.caption || '';
      credit.textContent = item.dataset.credit ? 'Фото: ' + item.dataset.credit : '';
    };
    var open = function (index) {
      lastFocus = document.activeElement;
      show(index);
      box.hidden = false;
      document.body.classList.add('lightbox-open');
      box.querySelector('[data-close]').focus();
    };
    var close = function () {
      box.hidden = true;
      document.body.classList.remove('lightbox-open');
      if (lastFocus) lastFocus.focus();
    };

    items.forEach(function (item, i) { item.addEventListener('click', function () { open(i); }); });
    box.querySelector('[data-close]').addEventListener('click', close);
    box.querySelectorAll('[data-step]').forEach(function (btn) {
      btn.addEventListener('click', function () { show(current + parseInt(btn.dataset.step, 10)); });
    });
    box.addEventListener('click', function (e) { if (e.target === box) close(); });
    document.addEventListener('keydown', function (e) {
      if (box.hidden) return;
      if (e.key === 'Escape') close();
      else if (e.key === 'ArrowLeft') show(current - 1);
      else if (e.key === 'ArrowRight') show(current + 1);
    });
  });

  // Мягкое появление карточек при прокрутке.
  if ('IntersectionObserver' in window) {
    var observer = new IntersectionObserver(function (entries) {
      entries.forEach(function (entry) {
        if (entry.isIntersecting) {
          var el = entry.target;
          el.classList.add('is-visible');
          observer.unobserve(el);
          // Снимаем классы после анимации, чтобы не мешать hover-эффектам карточек.
          setTimeout(function () { el.classList.remove('reveal', 'is-visible'); }, 700);
        }
      });
    }, { rootMargin: '0px 0px -40px 0px' });
    document.querySelectorAll('.tour-card, .dest-card, .feature, .content-card').forEach(function (el) {
      el.classList.add('reveal');
      observer.observe(el);
    });
  }

  // Имя выбранного файла в зоне загрузки.
  document.querySelectorAll('[data-file-input]').forEach(function (input) {
    input.addEventListener('change', function () {
      var label = document.querySelector(input.dataset.fileInput);
      if (label && input.files.length) label.textContent = input.files[0].name;
    });
  });
})();
