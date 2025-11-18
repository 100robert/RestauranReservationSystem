// validacion.js - utilidades de validación y UI con Bootstrap5
(function(){
 const EmailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
 const TelRegex = /^\+?\d{7,15}$/;
 const OPEN_TIME = '12:00';
 const CLOSE_TIME = '23:00';

 function toDate(val){
 if (!val) return null;
 const d = new Date(val);
 return isNaN(d.getTime()) ? null : d;
 }
 function toTodayYMD(){
 const d = new Date();
 const y = d.getFullYear();
 const m = String(d.getMonth()+1).padStart(2,'0');
 const day = String(d.getDate()).padStart(2,'0');
 return `${y}-${m}-${day}`;
 }
 function toMinutes(hhmm){
 if (!hhmm) return NaN;
 const [h,m] = hhmm.split(':').map(Number);
 return h*60 + (m||0);
 }

 //1. ValidarEmail
 function ValidarEmail(email){
 return EmailRegex.test(String(email||'').trim());
 }

 //2. ValidarTelefono
 function ValidarTelefono(telefono){
 return TelRegex.test(String(telefono||'').trim());
 }

 //3. ValidarFecha: >= hoy y <=60 días
 function ValidarFecha(fecha){
 if (!fecha) return false;
 const f = toDate(fecha);
 if (!f) return false;
 const today = new Date();
 today.setHours(0,0,0,0);
 const max = new Date();
 max.setHours(0,0,0,0);
 max.setDate(max.getDate()+60);
 return f >= today && f <= max;
 }

 //4. ValidarHora: dentro12:00 -23:00 y no pasado si es hoy
 function ValidarHora(hora, fecha){
 const mins = toMinutes(hora);
 if (isNaN(mins)) return false;
 const min = toMinutes(OPEN_TIME);
 const max = toMinutes(CLOSE_TIME);
 if (mins < min || mins > max) return false;
 const hoyYmd = toTodayYMD();
 if (fecha && String(fecha) === hoyYmd){
 const now = new Date();
 const nowMins = now.getHours()*60 + now.getMinutes();
 if (mins < nowMins) return false;
 }
 return true;
 }

 //5. ValidarPersonas
 function ValidarPersonas(personas){
 const n = Number(personas);
 return Number.isFinite(n) && n >=1 && n <=20;
 }

 // helpers feedback
 function ensureSibling(el, cls){
 let fb = el.parentElement?.querySelector(`.${cls}`);
 if (!fb){
 fb = document.createElement('div');
 fb.className = cls;
 if (el.nextSibling) el.parentElement.insertBefore(fb, el.nextSibling);
 else el.parentElement.appendChild(fb);
 }
 return fb;
 }

 //6. MostrarErrorCampo
 function MostrarErrorCampo(campo, mensaje){
 const el = campo instanceof HTMLElement ? campo : document.querySelector(campo);
 if (!el) return;
 el.classList.remove('is-valid');
 el.classList.add('is-invalid');
 const fb = ensureSibling(el, 'invalid-feedback');
 fb.textContent = mensaje || 'Valor inválido';
 fb.style.display = 'block';
 const ok = el.parentElement?.querySelector('.valid-feedback');
 if (ok) ok.style.display = 'none';
 }

 //7. MostrarExitoCampo
 function MostrarExitoCampo(campo){
 const el = campo instanceof HTMLElement ? campo : document.querySelector(campo);
 if (!el) return;
 el.classList.remove('is-invalid');
 el.classList.add('is-valid');
 const ok = ensureSibling(el, 'valid-feedback');
 ok.textContent = '?';
 ok.style.display = 'block';
 const inv = el.parentElement?.querySelector('.invalid-feedback');
 if (inv) inv.style.display = 'none';
 }

 //8. BuscarMesasDisponibles
 async function BuscarMesasDisponibles(fecha, hora, personas, options){
 const opt = Object.assign({ containerSelector: '#mesasContainer', selectSelector: null, spinnerSelector: '#spBuscar' }, options||{});
 const spinner = document.querySelector(opt.spinnerSelector);
 if (spinner) spinner.classList.remove('d-none');
 try{
 const resp = await fetch('/Reservas/Disponibilidad', {
 method: 'POST',
 headers: { 'Content-Type': 'application/json' },
 body: JSON.stringify({ fecha, hora, personas })
 });
 const data = await resp.json();
 // Fill select if provided
 if (opt.selectSelector){
 const sel = document.querySelector(opt.selectSelector);
 if (sel){
 sel.innerHTML = '';
 (data?.mesas||[]).forEach(m => {
 const optEl = document.createElement('option');
 optEl.value = m.id||m.Id;
 optEl.textContent = `Mesa ${m.numero||m.Numero} - ${(m.zona||m.Zona)||''} (cap ${m.capacidad||m.Capacidad})`;
 sel.appendChild(optEl);
 });
 }
 }
 // Fill grid/container
 const cont = document.querySelector(opt.containerSelector);
 if (cont){
 cont.innerHTML = '';
 const mesas = data?.mesas || [];
 if (!mesas.length){
 cont.innerHTML = '<div class="alert alert-warning">No hay mesas disponibles para esa fecha/hora.</div>';
 } else {
 const row = document.createElement('div');
 row.className = 'row g-3';
 mesas.forEach(m => {
 const col = document.createElement('div');
 col.className = 'col-12 col-md-6 col-xl-4';
 col.innerHTML = `
 <div class="card mesa-card h-100" data-id="${m.id||m.Id}" data-numero="${m.numero||m.Numero}" data-zona="${m.zona||m.Zona}" data-capacidad="${m.capacidad||m.Capacidad}">
 <div class="card-body d-flex align-items-center justify-content-between">
 <div>
 <div class="fw-bold">Mesa ${m.numero||m.Numero}</div>
 <div class="text-muted small">${m.zona||m.Zona} • Cap: ${m.capacidad||m.Capacidad}</div>
 </div>
 <button type="button" class="btn btn-success btn-sm seleccionar"><i class="fas fa-check"></i></button>
 </div>
 </div>`;
 row.appendChild(col);
 });
 cont.appendChild(row);
 cont.querySelectorAll('.seleccionar').forEach(btn => btn.addEventListener('click', e => {
 const card = e.target.closest('.mesa-card');
 const detail = {
 id: card.dataset.id,
 numero: card.dataset.numero,
 zona: card.dataset.zona,
 capacidad: card.dataset.capacidad
 };
 cont.dispatchEvent(new CustomEvent('mesa-seleccionada', { detail }));
 }));
 }
 }
 return data;
 } finally {
 if (spinner) spinner.classList.add('d-none');
 }
 }

 //9. ToggleFiltros
 function ToggleFiltros(id){
 const el = document.getElementById(id||'filtrosCollapse');
 if (!el) return;
 const c = bootstrap.Collapse.getOrCreateInstance(el);
 c.toggle();
 }

 //10. ConfirmarAccion
 function ConfirmarAccion(titulo, mensaje, callback){
 let modalEl = document.getElementById('confirmGenericModal');
 if (!modalEl){
 modalEl = document.createElement('div');
 modalEl.className = 'modal fade';
 modalEl.id = 'confirmGenericModal';
 modalEl.tabIndex = -1;
 modalEl.innerHTML = `
 <div class="modal-dialog">
 <div class="modal-content">
 <div class="modal-header">
 <h5 class="modal-title"></h5>
 <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
 </div>
 <div class="modal-body"></div>
 <div class="modal-footer">
 <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cerrar</button>
 <button type="button" class="btn btn-danger" id="confirmGenericBtn">Confirmar</button>
 </div>
 </div>
 </div>`;
 document.body.appendChild(modalEl);
 }
 modalEl.querySelector('.modal-title').textContent = titulo || 'Confirmación';
 modalEl.querySelector('.modal-body').textContent = mensaje || '¿Desea continuar?';
 const btn = modalEl.querySelector('#confirmGenericBtn');
 btn.onclick = () => { try { callback && callback(); } finally { bootstrap.Modal.getOrCreateInstance(modalEl).hide(); } };
 bootstrap.Modal.getOrCreateInstance(modalEl).show();
 }

 // Eventos globales
 document.addEventListener('DOMContentLoaded', () => {
 // Marcar campos con errores previos
 document.querySelectorAll('.input-validation-error').forEach(el => {
 MostrarErrorCampo(el, el.getAttribute('data-valmsg') || 'Campo inválido');
 });

 // keyup en email
 document.querySelectorAll('input[type="email"], .js-email').forEach(inp => {
 inp.addEventListener('keyup', () => {
 if (!inp.value){ inp.classList.remove('is-valid','is-invalid'); return; }
 ValidarEmail(inp.value) ? MostrarExitoCampo(inp) : MostrarErrorCampo(inp, 'Email inválido');
 });
 });

 // change en fecha -> actualizar horas disponibles (best effort)
 document.getElementById('FechaReserva')?.addEventListener('change', async (e) => {
 const fecha = e.target.value;
 const horaEl = document.getElementById('HoraReserva');
 if (!horaEl) return;
 try{
 const resp = await fetch(`/Reservas/HorasDisponibles?fecha=${encodeURIComponent(fecha)}`);
 if (resp.ok){
 const horas = await resp.json(); // ['12:00','12:15',...]
 // si es input time, tomamos la primera disponible
 if (horaEl.tagName === 'SELECT'){
 horaEl.innerHTML = '';
 horas.forEach(h => { const o=document.createElement('option'); o.value=h; o.textContent=h; horaEl.appendChild(o); });
 } else {
 if (horas?.length) horaEl.value = horas[0];
 }
 } else {
 // fallback: set min/max
 horaEl.setAttribute('min', OPEN_TIME);
 horaEl.setAttribute('max', CLOSE_TIME);
 }
 } catch {
 horaEl.setAttribute('min', OPEN_TIME);
 horaEl.setAttribute('max', CLOSE_TIME);
 }
 });

 // click buscar mesas
 document.getElementById('btnBuscar')?.addEventListener('click', async () => {
 const fecha = document.getElementById('FechaReserva')?.value;
 const hora = document.getElementById('HoraReserva')?.value;
 const personas = document.getElementById('NumeroPersonas')?.value;
 await BuscarMesasDisponibles(fecha, hora, personas);
 });

 // change estado (delegado)
 document.addEventListener('click', (e) => {
 const btn = e.target.closest('.js-change-status');
 if (!btn) return;
 const url = btn.dataset.url;
 const title = btn.dataset.title || 'Confirmación';
 const msg = btn.dataset.msg || '¿Desea continuar?';
 ConfirmarAccion(title, msg, async () => {
 const resp = await fetch(url, { method:'POST' });
 if (resp.ok) window.location.reload();
 });
 });
 });

 // export
 window.Validacion = {
 ValidarEmail,
 ValidarTelefono,
 ValidarFecha,
 ValidarHora,
 ValidarPersonas,
 MostrarErrorCampo,
 MostrarExitoCampo,
 BuscarMesasDisponibles,
 ToggleFiltros,
 ConfirmarAccion
 };
})();
