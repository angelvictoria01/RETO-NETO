import React, { useState } from 'react';
import { motion, AnimatePresence } from 'framer-motion';
import { Slide } from '../components/Slide.jsx';
import { FastiLogo, Slogan } from '../components/Brand.jsx';
import {
  Aviso,
  Card,
  FootNote,
  Icon,
  Kicker,
  Lead,
  Reveal,
  SlideTitle,
  SourceTag,
} from '../components/ui.jsx';
import {
  FASES,
  FUENTES,
  GRUPOS_PILOTO,
  KPIS_PILOTO,
  SOLICITUD_INFO,
} from '../data/mock.js';

/* ═══════════ 15 · PARA CONVERTIR HIPÓTESIS EN RESPUESTAS ══════════════════ */

const ICONO_SOLICITUD = {
  transacciones: 'datos',
  tiendas: 'tienda',
  trafico: 'usuarios',
  portafolio: 'portafolio',
  operacion: 'operacion',
  comercial: 'megafono',
};

export function Solicitud() {
  const [abierta, setAbierta] = useState(null);

  return (
    <Slide seccion="El proyecto" kicker="13 · Insumos">
      <div className="flex items-start justify-between gap-12">
        <Reveal>
          <SlideTitle>
            Para convertir hipótesis
            <br />
            <span className="text-fasti-greenDeep">en respuestas.</span>
          </SlideTitle>
        </Reveal>
        <Reveal delay={0.1}>
          <Lead className="max-w-[42ch] pt-2 text-right">
            Cada bloque de información responde una pregunta concreta. No pedimos datos por
            completitud: pedimos lo que permite descartar una hipótesis.
          </Lead>
        </Reveal>
      </div>

      <div className="mt-9 grid flex-1 grid-cols-3 gap-6">
        {SOLICITUD_INFO.map((s, i) => {
          const on = abierta === s.id;
          const esencial = s.prioridad === 1;
          return (
            <motion.button
              key={s.id}
              type="button"
              onClick={() => setAbierta(on ? null : s.id)}
              aria-expanded={on}
              initial={{ opacity: 0, y: 22 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ delay: 0.1 + i * 0.07, duration: 0.45, ease: [0.16, 1, 0.3, 1] }}
              className={`group flex flex-col overflow-hidden rounded-card border-2 bg-white p-6 text-left shadow-card transition-colors ${
                on ? 'border-fasti-greenDeep' : 'border-ink-line hover:border-fasti-green/55'
              }`}
            >
              <div className="flex items-start justify-between gap-3">
                <span
                  className={`grid h-10 w-10 shrink-0 place-items-center rounded-xl transition ${
                    on ? 'bg-fasti-greenDeep text-white' : 'bg-fasti-greenSoft text-fasti-greenInk'
                  }`}
                >
                  <Icon name={ICONO_SOLICITUD[s.id]} className="h-5 w-5" />
                </span>
                {esencial && (
                  <span className="rounded-pill bg-fasti-yellowSoft px-2.5 py-1 text-[9.5px] font-black uppercase tracking-[0.1em] text-[#8A5A00]">
                    Indispensable
                  </span>
                )}
              </div>

              <div className="mt-4 text-[1.25rem] font-black leading-tight tracking-[-0.02em] text-ink">
                {s.titulo}
              </div>
              <p className="mt-1.5 text-[12px] font-semibold italic leading-snug text-fasti-greenInk">
                {s.pregunta}
              </p>

              <AnimatePresence initial={false}>
                {on ? (
                  <motion.div
                    initial={{ opacity: 0, height: 0 }}
                    animate={{ opacity: 1, height: 'auto' }}
                    exit={{ opacity: 0, height: 0 }}
                    transition={{ duration: 0.35, ease: [0.16, 1, 0.3, 1] }}
                    className="overflow-hidden"
                  >
                    <div className="mt-4 border-t border-ink-line pt-4">
                      <div className="flex flex-wrap gap-1.5">
                        {s.items.map((it) => (
                          <span
                            key={it}
                            className="rounded-pill border border-ink-line bg-[#F7FAF5] px-2.5 py-1 text-[11.5px] font-semibold text-ink-soft"
                          >
                            {it}
                          </span>
                        ))}
                      </div>
                      <p className="mt-3.5 flex gap-2 text-[12px] leading-snug text-ink-soft">
                        <Icon name="check" className="mt-[3px] h-3.5 w-3.5 shrink-0 text-fasti-greenDeep" stroke={2.4} />
                        {s.responde}
                      </p>
                    </div>
                  </motion.div>
                ) : (
                  <div className="mt-auto flex items-center gap-2 pt-5 text-[11px] font-bold uppercase tracking-[0.1em] text-ink-muted transition group-hover:text-fasti-greenDeep">
                    {s.items.length} campos
                    <Icon name="flecha" className="h-3.5 w-3.5" />
                  </div>
                )}
              </AnimatePresence>
            </motion.button>
          );
        })}
      </div>

      <Reveal delay={0.5}>
        <div className="mt-7 flex items-center gap-4">
          <SourceTag origen="pendiente" />
          <FootNote>
            Nada de esta información existe todavía de nuestro lado. Es el insumo de la Fase 0 y
            condiciona el calendario del resto del proyecto.
          </FootNote>
        </div>
      </Reveal>
    </Slide>
  );
}

/* ══════════════════════ 16 · PROPUESTA DE PROYECTO ════════════════════════ */

export function Roadmap({ step = 0 }) {
  const [fase, setFase] = useState(0);
  const activa = FASES.find((f) => f.id === fase) ?? null;

  return (
    <Slide seccion="El proyecto" kicker="14 · Roadmap">
      <div className="flex items-start justify-between gap-12">
        <Reveal>
          <SlideTitle>
            Seis fases,
            <br />
            <span className="text-fasti-greenDeep">en orden y sin saltos.</span>
          </SlideTitle>
        </Reveal>
        <Reveal delay={0.1}>
          <Lead className="max-w-[40ch] pt-2 text-right">
            Escalar antes de medir es la forma más cara de equivocarse. Cada fase existe para
            habilitar la siguiente.
          </Lead>
        </Reveal>
      </div>

      <div className="mt-10 flex flex-1 flex-col justify-center">
        {/* Línea del roadmap */}
        <div className="relative">
          <div
            aria-hidden
            className="absolute left-0 right-0 top-[46px] h-[3px] rounded-pill"
            style={{ background: 'linear-gradient(90deg,#DCE7D6 0%,#6BC248 55%,#4E9E2E 100%)' }}
          />
          <div className="relative grid grid-cols-6 gap-4">
            {FASES.map((f, i) => {
              const on = fase === f.id;
              const revelada = step >= 1 || i < 3;
              return (
                <motion.button
                  key={f.id}
                  type="button"
                  onClick={() => setFase(on ? null : f.id)}
                  aria-expanded={on}
                  initial={{ opacity: 0, y: 20 }}
                  animate={{ opacity: revelada ? 1 : 0.28, y: 0 }}
                  transition={{ delay: 0.1 + i * 0.09, duration: 0.45 }}
                  className="flex flex-col items-center text-center"
                >
                  <span
                    className={`text-[10px] font-black uppercase tracking-[0.18em] transition ${
                      on ? 'text-fasti-greenDeep' : 'text-ink-muted'
                    }`}
                  >
                    Fase {f.id}
                  </span>
                  <span
                    className={`mt-3 grid h-11 w-11 place-items-center rounded-full border-[3px] text-[15px] font-black transition ${
                      on
                        ? 'border-fasti-greenDeep bg-fasti-greenDeep text-white shadow-lift'
                        : 'border-white bg-white text-ink-soft shadow-card ring-1 ring-ink-line'
                    }`}
                  >
                    {f.id}
                  </span>
                  <span
                    className={`mt-4 text-[1.05rem] font-black leading-tight tracking-[-0.015em] transition ${
                      on ? 'text-fasti-greenDeep' : 'text-ink'
                    }`}
                  >
                    {f.nombre}
                  </span>
                  <span className="mt-1 text-[11.5px] leading-snug text-ink-muted">{f.desc}</span>
                </motion.button>
              );
            })}
          </div>
        </div>

        {/* Detalle de la fase */}
        <div className="mt-14 min-h-[150px]">
          <AnimatePresence mode="wait">
            {activa ? (
              <motion.div
                key={activa.id}
                initial={{ opacity: 0, y: 16 }}
                animate={{ opacity: 1, y: 0 }}
                exit={{ opacity: 0, y: -10 }}
                transition={{ duration: 0.32 }}
              >
                <Card accent="green" className="flex items-stretch gap-8 p-8">
                  <div className="flex min-w-0 flex-1 items-center gap-8">
                    <span className="text-[4.6rem] font-black leading-none tracking-[-0.05em] text-fasti-green/25">
                      {activa.id}
                    </span>
                    <div className="min-w-0">
                      <div className="text-[1.55rem] font-black leading-tight tracking-[-0.02em] text-ink">
                        {activa.nombre}
                      </div>
                      <p className="mt-1.5 max-w-[52ch] text-[14px] leading-relaxed text-ink-soft">
                        {activa.detalle}
                      </p>
                    </div>
                  </div>

                  <span aria-hidden className="w-px shrink-0 bg-ink-line" />

                  <div className="grid w-[580px] shrink-0 grid-cols-[1.15fr_1fr] gap-8">
                    <div>
                      <div className="text-[10px] font-black uppercase tracking-[0.14em] text-ink-muted">
                        Entregable
                      </div>
                      <p className="mt-1.5 text-[13px] font-bold leading-snug text-ink">
                        {activa.entregable}
                      </p>
                    </div>
                    <div>
                      <div className="text-[10px] font-black uppercase tracking-[0.14em] text-ink-muted">
                        Requiere
                      </div>
                      <p className="mt-1.5 text-[13px] leading-snug text-ink-soft">
                        {activa.requiere}
                      </p>
                    </div>
                  </div>
                </Card>
              </motion.div>
            ) : (
              <motion.div
                key="vacio"
                initial={{ opacity: 0 }}
                animate={{ opacity: 1 }}
                exit={{ opacity: 0 }}
                className="grid h-full place-items-center"
              >
                <p className="text-[13px] font-semibold text-ink-muted">
                  Selecciona una fase para ver su alcance.
                </p>
              </motion.div>
            )}
          </AnimatePresence>
        </div>
      </div>
    </Slide>
  );
}
Roadmap.steps = 2;

/* ═══════════════════════ 17 · PILOTO DE 30 DÍAS ═══════════════════════════ */

const COMPONENTES = ['Publicidad', 'Ofrecimiento', 'Incentivos', 'Monitoreo'];

export function Piloto({ step = 0 }) {
  return (
    <Slide seccion="El proyecto" kicker="15 · Piloto 30 días">
      <div className="flex items-start justify-between gap-12">
        <Reveal>
          <SlideTitle>
            Un piloto de 30 días
            <br />
            <span className="text-fasti-greenDeep">con grupo de control.</span>
          </SlideTitle>
        </Reveal>
        <Reveal delay={0.1}>
          <Lead className="max-w-[40ch] pt-2 text-right">
            No prometemos un porcentaje de crecimiento. El objetivo es identificar qué acciones
            realmente mueven la venta.
          </Lead>
        </Reveal>
      </div>

      <div className="mt-9 grid flex-1 grid-cols-4 gap-6">
        {GRUPOS_PILOTO.map((g, i) => {
          const control = g.id === 'A';
          return (
            <Reveal key={g.id} delay={0.12 + i * 0.1}>
              <Card
                accent={control ? undefined : 'green'}
                className={`flex h-full flex-col p-7 ${control ? 'bg-[#FAFBF9]' : ''}`}
              >
                <div className="flex items-start justify-between">
                  <span
                    className={`grid h-11 w-11 place-items-center rounded-xl text-[18px] font-black ${
                      control ? 'bg-[#EDF1EA] text-ink-soft' : 'bg-fasti-greenDeep text-white'
                    }`}
                  >
                    {g.id}
                  </span>
                  <span className="text-[10px] font-black uppercase tracking-[0.16em] text-ink-muted">
                    Grupo {g.id}
                  </span>
                </div>

                <div className="mt-5 text-[1.3rem] font-black leading-tight tracking-[-0.02em] text-ink">
                  {g.nombre}
                </div>
                <p className="mt-1.5 text-[12px] leading-snug text-ink-muted">{g.desc}</p>

                {/* Matriz de componentes acumulativos */}
                <ul className="mt-5 space-y-1.5 border-t border-ink-line pt-5">
                  {COMPONENTES.map((c) => {
                    const incluido = g.componentes.includes(c);
                    return (
                      <li
                        key={c}
                        className={`flex items-center gap-2 text-[12px] ${
                          incluido ? 'font-bold text-ink' : 'font-medium text-ink-muted/70'
                        }`}
                      >
                        <span
                          aria-hidden
                          className={`grid h-4 w-4 shrink-0 place-items-center rounded-[5px] text-[9px] ${
                            incluido
                              ? 'bg-fasti-greenDeep text-white'
                              : 'border border-ink-line bg-white text-transparent'
                          }`}
                        >
                          ✓
                        </span>
                        <span className="sr-only">{incluido ? 'incluye' : 'no incluye'}</span>
                        {c}
                      </li>
                    );
                  })}
                </ul>

                <p className="mt-auto pt-5 text-[11.5px] leading-snug text-ink-soft">
                  {g.proposito}
                </p>
              </Card>
            </Reveal>
          );
        })}
      </div>

      <AnimatePresence>
        {step >= 1 && (
          <motion.div
            initial={{ opacity: 0, y: 18 }}
            animate={{ opacity: 1, y: 0 }}
            transition={{ duration: 0.5 }}
            className="mt-7 grid grid-cols-[1fr_1fr_1.3fr] gap-6"
          >
            <Card className="flex items-center gap-5 p-6">
              <div className="flex items-center gap-3">
                <span className="text-[11px] font-black uppercase tracking-[0.14em] text-ink-muted">
                  Antes
                </span>
                <Icon name="flecha" className="h-4 w-4 text-fasti-green" />
                <span className="text-[11px] font-black uppercase tracking-[0.14em] text-fasti-greenDeep">
                  Después
                </span>
              </div>
              <p className="text-[11.5px] leading-snug text-ink-soft">
                Misma tienda contra su propio histórico.
              </p>
            </Card>

            <Card className="flex items-center gap-5 p-6">
              <div className="flex items-center gap-3">
                <span className="text-[11px] font-black uppercase tracking-[0.14em] text-ink-muted">
                  Control
                </span>
                <span aria-hidden className="text-ink-line">
                  vs
                </span>
                <span className="text-[11px] font-black uppercase tracking-[0.14em] text-fasti-greenDeep">
                  Intervención
                </span>
              </div>
              <p className="text-[11.5px] leading-snug text-ink-soft">
                Aísla el efecto del mes y de la estacionalidad.
              </p>
            </Card>

            <Aviso tono="green" className="!p-6">
              El objetivo del piloto no es crecer un número:{' '}
              <strong className="font-bold text-ink">
                es identificar qué acciones realmente mueven la venta
              </strong>{' '}
              antes de invertir en toda la red.
            </Aviso>
          </motion.div>
        )}
      </AnimatePresence>
    </Slide>
  );
}
Piloto.steps = 2;

/* ══════════════════════════ 18 · KPIs DEL PILOTO ══════════════════════════ */

export function KpisPiloto() {
  return (
    <Slide seccion="El proyecto" kicker="16 · Medición">
      <div className="flex items-start justify-between gap-12">
        <Reveal>
          <SlideTitle>
            Qué vamos a medir
            <br />
            <span className="text-fasti-greenDeep">durante el piloto.</span>
          </SlideTitle>
        </Reveal>
        <Reveal delay={0.1}>
          <div className="flex items-center gap-3 pt-3">
            <SourceTag origen="pendiente" label="Sin valores todavía" />
            <span className="max-w-[30ch] text-right text-[11.5px] leading-snug text-ink-muted">
              Los valores se llenan con datos reales. No inventamos cifras de partida.
            </span>
          </div>
        </Reveal>
      </div>

      <div className="mt-9 grid flex-1 grid-cols-5 grid-rows-2 gap-5">
        {KPIS_PILOTO.map((k, i) => (
          <Reveal key={k.id} delay={0.08 + i * 0.05}>
            <Card className="flex h-full flex-col p-5">
              <div className="flex items-baseline justify-between">
                <span className="text-[1.6rem] font-black leading-none text-fasti-green/35">
                  {k.unidad}
                </span>
                <span className="tnum text-[10px] font-black uppercase tracking-[0.12em] text-ink-muted">
                  {String(i + 1).padStart(2, '0')}
                </span>
              </div>
              <div className="mt-4 text-[14px] font-black leading-tight tracking-[-0.01em] text-ink">
                {k.label}
              </div>
              <p className="mt-1.5 text-[11px] leading-snug text-ink-muted">{k.desc}</p>
              <div className="mt-auto pt-4">
                <div className="h-1.5 w-full rounded-pill bg-[#F0F4EE]">
                  <div className="h-full w-0 rounded-pill bg-fasti-green" />
                </div>
                <div className="mt-1.5 text-[9.5px] font-bold uppercase tracking-[0.1em] text-ink-muted">
                  Pendiente de línea base
                </div>
              </div>
            </Card>
          </Reveal>
        ))}
      </div>
    </Slide>
  );
}

/* ══════════════ 19 · POSICIONAMIENTO VENTEKS / VSAFE ══════════════════════ */

const CAPAS = [
  { id: 'transaccion', label: 'Transacción', desc: 'La conexión API que ya opera hoy en toda la red.', icono: 'enlace', actual: true },
  { id: 'datos', label: 'Datos', desc: 'Cada operación deja un registro utilizable.', icono: 'datos' },
  { id: 'monitoreo', label: 'Monitoreo', desc: 'Ver lo que pasa mientras pasa, no al cierre de mes.', icono: 'grafica' },
  { id: 'operacion', label: 'Operación', desc: 'Detectar fallas, lentitud y rechazos por tienda.', icono: 'operacion' },
  { id: 'estrategia', label: 'Estrategia comercial', desc: 'Metas, mix, portafolio y activación de la categoría.', icono: 'meta' },
];

export function Venteks({ step = 0 }) {
  return (
    <Slide seccion="Quiénes acompañamos" kicker="17 · Venteks / VSAFE">
      <div className="grid flex-1 grid-cols-[0.95fr_1.05fr] items-center gap-16">
        <div>
          <Reveal>
            <div className="inline-flex items-center gap-2 rounded-pill border border-ink-line bg-white px-4 py-2 text-[11px] font-bold uppercase tracking-[0.14em] text-ink-muted line-through decoration-fasti-red/60 decoration-2">
              Proveedor de API
            </div>
          </Reveal>

          <Reveal delay={0.14}>
            <SlideTitle className="mt-6">
              Socio tecnológico
              <br />
              <span className="text-fasti-greenDeep">y comercial.</span>
            </SlideTitle>
          </Reveal>

          <AnimatePresence>
            {step >= 1 && (
              <motion.div
                initial={{ opacity: 0, y: 20 }}
                animate={{ opacity: 1, y: 0 }}
                transition={{ duration: 0.55, ease: [0.16, 1, 0.3, 1] }}
                className="mt-10"
              >
                <div className="rounded-card border-2 border-fasti-greenDeep bg-fasti-greenMist p-8">
                  <p className="text-[1.7rem] font-bold leading-[1.2] tracking-[-0.02em] text-ink">
                    «La infraestructura transaccional ya existe.
                  </p>
                  <p className="mt-2 text-[1.7rem] font-black leading-[1.2] tracking-[-0.02em] text-fasti-greenDeep">
                    El siguiente paso es convertir los datos en acciones comerciales.»
                  </p>
                </div>
              </motion.div>
            )}
          </AnimatePresence>

          <Reveal delay={0.3}>
            <div className="mt-8 flex items-center gap-4">
              <span className="text-[15px] font-black tracking-tight text-ink">
                VENTEKS <span className="text-ink-muted">/</span>{' '}
                <span className="text-fasti-greenDeep">VSAFE</span>
              </span>
              <span aria-hidden className="h-5 w-px bg-ink-line" />
              <span className="text-[12px] text-ink-muted">
                Proveedor actual de la conexión de Tiempo Aire de Fasti.
              </span>
            </div>
          </Reveal>
        </div>

        {/* Pila de capas */}
        <div className="space-y-3.5">
          {CAPAS.map((c, i) => (
            <motion.div
              key={c.id}
              initial={{ opacity: 0, x: 26 }}
              animate={{ opacity: 1, x: 0 }}
              transition={{ delay: 0.16 + i * 0.09, duration: 0.5, ease: [0.16, 1, 0.3, 1] }}
            >
              <div
                className={`flex items-center gap-5 rounded-card border-2 p-5 ${
                  c.actual
                    ? 'border-fasti-greenDeep bg-white shadow-card'
                    : 'border-ink-line bg-white/70'
                }`}
              >
                <span
                  className={`grid h-11 w-11 shrink-0 place-items-center rounded-xl ${
                    c.actual ? 'bg-fasti-greenDeep text-white' : 'bg-fasti-greenSoft text-fasti-greenInk'
                  }`}
                >
                  <Icon name={c.icono} className="h-5 w-5" />
                </span>
                <div className="min-w-0 flex-1">
                  <div className="flex items-center gap-2.5">
                    <span className="text-[1.05rem] font-black tracking-[-0.015em] text-ink">
                      {c.label}
                    </span>
                    {c.actual && (
                      <span className="rounded-pill bg-fasti-greenSoft px-2 py-0.5 text-[9.5px] font-black uppercase tracking-[0.1em] text-fasti-greenInk">
                        ya operando
                      </span>
                    )}
                  </div>
                  <p className="mt-0.5 text-[12px] leading-snug text-ink-muted">{c.desc}</p>
                </div>
                <span className="tnum text-[11px] font-black text-ink-line">
                  {String(i + 1).padStart(2, '0')}
                </span>
              </div>
              {i < CAPAS.length - 1 && (
                <div aria-hidden className="ml-[calc(1.25rem+22px)] h-3.5 w-[2px] bg-ink-line" />
              )}
            </motion.div>
          ))}
        </div>
      </div>
    </Slide>
  );
}
Venteks.steps = 2;

/* ═════════════════════════════ 20 · CIERRE ════════════════════════════════ */

const CICLO = ['Identificar', 'Actuar', 'Medir', 'Escalar'];

export function Cierre({ step = 0 }) {
  return (
    <Slide sinEncabezado fondo="verde" backdrop="soft">
      <div className="flex h-full flex-col items-center justify-center text-center">
        <Reveal>
          <p className="text-[2.7rem] font-bold leading-[1.12] tracking-[-0.03em] text-ink-muted">
            No proponemos asumir
            <br />
            por qué cayó Telcel.
          </p>
        </Reveal>

        <AnimatePresence>
          {step >= 1 && (
            <motion.p
              initial={{ opacity: 0, y: 24 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ duration: 0.6, ease: [0.16, 1, 0.3, 1] }}
              className="mt-6 text-[4.6rem] font-black leading-[0.98] tracking-[-0.04em] text-fasti-greenDeep"
            >
              Proponemos medirlo.
            </motion.p>
          )}
        </AnimatePresence>

        <AnimatePresence>
          {step >= 2 && (
            <motion.div
              initial={{ opacity: 0 }}
              animate={{ opacity: 1 }}
              transition={{ duration: 0.4 }}
              className="mt-14 flex items-center gap-4"
            >
              {CICLO.map((c, i) => (
                <React.Fragment key={c}>
                  {i > 0 && (
                    <motion.span
                      initial={{ opacity: 0, scale: 0.5 }}
                      animate={{ opacity: 1, scale: 1 }}
                      transition={{ delay: 0.12 + i * 0.14 }}
                    >
                      <Icon name="flecha" className="h-5 w-5 text-fasti-green" stroke={2.2} />
                    </motion.span>
                  )}
                  <motion.span
                    initial={{ opacity: 0, y: 16 }}
                    animate={{ opacity: 1, y: 0 }}
                    transition={{ delay: 0.06 + i * 0.14, duration: 0.4 }}
                    className="rounded-pill border-2 border-fasti-greenDeep bg-white px-7 py-3 text-[15px] font-black uppercase tracking-[0.12em] text-fasti-greenDeep shadow-card"
                  >
                    {c}
                  </motion.span>
                </React.Fragment>
              ))}
            </motion.div>
          )}
        </AnimatePresence>

        <AnimatePresence>
          {step >= 3 && (
            <motion.div
              initial={{ opacity: 0, y: 28 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ duration: 0.65, ease: [0.16, 1, 0.3, 1] }}
              className="mt-16 flex flex-col items-center"
            >
              <h2 className="text-[5.4rem] font-black leading-[0.95] tracking-[-0.045em] text-ink">
                ¿Iniciamos el diagnóstico?
              </h2>

              <div className="mt-12 flex items-center gap-8">
                <FastiLogo height={72} animate />
                <span aria-hidden className="text-[1.8rem] font-light text-ink-line">
                  +
                </span>
                <div className="text-left">
                  <div className="text-[1.5rem] font-black leading-none tracking-tight text-ink">
                    VENTEKS
                  </div>
                  <div className="text-[1.1rem] font-bold leading-tight tracking-tight text-fasti-greenDeep">
                    VSAFE
                  </div>
                </div>
              </div>

              <div className="mt-10">
                <Slogan className="text-[17px]" />
              </div>
            </motion.div>
          )}
        </AnimatePresence>
      </div>
    </Slide>
  );
}
Cierre.steps = 4;

/* ═════════════════════════════ 21 · FUENTES ═══════════════════════════════ */

export function Fuentes() {
  return (
    <Slide seccion="Anexo" kicker="18 · Fuentes y notas">
      <Reveal>
        <SlideTitle>Fuentes</SlideTitle>
      </Reveal>

      <div className="mt-8 grid flex-1 grid-cols-2 gap-x-10 gap-y-6 content-start">
        {FUENTES.map((f, i) => (
          <Reveal key={f.id} delay={0.08 + i * 0.07}>
            <Card className="h-full p-6">
              <div className="text-[13.5px] font-black leading-snug tracking-tight text-ink">
                {f.entidad}
              </div>
              <div className="mt-1.5 text-[13px] font-semibold italic leading-snug text-fasti-greenInk">
                {f.documento}
              </div>
              <p className="mt-3 text-[12px] leading-relaxed text-ink-soft">
                <span className="font-bold text-ink-soft">Uso en esta presentación: </span>
                {f.usoEnEstaPresentacion}
              </p>
              <p className="mt-2.5 border-t border-ink-line pt-2.5 text-[11px] leading-snug text-ink-muted">
                {f.nota}
              </p>
            </Card>
          </Reveal>
        ))}
      </div>

      <Reveal delay={0.4}>
        <div className="mt-6 grid grid-cols-2 gap-6">
          <Aviso tono="yellow" titulo="Sobre la información de Fasti">
            Información preliminar proporcionada por FASTI / VENTEKS.{' '}
            <strong className="font-bold text-ink">Pendiente de validación</strong> mediante datos
            transaccionales. En esta presentación no se presenta ninguna hipótesis como hecho ni se
            reportan cifras de operación que no provengan de FASTI.
          </Aviso>

          <Aviso tono="green" titulo="Sobre el color y la tipografía">
            Los colores de marca de referencia son{' '}
            <strong className="font-bold text-ink">Pantone 376 C, 116 C y Warm Red C</strong>. Los
            valores HEX empleados aquí son equivalentes digitales aproximados para pantalla, no
            valores oficiales del manual. Las tipografías del manual —{' '}
            <em>Cleargothic Serial Medium</em> y <em>Poetsen One</em> — se sustituyen por familias
            visualmente cercanas cuando no están disponibles; el logotipo se reproduce tal como
            aparece en el manual, sin modificaciones.
          </Aviso>
        </div>
      </Reveal>

      <FootNote className="mt-5">
        La paleta de las gráficas fue verificada para visión con deficiencia de color; ninguna
        lectura depende únicamente del color: todas las series llevan leyenda y etiqueta directa.
      </FootNote>
    </Slide>
  );
}
