import React, { useCallback, useEffect, useMemo, useRef, useState } from 'react';
import { AnimatePresence, motion } from 'framer-motion';
import { Stage, useCompact } from './components/Stage.jsx';
import { FastiLogo } from './components/Brand.jsx';
import { Icon } from './components/ui.jsx';

import { Portada, Sintoma, PreguntaCentral } from './slides/01-apertura.jsx';
import { Mercado, CrecimientoOmv, EfectoBait, Puente } from './slides/02-mercado.jsx';
import { Caminos, Portafolio, ArbolCausas } from './slides/03-hipotesis.jsx';
import { ReactivaProactiva, Palancas, Monitoreo, Penetracion } from './slides/04-oportunidad.jsx';
import {
  Solicitud,
  Roadmap,
  Piloto,
  KpisPiloto,
  Venteks,
  Cierre,
  Fuentes,
} from './slides/05-proyecto.jsx';

/* ── Registro de diapositivas ──────────────────────────────────────────────
   `seccion` alimenta el menú de acceso directo; `steps` lo declara cada
   componente como propiedad estática. */
const SLIDES = [
  { id: 'portada', titulo: 'Portada', seccion: 'inicio', Comp: Portada },
  { id: 'sintoma', titulo: 'El síntoma', seccion: 'inicio', Comp: Sintoma },
  { id: 'pregunta', titulo: '¿Qué está pasando?', seccion: 'inicio', Comp: PreguntaCentral },

  { id: 'mercado', titulo: 'El mercado ya no es el mismo', seccion: 'mercado', Comp: Mercado },
  { id: 'omv', titulo: 'Los OMV dejaron de ser marginales', seccion: 'mercado', Comp: CrecimientoOmv },
  { id: 'bait', titulo: 'El efecto BAIT', seccion: 'mercado', Comp: EfectoBait },
  { id: 'puente', titulo: 'Pero eso no lo demuestra', seccion: 'mercado', Comp: Puente },

  { id: 'caminos', titulo: '¿A dónde se fue el consumo?', seccion: 'hipotesis', Comp: Caminos },
  { id: 'portafolio', titulo: '¿Vendemos todo lo que buscan?', seccion: 'hipotesis', Comp: Portafolio },
  { id: 'arbol', titulo: 'Árbol de posibles causas', seccion: 'hipotesis', Comp: ArbolCausas },

  { id: 'reactiva', titulo: 'De reactiva a administrada', seccion: 'oportunidad', Comp: ReactivaProactiva },
  { id: 'palancas', titulo: 'Palancas comerciales', seccion: 'oportunidad', Comp: Palancas },
  { id: 'monitoreo', titulo: 'Centro de monitoreo', seccion: 'monitoreo', Comp: Monitoreo },
  { id: 'penetracion', titulo: 'KPI: penetración', seccion: 'monitoreo', Comp: Penetracion },

  { id: 'solicitud', titulo: 'Información que necesitamos', seccion: 'piloto', Comp: Solicitud },
  { id: 'roadmap', titulo: 'Roadmap del proyecto', seccion: 'piloto', Comp: Roadmap },
  { id: 'piloto', titulo: 'Piloto de 30 días', seccion: 'piloto', Comp: Piloto },
  { id: 'kpis', titulo: 'KPIs del piloto', seccion: 'piloto', Comp: KpisPiloto },

  { id: 'venteks', titulo: 'Venteks / VSAFE', seccion: 'cierre', Comp: Venteks },
  { id: 'cierre', titulo: '¿Iniciamos el diagnóstico?', seccion: 'cierre', Comp: Cierre },
  { id: 'fuentes', titulo: 'Fuentes', seccion: 'cierre', Comp: Fuentes },
].map((s) => ({ ...s, steps: s.Comp.steps ?? 1 }));

const SECCIONES = [
  { id: 'inicio', label: 'Inicio', atajo: null },
  { id: 'mercado', label: 'Mercado', atajo: '1' },
  { id: 'hipotesis', label: 'Hipótesis', atajo: '2' },
  { id: 'oportunidad', label: 'Oportunidades', atajo: '3' },
  { id: 'monitoreo', label: 'Monitoreo', atajo: '4' },
  { id: 'piloto', label: 'Piloto', atajo: '5' },
  { id: 'cierre', label: 'Cierre', atajo: null },
];

const primeraDe = (seccion) => SLIDES.findIndex((s) => s.seccion === seccion);

export default function App() {
  const [i, setI] = useState(0);
  const [step, setStep] = useState(0);
  const [dir, setDir] = useState(1);
  const [menu, setMenu] = useState(false);
  const [ayuda, setAyuda] = useState(false);
  const compact = useCompact();
  const slide = SLIDES[i];
  const iRef = useRef(i);
  const stepRef = useRef(step);
  const ultimaNavRef = useRef(0);
  // Se guarda en una ref (no en estado) para que el render que provoca el cambio
  // de diapositiva ya vea el valor nuevo: con estado llegaría un render tarde y
  // la primera transición de una ráfaga seguiría animándose.
  const rapidoRef = useRef(false);
  const rapido = rapidoRef.current;

  // Capa saliente del fundido cruzado, gestionada a mano. AnimatePresence deja
  // nodos huérfanos cuando una diapositiva se monta y desmonta antes de que su
  // animación termine (flecha mantenida pulsada). Aquí sólo puede existir una
  // capa saliente y siempre la retira el mismo temporizador.
  const [saliente, setSaliente] = useState(null);
  const salienteTimer = useRef(null);
  useEffect(() => () => clearTimeout(salienteTimer.current), []);

  // `seq` hace única la clave de cada montaje. Al volver atrás rápido se
  // revisitan diapositivas que aún están saliendo; sin una clave nueva,
  // AnimatePresence conservaría ambos nodos y el DOM acumularía diapositivas.
  const [seq, setSeq] = useState(0);
  const seqRef = useRef(0);

  const irA = useCallback((idx, { alFinal = false } = {}) => {
    const n = Math.max(0, Math.min(SLIDES.length - 1, idx));
    setMenu(false);
    if (n === iRef.current) return;
    // Si se navega más rápido de lo que dura la transición (flecha mantenida
    // pulsada), se colapsa la animación: las diapositivas salientes terminan de
    // inmediato en vez de acumularse superpuestas.
    const ahora = performance.now();
    rapidoRef.current = ahora - ultimaNavRef.current < 520;
    ultimaNavRef.current = ahora;

    const sentido = n > iRef.current ? 1 : -1;
    clearTimeout(salienteTimer.current);
    if (rapidoRef.current) {
      setSaliente(null);
    } else {
      const previa = SLIDES[iRef.current];
      setSaliente({
        id: `${previa.id}#${seqRef.current}`,
        Comp: previa.Comp,
        step: stepRef.current,
        dir: sentido,
      });
      salienteTimer.current = setTimeout(() => setSaliente(null), 430);
    }

    seqRef.current += 1;
    setDir(sentido);
    iRef.current = n;
    stepRef.current = alFinal ? SLIDES[n].steps - 1 : 0;
    setI(n);
    setStep(stepRef.current);
    setSeq(seqRef.current);
  }, []);

  // Índice y paso se leen de refs, no del estado renderizado: así una ráfaga de
  // pulsaciones dentro del mismo frame no trabaja sobre valores obsoletos.
  // Los actualizadores se mantienen puros (sin efectos dentro de setState).
  const avanzar = useCallback(() => {
    const total = SLIDES[iRef.current].steps;
    if (stepRef.current < total - 1) {
      stepRef.current += 1;
      setStep(stepRef.current);
    } else if (iRef.current < SLIDES.length - 1) {
      irA(iRef.current + 1);
    }
  }, [irA]);

  const retroceder = useCallback(() => {
    if (stepRef.current > 0) {
      stepRef.current -= 1;
      setStep(stepRef.current);
    } else if (iRef.current > 0) {
      irA(iRef.current - 1, { alFinal: true });
    }
  }, [irA]);

  useEffect(() => {
    const onKey = (e) => {
      if (e.target instanceof HTMLElement && ['INPUT', 'TEXTAREA'].includes(e.target.tagName)) return;

      switch (e.key) {
        case 'ArrowRight':
        case 'PageDown':
          e.preventDefault();
          avanzar();
          break;
        case ' ':
          e.preventDefault();
          avanzar();
          break;
        case 'ArrowLeft':
        case 'PageUp':
          e.preventDefault();
          retroceder();
          break;
        case 'ArrowDown':
          e.preventDefault();
          irA(i + 1);
          break;
        case 'ArrowUp':
          e.preventDefault();
          irA(i - 1);
          break;
        case 'Home':
          e.preventDefault();
          irA(0);
          break;
        case 'End':
          e.preventDefault();
          irA(SLIDES.length - 1);
          break;
        case 'Escape':
          e.preventDefault();
          setAyuda(false);
          setMenu((v) => !v);
          break;
        case 'm':
        case 'M':
          setMenu((v) => !v);
          break;
        case '?':

          setAyuda((v) => !v);
          break;
        case 'f':
        case 'F':
          if (document.fullscreenElement) document.exitFullscreen?.();
          else document.documentElement.requestFullscreen?.();
          break;
        default: {
          const s = SECCIONES.find((x) => x.atajo === e.key);
          if (s) {
            const idx = primeraDe(s.id);
            if (idx >= 0) irA(idx);
          }
        }
      }
    };
    window.addEventListener('keydown', onKey);
    return () => window.removeEventListener('keydown', onKey);
  }, [avanzar, retroceder, irA, i]);

  const progreso = ((i + 1) / SLIDES.length) * 100;
  const seccionActual = SECCIONES.find((s) => s.id === slide.seccion);

  const Comp = slide.Comp;

  return (
    <div className="relative h-full w-full overflow-hidden bg-[#F4F7F2]">
      <Stage compact={compact}>
        {/* Fundido cruzado con posicionamiento absoluto: la diapositiva entrante y
            la saliente conviven. A diferencia de `mode="wait"`, no se bloquea si
            se avanza más rápido de lo que dura la transición — algo que sí ocurre
            cuando alguien mantiene pulsada la flecha durante la junta. */}
        {compact ? (
          <motion.div
            key={slide.id}
            initial={{ opacity: 0, y: 12 }}
            animate={{ opacity: 1, y: 0 }}
            transition={{ duration: 0.35 }}
            className="min-h-[560px] w-full"
          >
            <Comp step={step} />
          </motion.div>
        ) : (
          <div className="relative h-full w-full">
            {saliente && (
              <motion.div
                key={saliente.id}
                aria-hidden
                initial={{ opacity: 1, x: 0 }}
                animate={{ opacity: 0, x: saliente.dir * -20 }}
                transition={{ duration: 0.4, ease: [0.16, 1, 0.3, 1] }}
                className="pointer-events-none absolute inset-0"
              >
                <saliente.Comp step={saliente.step} />
              </motion.div>
            )}
            <motion.div
              key={`${slide.id}#${seq}`}
              initial={{ opacity: 0, x: rapido ? 0 : dir * 30 }}
              animate={{ opacity: 1, x: 0 }}
              transition={{ duration: rapido ? 0 : 0.4, ease: [0.16, 1, 0.3, 1] }}
              className="absolute inset-0"
            >
              <Comp step={step} />
            </motion.div>
          </div>
        )}
      </Stage>

      {/* ── Barra de control ─────────────────────────────────────────────── */}
      <div className="pointer-events-none absolute inset-x-0 bottom-0 z-40 flex items-end justify-between gap-4 p-5">
        {/* Menú de secciones */}
        <div className="pointer-events-auto flex items-center gap-2">
          <button
            type="button"
            onClick={() => setMenu((v) => !v)}
            aria-expanded={menu}
            aria-label="Índice de secciones"
            className="flex items-center gap-2.5 rounded-pill border border-ink-line bg-white/95 px-4 py-2.5 text-[12px] font-bold text-ink-soft shadow-card backdrop-blur transition hover:border-fasti-green hover:text-fasti-greenInk"
          >
            <span aria-hidden className="flex flex-col gap-[3px]">
              <span className="h-[2px] w-3.5 rounded bg-current" />
              <span className="h-[2px] w-3.5 rounded bg-current" />
              <span className="h-[2px] w-2.5 rounded bg-current" />
            </span>
            Índice
          </button>

          <div className="hidden items-center gap-1.5 md:flex">
            {SECCIONES.filter((s) => s.atajo).map((s) => {
              const on = s.id === slide.seccion;
              return (
                <button
                  key={s.id}
                  type="button"
                  onClick={() => irA(primeraDe(s.id))}
                  className={`rounded-pill px-3 py-1.5 text-[11px] font-bold transition ${
                    on
                      ? 'bg-fasti-greenDeep text-white shadow-card'
                      : 'bg-white/85 text-ink-muted backdrop-blur hover:text-fasti-greenInk'
                  }`}
                >
                  {s.label}
                </button>
              );
            })}
          </div>
        </div>

        {/* Progreso + navegación */}
        <div className="pointer-events-auto flex items-center gap-4 rounded-pill border border-ink-line bg-white/95 py-2 pl-5 pr-2 shadow-card backdrop-blur">
          <div className="hidden max-w-[240px] flex-col md:flex">
            <span className="truncate text-[11.5px] font-bold leading-tight text-ink">
              {slide.titulo}
            </span>
            <span className="text-[10px] font-semibold uppercase tracking-[0.12em] text-ink-muted">
              {seccionActual?.label}
            </span>
          </div>

          {slide.steps > 1 && (
            <div className="flex items-center gap-1" aria-label="Pasos de esta diapositiva">
              {Array.from({ length: slide.steps }).map((_, k) => (
                <span
                  key={k}
                  className={`h-1.5 rounded-pill transition-all ${
                    k <= step ? 'w-4 bg-fasti-greenDeep' : 'w-1.5 bg-ink-line'
                  }`}
                />
              ))}
            </div>
          )}

          <span className="tnum text-[11.5px] font-black text-ink-muted">
            {String(i + 1).padStart(2, '0')}
            <span className="opacity-40"> / {SLIDES.length}</span>
          </span>

          <div className="flex items-center gap-1">
            <button
              type="button"
              onClick={retroceder}
              disabled={i === 0 && step === 0}
              aria-label="Anterior"
              className="grid h-9 w-9 place-items-center rounded-full border border-ink-line bg-white text-ink-soft transition hover:border-fasti-green hover:text-fasti-greenDeep disabled:opacity-30"
            >
              <Icon name="flecha" className="h-4 w-4 rotate-180" />
            </button>
            <button
              type="button"
              onClick={avanzar}
              disabled={i === SLIDES.length - 1 && step === slide.steps - 1}
              aria-label="Siguiente"
              className="grid h-9 w-9 place-items-center rounded-full bg-fasti-greenDeep text-white transition hover:brightness-110 disabled:opacity-30"
            >
              <Icon name="flecha" className="h-4 w-4" />
            </button>
          </div>
        </div>
      </div>

      {/* Barra de progreso */}
      <div className="pointer-events-none absolute inset-x-0 top-0 z-40 h-[3px] bg-transparent">
        <motion.div
          className="h-full"
          style={{ background: 'linear-gradient(90deg,#7FBB48,#6BC248 55%,#52B474)' }}
          animate={{ width: `${progreso}%` }}
          transition={{ duration: 0.4, ease: [0.16, 1, 0.3, 1] }}
        />
      </div>

      {/* Ayuda de teclado */}
      <button
        type="button"
        onClick={() => setAyuda((v) => !v)}
        aria-label="Atajos de teclado"
        className="absolute right-5 top-4 z-40 grid h-8 w-8 place-items-center rounded-full border border-ink-line bg-white/90 text-[12px] font-black text-ink-muted shadow-card backdrop-blur transition hover:border-fasti-green hover:text-fasti-greenDeep"
      >
        ?
      </button>

      <AnimatePresence>
        {ayuda && (
          <motion.div
            initial={{ opacity: 0, y: -8 }}
            animate={{ opacity: 1, y: 0 }}
            exit={{ opacity: 0, y: -8 }}
            className="absolute right-5 top-14 z-40 w-[280px] rounded-card border border-ink-line bg-white p-5 shadow-lift"
          >
            <div className="text-[11px] font-black uppercase tracking-[0.14em] text-ink-muted">
              Atajos
            </div>
            <dl className="mt-3 space-y-2 text-[12px]">
              {[
                ['← →', 'Anterior / siguiente'],
                ['espacio', 'Avanzar'],
                ['↑ ↓', 'Saltar diapositiva completa'],
                ['1 – 5', 'Ir a una sección'],
                ['Esc / M', 'Abrir el índice'],
                ['F', 'Pantalla completa'],
                ['Inicio / Fin', 'Primera / última'],
              ].map(([k, v]) => (
                <div key={k} className="flex items-center justify-between gap-3">
                  <dt className="rounded-md border border-ink-line bg-[#F7FAF5] px-2 py-0.5 font-mono text-[10.5px] font-bold text-ink-soft">
                    {k}
                  </dt>
                  <dd className="text-right text-ink-soft">{v}</dd>
                </div>
              ))}
            </dl>
          </motion.div>
        )}
      </AnimatePresence>

      {/* ── Índice ───────────────────────────────────────────────────────── */}
      <AnimatePresence>
        {menu && (
          <motion.div
            initial={{ opacity: 0 }}
            animate={{ opacity: 1 }}
            exit={{ opacity: 0 }}
            transition={{ duration: 0.2 }}
            className="absolute inset-0 z-50 bg-ink/45 backdrop-blur-sm"
            onClick={() => setMenu(false)}
          >
            <motion.div
              initial={{ y: 24, opacity: 0 }}
              animate={{ y: 0, opacity: 1 }}
              exit={{ y: 24, opacity: 0 }}
              transition={{ duration: 0.32, ease: [0.16, 1, 0.3, 1] }}
              onClick={(e) => e.stopPropagation()}
              className="absolute inset-x-0 bottom-0 max-h-[86%] overflow-y-auto rounded-t-[28px] bg-white p-10 shadow-lift"
            >
              <div className="mx-auto max-w-[1180px]">
                <div className="flex items-center justify-between">
                  <div className="flex items-center gap-4">
                    <FastiLogo height={30} />
                    <span aria-hidden className="h-5 w-px bg-ink-line" />
                    <span className="text-[11px] font-bold uppercase tracking-[0.2em] text-ink-muted">
                      Índice de la presentación
                    </span>
                  </div>
                  <button
                    type="button"
                    onClick={() => setMenu(false)}
                    className="rounded-pill border border-ink-line px-4 py-2 text-[11px] font-bold text-ink-soft transition hover:border-fasti-green hover:text-fasti-greenInk"
                  >
                    Cerrar · Esc
                  </button>
                </div>

                <div className="mt-8 space-y-7">
                  {SECCIONES.map((sec) => {
                    const items = SLIDES.map((s, idx) => ({ ...s, idx })).filter(
                      (s) => s.seccion === sec.id
                    );
                    if (!items.length) return null;
                    return (
                      <div key={sec.id}>
                        <div className="mb-3 flex items-center gap-3">
                          <span className="text-[11px] font-black uppercase tracking-[0.18em] text-fasti-greenDeep">
                            {sec.label}
                          </span>
                          {sec.atajo && (
                            <span className="rounded border border-ink-line bg-[#F7FAF5] px-1.5 py-0.5 font-mono text-[9.5px] font-bold text-ink-muted">
                              {sec.atajo}
                            </span>
                          )}
                          <span aria-hidden className="h-px flex-1 bg-ink-line" />
                        </div>
                        <div className="grid grid-cols-4 gap-3">
                          {items.map((s) => {
                            const on = s.idx === i;
                            return (
                              <button
                                key={s.id}
                                type="button"
                                onClick={() => irA(s.idx)}
                                className={`rounded-2xl border-2 p-4 text-left transition ${
                                  on
                                    ? 'border-fasti-greenDeep bg-fasti-greenMist'
                                    : 'border-ink-line bg-white hover:border-fasti-green/60'
                                }`}
                              >
                                <span className="tnum text-[10px] font-black text-ink-muted">
                                  {String(s.idx + 1).padStart(2, '0')}
                                </span>
                                <span className="mt-1 block text-[13px] font-bold leading-snug text-ink">
                                  {s.titulo}
                                </span>
                              </button>
                            );
                          })}
                        </div>
                      </div>
                    );
                  })}
                </div>
              </div>
            </motion.div>
          </motion.div>
        )}
      </AnimatePresence>
    </div>
  );
}
