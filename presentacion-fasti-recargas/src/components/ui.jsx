import React, { useEffect, useRef, useState } from 'react';
import { motion, useInView, useMotionValue, useSpring, AnimatePresence } from 'framer-motion';
import { ORIGEN } from '../data/mock.js';

/* ── Formateo ──────────────────────────────────────────────────────────────── */

export const fmtMoneda = (n) =>
  '$' + Math.round(n).toLocaleString('es-MX');
export const fmtEntero = (n) => Math.round(n).toLocaleString('es-MX');
export const fmtPct = (n, d = 1) =>
  n.toLocaleString('es-MX', { minimumFractionDigits: d, maximumFractionDigits: d }) + '%';

/* ── Etiqueta de procedencia del dato ──────────────────────────────────────── */

const TONOS = {
  green: 'bg-fasti-greenSoft text-fasti-greenInk ring-fasti-green/30',
  yellow: 'bg-fasti-yellowSoft text-[#8A5A00] ring-fasti-yellow/50',
  neutral: 'bg-[#F1F4EF] text-ink-soft ring-ink-line',
  red: 'bg-fasti-redSoft text-[#C22A10] ring-fasti-red/30',
};

export function SourceTag({ origen = 'demo', label, className = '', size = 'sm' }) {
  const meta = ORIGEN[origen] ?? ORIGEN.demo;
  const text = label ?? meta.label;
  return (
    <span
      title={meta.help}
      className={`inline-flex shrink-0 items-center gap-1.5 rounded-pill ring-1 ${TONOS[meta.tone]} ${
        size === 'xs' ? 'px-2 py-0.5 text-[10px]' : 'px-2.5 py-1 text-[11px]'
      } font-semibold uppercase tracking-[0.06em] ${className}`}
    >
      <span aria-hidden className="text-[8px] leading-none opacity-70">
        ●
      </span>
      {text}
    </span>
  );
}

/* ── Tipografía de diapositiva ─────────────────────────────────────────────── */

export function Kicker({ children, className = '' }) {
  return (
    <div
      className={`text-[11px] font-bold uppercase tracking-[0.22em] text-fasti-greenDeep ${className}`}
    >
      {children}
    </div>
  );
}

export function SlideTitle({ children, className = '', as: Tag = 'h2' }) {
  return (
    <Tag
      className={`text-[clamp(1.75rem,3.1vw,2.9rem)] font-extrabold leading-[1.06] tracking-[-0.02em] text-ink ${className}`}
    >
      {children}
    </Tag>
  );
}

export function Lead({ children, className = '' }) {
  return (
    <p className={`max-w-[62ch] text-[clamp(0.9rem,1.15vw,1.05rem)] leading-relaxed text-ink-soft ${className}`}>
      {children}
    </p>
  );
}

/* ── Contenedores ──────────────────────────────────────────────────────────── */

export function Card({ children, className = '', accent, as: Tag = 'div', ...rest }) {
  const border =
    accent === 'green'
      ? 'border-fasti-green/35'
      : accent === 'yellow'
        ? 'border-fasti-yellow/60'
        : accent === 'red'
          ? 'border-fasti-red/40'
          : 'border-ink-line';
  return (
    <Tag
      className={`rounded-card border ${border} bg-white shadow-card ${className}`}
      {...rest}
    >
      {children}
    </Tag>
  );
}

/* ── Aparición progresiva ──────────────────────────────────────────────────── */

export function Reveal({ children, delay = 0, y = 14, className = '' }) {
  return (
    <motion.div
      initial={{ opacity: 0, y }}
      animate={{ opacity: 1, y: 0 }}
      transition={{ duration: 0.5, delay, ease: [0.16, 1, 0.3, 1] }}
      className={className}
    >
      {children}
    </motion.div>
  );
}

/* ── Contador animado ──────────────────────────────────────────────────────── */

export function Counter({ value, decimals = 0, prefix = '', suffix = '', duration = 1.4, className = '' }) {
  const ref = useRef(null);
  const inView = useInView(ref, { once: true, margin: '-40px' });
  const mv = useMotionValue(0);
  const spring = useSpring(mv, { duration: duration * 1000, bounce: 0 });
  const [shown, setShown] = useState(0);

  useEffect(() => {
    if (inView) mv.set(value);
  }, [inView, value, mv]);

  useEffect(() => spring.on('change', (v) => setShown(v)), [spring]);

  return (
    <span ref={ref} className={`tnum ${className}`}>
      {prefix}
      {shown.toLocaleString('es-MX', {
        minimumFractionDigits: decimals,
        maximumFractionDigits: decimals,
      })}
      {suffix}
    </span>
  );
}

/* ── Tarjeta KPI ───────────────────────────────────────────────────────────── */

export function KpiCard({ label, value, decimals = 0, prefix = '', suffix = '', origen, nota, accent, className = '' }) {
  return (
    <Card accent={accent} className={`relative flex flex-col justify-between p-5 ${className}`}>
      <div className="flex items-start justify-between gap-3">
        <div className="text-[11px] font-bold uppercase tracking-[0.12em] text-ink-muted">{label}</div>
        {origen && <SourceTag origen={origen} size="xs" />}
      </div>
      <div className="mt-3 text-[clamp(1.6rem,2.7vw,2.5rem)] font-extrabold leading-none tracking-[-0.02em] text-ink">
        <Counter value={value} decimals={decimals} prefix={prefix} suffix={suffix} />
      </div>
      {nota && <div className="mt-2 text-[11px] leading-snug text-ink-muted">{nota}</div>}
    </Card>
  );
}

/* ── Tooltip accesible al pasar el cursor ──────────────────────────────────── */

export function InfoDot({ children, className = '' }) {
  const [open, setOpen] = useState(false);
  return (
    <span className={`relative inline-flex ${className}`}>
      <button
        type="button"
        aria-label="Más información"
        onMouseEnter={() => setOpen(true)}
        onMouseLeave={() => setOpen(false)}
        onFocus={() => setOpen(true)}
        onBlur={() => setOpen(false)}
        onClick={() => setOpen((v) => !v)}
        className="grid h-[18px] w-[18px] place-items-center rounded-full border border-ink-line bg-white text-[10px] font-bold text-ink-muted transition hover:border-fasti-green hover:text-fasti-greenDeep"
      >
        i
      </button>
      <AnimatePresence>
        {open && (
          <motion.span
            initial={{ opacity: 0, y: 4, scale: 0.97 }}
            animate={{ opacity: 1, y: 0, scale: 1 }}
            exit={{ opacity: 0, y: 4, scale: 0.97 }}
            transition={{ duration: 0.15 }}
            role="tooltip"
            className="absolute bottom-full left-1/2 z-50 mb-2 w-64 -translate-x-1/2 rounded-xl bg-ink px-3 py-2 text-[11px] font-medium leading-snug text-white shadow-lift"
          >
            {children}
          </motion.span>
        )}
      </AnimatePresence>
    </span>
  );
}

/* ── Tooltip para gráficas (Recharts) ──────────────────────────────────────── */

export function ChartTooltip({ active, payload, label, formatter, titulo }) {
  if (!active || !payload?.length) return null;
  return (
    <div className="rounded-xl border border-ink-line bg-white/97 px-3 py-2 shadow-lift backdrop-blur">
      <div className="mb-1 text-[11px] font-bold uppercase tracking-[0.1em] text-ink-muted">
        {titulo ?? label}
      </div>
      {payload.map((p) => (
        <div key={p.dataKey ?? p.name} className="flex items-center gap-2 text-[12px] text-ink">
          <span
            aria-hidden
            className="h-2.5 w-2.5 shrink-0 rounded-[3px] ring-2 ring-white"
            style={{ background: p.color ?? p.fill }}
          />
          <span className="font-medium">{p.name}</span>
          <span className="tnum ml-auto font-bold">
            {formatter ? formatter(p.value, p) : p.value}
          </span>
        </div>
      ))}
    </div>
  );
}

/* ── Leyenda de gráfica (siempre presente con 2+ series) ───────────────────── */

export function Legend({ items, className = '', activo, onHover }) {
  return (
    <ul className={`flex flex-wrap items-center gap-x-5 gap-y-2 ${className}`}>
      {items.map((it) => {
        const dim = activo && activo !== it.id;
        return (
          <li
            key={it.id}
            onMouseEnter={() => onHover?.(it.id)}
            onMouseLeave={() => onHover?.(null)}
            className={`flex items-center gap-2 text-[12px] font-medium transition-opacity ${
              dim ? 'opacity-35' : 'opacity-100'
            } ${onHover ? 'cursor-default' : ''}`}
          >
            <span
              aria-hidden
              className="h-2.5 w-2.5 shrink-0 rounded-[3px] ring-2 ring-white"
              style={{ background: it.color }}
            />
            <span className="text-ink-soft">{it.label}</span>
            {it.valor != null && <span className="tnum font-bold text-ink">{it.valor}</span>}
          </li>
        );
      })}
    </ul>
  );
}

/* ── Nota al pie / fuente ──────────────────────────────────────────────────── */

export function FootNote({ children, className = '' }) {
  return (
    <p className={`text-[11px] leading-snug text-ink-muted ${className}`}>{children}</p>
  );
}

/* ── Aviso destacado (metodológico, no alarmista) ──────────────────────────── */

export function Aviso({ children, tono = 'yellow', titulo, className = '' }) {
  const styles =
    tono === 'red'
      ? 'border-fasti-red/35 bg-fasti-redSoft/60'
      : tono === 'green'
        ? 'border-fasti-green/35 bg-fasti-greenMist'
        : 'border-fasti-yellow/60 bg-fasti-yellowSoft/70';
  return (
    <div className={`rounded-card border ${styles} p-4 ${className}`}>
      {titulo && (
        <div className="mb-1 flex items-center gap-2 text-[11px] font-bold uppercase tracking-[0.12em] text-ink">
          <span aria-hidden>▲</span>
          {titulo}
        </div>
      )}
      <div className="text-[12.5px] leading-relaxed text-ink-soft">{children}</div>
    </div>
  );
}

/* ── Grupo de botones tipo segmento ────────────────────────────────────────── */

export function SegmentedControl({ options, value, onChange, className = '', label }) {
  return (
    <div className={`flex flex-wrap items-center gap-1.5 ${className}`} role="group" aria-label={label}>
      {options.map((o) => {
        const on = o.id === value;
        return (
          <button
            key={o.id}
            type="button"
            onClick={() => onChange(o.id)}
            aria-pressed={on}
            className={`inline-flex items-center gap-1.5 rounded-pill border px-3 py-1.5 text-[12px] font-semibold transition ${
              on
                ? 'border-fasti-greenDeep bg-fasti-greenDeep text-white shadow-card'
                : 'border-ink-line bg-white text-ink-soft hover:border-fasti-green hover:text-fasti-greenInk'
            }`}
          >
            {o.color && (
              <span
                aria-hidden
                className="h-2 w-2 rounded-full ring-2 ring-white/70"
                style={{ background: on ? '#fff' : o.color }}
              />
            )}
            {o.label}
          </button>
        );
      })}
    </div>
  );
}

/* ── Iconografía simple, trazo uniforme ────────────────────────────────────── */

export function Icon({ name, className = 'h-5 w-5', stroke = 1.7 }) {
  const p = {
    fill: 'none',
    stroke: 'currentColor',
    strokeWidth: stroke,
    strokeLinecap: 'round',
    strokeLinejoin: 'round',
  };
  const paths = {
    mercado: <><path {...p} d="M3 20h18" /><path {...p} d="M5 20V9l7-5 7 5v11" /><path {...p} d="M9 20v-5h6v5" /></>,
    canal: <><rect {...p} x="6" y="2.5" width="12" height="19" rx="2.5" /><path {...p} d="M10.5 18.5h3" /></>,
    comercial: <><path {...p} d="M3 7h18l-1.5 12.5a2 2 0 0 1-2 1.5H6.5a2 2 0 0 1-2-1.5Z" /><path {...p} d="M8.5 7V5.5a3.5 3.5 0 0 1 7 0V7" /></>,
    operacion: <><circle {...p} cx="12" cy="12" r="3" /><path {...p} d="M12 2.5v3M12 18.5v3M2.5 12h3M18.5 12h3M5.2 5.2l2.1 2.1M16.7 16.7l2.1 2.1M18.8 5.2l-2.1 2.1M7.3 16.7l-2.1 2.1" /></>,
    portafolio: <><rect {...p} x="2.5" y="7" width="19" height="13" rx="2.5" /><path {...p} d="M8.5 7V5a2 2 0 0 1 2-2h3a2 2 0 0 1 2 2v2M2.5 12.5h19" /></>,
    tecnologia: <><rect {...p} x="2.5" y="5" width="19" height="12" rx="2" /><path {...p} d="M8 21h8M12 17v4" /></>,
    alerta: <><path {...p} d="M12 3.5 21 19H3Z" /><path {...p} d="M12 9.5v4M12 16.5v.01" /></>,
    check: <path {...p} d="m4.5 12.5 5 5 10-11" />,
    flecha: <><path {...p} d="M4 12h15" /><path {...p} d="m13.5 6.5 6 5.5-6 5.5" /></>,
    caja: <><rect {...p} x="2.5" y="8.5" width="19" height="11" rx="2" /><path {...p} d="M2.5 12.5h19M7 4.5h10l1.5 4h-13Z" /></>,
    tienda: <><path {...p} d="M3.5 9.5V20h17V9.5" /><path {...p} d="M2.5 9.5 4.5 4h15l2 5.5a3 3 0 0 1-5.5 1.6 3 3 0 0 1-5 0 3 3 0 0 1-5 0 3 3 0 0 1-3.5-1.6Z" /><path {...p} d="M9.5 20v-5h5v5" /></>,
    grafica: <><path {...p} d="M4 20V4" /><path {...p} d="M4 20h16" /><path {...p} d="m7.5 15 3.5-4 3 2.5 4.5-6.5" /></>,
    reloj: <><circle {...p} cx="12" cy="12" r="9" /><path {...p} d="M12 7v5.5l3.5 2" /></>,
    lupa: <><circle {...p} cx="11" cy="11" r="6.5" /><path {...p} d="m16 16 4.5 4.5" /></>,
    meta: <><circle {...p} cx="12" cy="12" r="8.5" /><circle {...p} cx="12" cy="12" r="4.5" /><circle cx="12" cy="12" r="1.6" fill="currentColor" /></>,
    datos: <><ellipse {...p} cx="12" cy="6" rx="8" ry="3" /><path {...p} d="M4 6v6c0 1.7 3.6 3 8 3s8-1.3 8-3V6" /><path {...p} d="M4 12v6c0 1.7 3.6 3 8 3s8-1.3 8-3v-6" /></>,
    megafono: <><path {...p} d="M3.5 10v4a1.5 1.5 0 0 0 1.5 1.5h2L14 20V4L7 8.5H5A1.5 1.5 0 0 0 3.5 10Z" /><path {...p} d="M17.5 9.5a3.5 3.5 0 0 1 0 5" /></>,
    usuarios: <><circle {...p} cx="9" cy="8" r="3.5" /><path {...p} d="M2.5 20a6.5 6.5 0 0 1 13 0" /><path {...p} d="M16 5.2a3.5 3.5 0 0 1 0 5.6M17 14.2a6.5 6.5 0 0 1 4.5 5.8" /></>,
    enlace: <><path {...p} d="M10 13.5a4 4 0 0 0 6 .5l2-2a4 4 0 0 0-5.7-5.7l-1.1 1.1" /><path {...p} d="M14 10.5a4 4 0 0 0-6-.5l-2 2a4 4 0 0 0 5.7 5.7l1.1-1.1" /></>,
  };
  return (
    <svg viewBox="0 0 24 24" className={className} aria-hidden focusable="false">
      {paths[name] ?? paths.check}
    </svg>
  );
}
