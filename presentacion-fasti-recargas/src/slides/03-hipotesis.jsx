import React, { useMemo, useState } from 'react';
import { motion, AnimatePresence, LayoutGroup } from 'framer-motion';
import { Slide } from '../components/Slide.jsx';
import {
  Aviso,
  Card,
  FootNote,
  Icon,
  Kicker,
  Lead,
  Legend,
  Reveal,
  SegmentedControl,
  SlideTitle,
  SourceTag,
} from '../components/ui.jsx';
import {
  ARBOL_CAUSAS,
  CAMINOS,
  ESTADOS_CATALOGO,
  PORTAFOLIO,
  SINTOMA_FASTI,
} from '../data/mock.js';

/* ═══════════ 8 · ¿A DÓNDE SE FUE ESE CONSUMO?  (3 caminos) ════════════════ */

const FLECHA = {
  baja: { simbolo: '▼', clase: 'text-[#C22A10]', etiqueta: 'baja' },
  sube: { simbolo: '▲', clase: 'text-fasti-greenDeep', etiqueta: 'sube' },
  plano: { simbolo: '▬', clase: 'text-ink-muted', etiqueta: 'se mantiene' },
};

function PatronLinea({ patron }) {
  return (
    <ul className="space-y-2">
      {patron.map((p) => {
        const f = FLECHA[p.dir];
        return (
          <li key={p.texto} className="flex items-center gap-2.5 text-[13px] font-semibold text-ink">
            <span aria-hidden className={`text-[11px] ${f.clase}`}>
              {f.simbolo}
            </span>
            <span className="min-w-0">{p.texto}</span>
            <span className="sr-only">({f.etiqueta})</span>
          </li>
        );
      })}
    </ul>
  );
}

export function Caminos({ step = 0 }) {
  const [abierto, setAbierto] = useState(null);

  return (
    <Slide seccion="Hipótesis" kicker="06 · ¿A dónde se fue el consumo?">
      <div className="flex items-start justify-between gap-12">
        <Reveal>
          <SlideTitle>
            Si Telcel cayó {SINTOMA_FASTI.caidaAprox}% en Fasti…
            <br />
            <span className="text-fasti-greenDeep">¿a dónde se fue ese consumo?</span>
          </SlideTitle>
        </Reveal>
        <Reveal delay={0.1}>
          <div className="flex items-center gap-3 pt-3">
            <SourceTag origen="fasti" />
            <span className="max-w-[26ch] text-right text-[11.5px] leading-snug text-ink-muted">
              Cada camino tiene una huella distinta en los datos. Por eso se pueden distinguir.
            </span>
          </div>
        </Reveal>
      </div>

      <LayoutGroup>
        <div className="mt-8 flex flex-1 gap-6">
          {CAMINOS.map((c, i) => {
            const on = abierto === c.id;
            const hayAbierto = abierto !== null;
            const acento =
              c.acento === 'yellow'
                ? { borde: 'border-fasti-yellow', chip: 'bg-fasti-yellow text-ink', suave: 'bg-fasti-yellowSoft' }
                : { borde: 'border-fasti-green', chip: 'bg-fasti-greenDeep text-white', suave: 'bg-fasti-greenMist' };

            return (
              <motion.button
                key={c.id}
                layout
                type="button"
                onClick={() => setAbierto(on ? null : c.id)}
                aria-expanded={on}
                transition={{ layout: { duration: 0.5, ease: [0.16, 1, 0.3, 1] } }}
                style={{ flex: on ? 2.15 : hayAbierto ? 0.85 : 1 }}
                initial={{ opacity: 0, y: 22 }}
                animate={{ opacity: 1, y: 0 }}
                className={`group flex min-w-0 flex-col items-stretch justify-start overflow-hidden rounded-card border-2 bg-white p-7 text-left shadow-card transition-colors ${
                  on ? acento.borde : 'border-ink-line hover:border-fasti-green/50'
                }`}
              >
                <motion.div layout="position" className="flex items-center justify-between gap-3">
                  <span
                    className={`grid h-10 w-10 shrink-0 place-items-center rounded-xl text-[16px] font-black ${
                      on ? acento.chip : 'bg-[#F1F4EF] text-ink-soft'
                    }`}
                  >
                    {c.id}
                  </span>
                  <span className="text-[10px] font-bold uppercase tracking-[0.16em] text-ink-muted">
                    Camino {c.id}
                  </span>
                </motion.div>

                <motion.div layout="position" className="mt-5">
                  <div className="text-[1.45rem] font-black leading-tight tracking-[-0.02em] text-ink">
                    {c.titulo}
                  </div>
                  <p className="mt-2 text-[12.5px] leading-relaxed text-ink-soft">{c.resumen}</p>
                </motion.div>

                <motion.div layout="position" className={`mt-5 rounded-2xl p-4 ${acento.suave}`}>
                  <div className="mb-2 text-[10px] font-bold uppercase tracking-[0.14em] text-ink-muted">
                    Huella en los datos
                  </div>
                  <PatronLinea patron={c.patron} />
                </motion.div>

                <AnimatePresence mode="popLayout">
                  {on ? (
                    <motion.div
                      key="detalle"
                      initial={{ opacity: 0, height: 0 }}
                      animate={{ opacity: 1, height: 'auto' }}
                      exit={{ opacity: 0, height: 0 }}
                      transition={{ duration: 0.4, ease: [0.16, 1, 0.3, 1] }}
                      className="relative min-h-0 overflow-hidden"
                    >
                      {/* Degradado inferior: señala que el detalle continúa al desplazarse. */}
                      <div
                        aria-hidden
                        className="pointer-events-none absolute inset-x-0 bottom-0 z-10 h-10 bg-gradient-to-t from-white to-transparent"
                      />
                      {/* Altura acotada: el detalle nunca empuja la tarjeta fuera de la diapositiva. */}
                      <div className="mt-5 max-h-[292px] overflow-y-auto border-t border-ink-line pb-6 pr-1 pt-5">
                        <div className="text-[10px] font-bold uppercase tracking-[0.14em] text-ink-muted">
                          Interpretación
                        </div>
                        <p className="mt-1.5 text-[13.5px] font-semibold leading-relaxed text-ink">
                          {c.interpretacion}
                        </p>
                        <p className="mt-2 text-[12.5px] leading-relaxed text-ink-soft">
                          {c.implicacion}
                        </p>

                        {c.posiblesDestinos && (
                          <div className="mt-5">
                            <div className="text-[10px] font-bold uppercase tracking-[0.14em] text-ink-muted">
                              Posibles destinos
                            </div>
                            <div className="mt-2 flex flex-wrap gap-1.5">
                              {c.posiblesDestinos.map((d) => (
                                <span
                                  key={d}
                                  className="rounded-pill border border-ink-line bg-white px-2.5 py-1 text-[11.5px] font-semibold text-ink-soft"
                                >
                                  {d}
                                </span>
                              ))}
                            </div>
                          </div>
                        )}

                        {c.investigar && (
                          <div className="mt-5">
                            <div className="text-[10px] font-bold uppercase tracking-[0.14em] text-ink-muted">
                              Qué hay que investigar
                            </div>
                            <div className="mt-2 flex flex-wrap gap-1.5">
                              {c.investigar.map((d) => (
                                <span
                                  key={d}
                                  className="rounded-pill border border-fasti-green/40 bg-fasti-greenMist px-2.5 py-1 text-[11.5px] font-semibold text-fasti-greenInk"
                                >
                                  {d}
                                </span>
                              ))}
                            </div>
                          </div>
                        )}

                        <div className="mt-5 rounded-2xl border border-ink-line p-4">
                          <div className="text-[10px] font-bold uppercase tracking-[0.14em] text-ink-muted">
                            Cómo se comprueba
                          </div>
                          <ul className="mt-2 space-y-1.5">
                            {c.comoSeComprueba.map((t) => (
                              <li key={t} className="flex gap-2 text-[12.5px] leading-snug text-ink-soft">
                                <Icon name="check" className="mt-0.5 h-3.5 w-3.5 shrink-0 text-fasti-greenDeep" stroke={2.4} />
                                {t}
                              </li>
                            ))}
                          </ul>
                        </div>
                      </div>
                    </motion.div>
                  ) : (
                    <motion.div
                      key="cta"
                      initial={{ opacity: 0 }}
                      animate={{ opacity: 1 }}
                      exit={{ opacity: 0 }}
                      className="mt-auto flex items-center gap-2 pt-6 text-[11.5px] font-bold uppercase tracking-[0.1em] text-ink-muted transition group-hover:text-fasti-greenDeep"
                    >
                      Ver detalle
                      <Icon name="flecha" className="h-3.5 w-3.5" />
                    </motion.div>
                  )}
                </AnimatePresence>
              </motion.button>
            );
          })}
        </div>
      </LayoutGroup>

      <AnimatePresence>
        {step >= 1 && (
          <motion.div
            initial={{ opacity: 0, y: 14 }}
            animate={{ opacity: 1, y: 0 }}
            transition={{ duration: 0.45 }}
            className="mt-6"
          >
            <Aviso tono="green">
              Los tres caminos son <strong className="font-bold text-ink">hipótesis</strong>, no
              conclusiones. Se distinguen entre sí con un solo insumo: el detalle transaccional de
              Fasti cruzado con su tráfico de tickets.
            </Aviso>
          </motion.div>
        )}
      </AnimatePresence>
    </Slide>
  );
}
Caminos.steps = 2;

/* ═══════════════ 9 · ¿ESTAMOS VENDIENDO TODO LO QUE BUSCA? ════════════════ */

export function Portafolio({ step = 0 }) {
  const [filtro, setFiltro] = useState('todos');

  const universo = useMemo(
    () => [
      ...PORTAFOLIO.tradicionales.map((n) => ({ nombre: n, grupo: 'tradicional', estado: 'porConfirmar' })),
      ...PORTAFOLIO.omv.map((n) => ({ nombre: n, grupo: 'omv', estado: 'porConfirmar' })),
    ],
    []
  );

  const visibles = universo.filter((o) =>
    filtro === 'todos' ? true : filtro === 'tradicionales' ? o.grupo === 'tradicional' : o.grupo === 'omv'
  );

  return (
    <Slide seccion="Hipótesis" kicker="07 · Portafolio">
      <div className="flex items-start justify-between gap-12">
        <Reveal>
          <SlideTitle>
            ¿Fasti está vendiendo
            <br />
            <span className="text-fasti-greenDeep">todo lo que el cliente busca?</span>
          </SlideTitle>
        </Reveal>
        <Reveal delay={0.1}>
          <Lead className="max-w-[42ch] pt-2 text-right">
            Si una parte de la caída de Telcel migró a OMV, hay que comprobar si el catálogo
            habilitado en Fasti corresponde a lo que el mercado pide hoy.
          </Lead>
        </Reveal>
      </div>

      <div className="mt-8 grid flex-1 grid-cols-[1.5fr_1fr] gap-8">
        {/* Universo VSAFE */}
        <Card className="flex min-h-0 flex-col p-7">
          <div className="flex items-center justify-between gap-4">
            <div>
              <div className="text-[11px] font-black uppercase tracking-[0.16em] text-fasti-greenInk">
                Catálogo VSAFE · universo disponible
              </div>
              <div className="mt-1 text-[12px] text-ink-muted">
                {universo.length} marcas que VSAFE puede operar hoy, entre otras.
              </div>
            </div>
            <SegmentedControl
              label="Filtrar catálogo"
              value={filtro}
              onChange={setFiltro}
              options={[
                { id: 'todos', label: 'Todos' },
                { id: 'tradicionales', label: 'Tradicionales' },
                { id: 'omv', label: 'OMV / marcas' },
              ]}
            />
          </div>

          <div className="mt-5 min-h-0 flex-1 overflow-y-auto pr-1">
            <motion.div layout className="flex flex-wrap gap-2">
              <AnimatePresence mode="popLayout">
                {visibles.map((o, i) => (
                  <motion.span
                    key={o.nombre}
                    layout
                    initial={{ opacity: 0, scale: 0.94 }}
                    animate={{ opacity: 1, scale: 1 }}
                    exit={{ opacity: 0, scale: 0.94 }}
                    transition={{ duration: 0.25, delay: Math.min(i * 0.012, 0.3) }}
                    title={ESTADOS_CATALOGO.porConfirmar.desc}
                    className={`inline-flex items-center gap-2 rounded-pill border px-3 py-1.5 text-[12.5px] font-semibold ${
                      o.grupo === 'tradicional'
                        ? 'border-fasti-green/45 bg-fasti-greenMist text-fasti-greenInk'
                        : 'border-ink-line bg-white text-ink-soft'
                    }`}
                  >
                    <span aria-hidden className="text-[11px] font-black opacity-55">
                      ?
                    </span>
                    {o.nombre}
                  </motion.span>
                ))}
              </AnimatePresence>
            </motion.div>
          </div>

          <FootNote className="mt-5 border-t border-ink-line pt-4">
            No afirmamos que todos estos OMV tengan una participación relevante. Es el{' '}
            <strong className="font-bold text-ink-soft">universo disponible que debemos contrastar</strong>{' '}
            contra el catálogo Fasti.
          </FootNote>
        </Card>

        {/* Estados + pregunta */}
        <div className="flex flex-col gap-6">
          <Card className="p-7">
            <div className="text-[11px] font-black uppercase tracking-[0.16em] text-ink-soft">
              Catálogo Fasti · estado por confirmar
            </div>
            <ul className="mt-5 space-y-3.5">
              {Object.entries(ESTADOS_CATALOGO).map(([k, e]) => (
                <li key={k} className="flex gap-3.5">
                  <span
                    className={`grid h-8 w-8 shrink-0 place-items-center rounded-lg text-[15px] font-black ${
                      k === 'disponible'
                        ? 'bg-fasti-greenSoft text-fasti-greenInk'
                        : k === 'oportunidad'
                          ? 'bg-fasti-yellowSoft text-[#8A5A00]'
                          : 'bg-[#F1F4EF] text-ink-muted'
                    }`}
                  >
                    {e.simbolo}
                  </span>
                  <div className="min-w-0">
                    <div className="text-[13px] font-bold text-ink">{e.label}</div>
                    <div className="text-[11.5px] leading-snug text-ink-muted">{e.desc}</div>
                  </div>
                </li>
              ))}
            </ul>
            <div className="mt-5 rounded-2xl bg-[#F7FAF5] p-4 text-[11.5px] leading-relaxed text-ink-soft">
              Hoy <strong className="font-bold text-ink">todo el universo está en «por confirmar»</strong>:
              todavía no hemos contrastado ambos catálogos. Ése es justamente el primer entregable.
            </div>
          </Card>

          <AnimatePresence>
            {step >= 1 && (
              <motion.div
                initial={{ opacity: 0, y: 20, scale: 0.98 }}
                animate={{ opacity: 1, y: 0, scale: 1 }}
                transition={{ duration: 0.5, ease: [0.16, 1, 0.3, 1] }}
                className="flex-1"
              >
                <div className="flex h-full flex-col justify-center rounded-card border-2 border-fasti-yellow bg-fasti-yellowSoft/70 p-7">
                  <div className="text-[11px] font-black uppercase tracking-[0.16em] text-[#8A5A00]">
                    Pregunta para Fasti
                  </div>
                  <p className="mt-3 text-[1.5rem] font-black leading-[1.15] tracking-[-0.02em] text-ink">
                    ¿Actualmente cuentan con todos los operadores y OMV que sus clientes están
                    solicitando?
                  </p>
                </div>
              </motion.div>
            )}
          </AnimatePresence>
        </div>
      </div>
    </Slide>
  );
}
Portafolio.steps = 2;

/* ═════════════════════ 10 · ÁRBOL DE POSIBLES CAUSAS ══════════════════════ */

export function ArbolCausas() {
  // Abre una rama de entrada: nunca todas a la vez, pero tampoco el lienzo vacío.
  const [rama, setRama] = useState('mercado');
  const activa = ARBOL_CAUSAS.find((r) => r.id === rama) ?? null;
  const totalCausas = ARBOL_CAUSAS.reduce((n, r) => n + r.causas.length, 0);

  return (
    <Slide seccion="Hipótesis" kicker="08 · Árbol de posibles causas">
      <div className="flex items-start justify-between gap-12">
        <Reveal>
          <SlideTitle>
            Seis familias de causa,
            <br />
            <span className="text-fasti-greenDeep">una sola forma de descartarlas: medir.</span>
          </SlideTitle>
        </Reveal>
        <Reveal delay={0.1}>
          <div className="flex items-center gap-2.5 pt-3 text-[11.5px] font-semibold text-ink-muted">
            <span className="inline-block h-2.5 w-2.5 rounded-[3px] bg-fasti-red ring-2 ring-white" />
            El rojo marca únicamente síntomas críticos
          </div>
        </Reveal>
      </div>

      <div className="mt-7 grid flex-1 grid-cols-[280px_300px_1fr] items-center gap-0">
        {/* Raíz */}
        <Reveal>
          <div className="rounded-card border-2 border-fasti-greenDeep bg-fasti-greenDeep p-7 text-white shadow-lift">
            <div className="text-[10px] font-bold uppercase tracking-[0.18em] text-white/60">
              Síntoma observado
            </div>
            <div className="mt-3 text-[1.75rem] font-black leading-[1.08] tracking-[-0.025em]">
              Disminución de recargas
            </div>
            <div className="mt-4 flex items-center gap-2 text-[11px] font-semibold text-white/65">
              <Icon name="flecha" className="h-3.5 w-3.5" />
              Selecciona una rama
            </div>
          </div>
        </Reveal>

        {/* Conectores + ramas */}
        <div className="relative h-full">
          <svg
            aria-hidden
            className="pointer-events-none absolute inset-0 h-full w-full"
            viewBox="0 0 100 100"
            preserveAspectRatio="none"
          >
            {ARBOL_CAUSAS.map((r, i) => {
              const y = ((i + 0.5) / ARBOL_CAUSAS.length) * 100;
              const on = rama === r.id;
              return (
                <path
                  key={r.id}
                  d={`M0,50 C42,50 58,${y} 100,${y}`}
                  fill="none"
                  stroke={on ? '#4E9E2E' : '#DCE7D6'}
                  strokeWidth={on ? 0.9 : 0.5}
                  vectorEffect="non-scaling-stroke"
                />
              );
            })}
          </svg>

          <div className="relative flex h-full flex-col justify-center gap-2.5 py-1">
            {ARBOL_CAUSAS.map((r, i) => {
              const on = rama === r.id;
              const criticos = r.causas.filter((c) => c.critico).length;
              return (
                <motion.button
                  key={r.id}
                  type="button"
                  onClick={() => setRama(on ? null : r.id)}
                  aria-expanded={on}
                  initial={{ opacity: 0, x: -12 }}
                  animate={{ opacity: 1, x: 0 }}
                  transition={{ delay: 0.12 + i * 0.06, duration: 0.4 }}
                  className={`ml-auto flex w-[252px] shrink-0 items-center gap-3 rounded-2xl border-2 px-4 py-3 text-left transition ${
                    on
                      ? 'border-fasti-greenDeep bg-fasti-greenMist shadow-card'
                      : 'border-ink-line bg-white hover:border-fasti-green/60'
                  }`}
                >
                  <span
                    className={`grid h-9 w-9 shrink-0 place-items-center rounded-xl ${
                      on ? 'bg-fasti-greenDeep text-white' : 'bg-[#F1F4EF] text-ink-soft'
                    }`}
                  >
                    <Icon name={r.icono} className="h-[18px] w-[18px]" />
                  </span>
                  <span className="min-w-0 flex-1">
                    <span className="block text-[13.5px] font-black leading-tight tracking-tight text-ink">
                      {r.titulo}
                    </span>
                    <span className="block text-[11px] text-ink-muted">
                      {r.causas.length} posibles causas
                    </span>
                  </span>
                  {criticos > 0 && (
                    <span
                      aria-label={`${criticos} síntomas críticos`}
                      className="grid h-5 w-5 shrink-0 place-items-center rounded-full bg-fasti-redSoft text-[10px] font-black text-[#C22A10]"
                    >
                      {criticos}
                    </span>
                  )}
                </motion.button>
              );
            })}
          </div>
        </div>

        {/* Detalle de la rama */}
        <div className="h-full pl-10">
          <AnimatePresence mode="wait">
            {activa ? (
              <motion.div
                key={activa.id}
                initial={{ opacity: 0, x: 18 }}
                animate={{ opacity: 1, x: 0 }}
                exit={{ opacity: 0, x: -12 }}
                transition={{ duration: 0.35, ease: [0.16, 1, 0.3, 1] }}
                className="h-full"
              >
                <Card accent="green" className="flex h-full flex-col p-8">
                  <div className="flex items-center gap-4">
                    <span className="grid h-12 w-12 place-items-center rounded-xl bg-fasti-greenDeep text-white">
                      <Icon name={activa.icono} className="h-6 w-6" />
                    </span>
                    <div>
                      <div className="text-[10px] font-bold uppercase tracking-[0.18em] text-ink-muted">
                        Rama
                      </div>
                      <div className="text-[1.75rem] font-black leading-none tracking-[-0.025em] text-ink">
                        {activa.titulo}
                      </div>
                    </div>
                  </div>

                  <ul className="mt-7 grid flex-1 content-start grid-cols-2 gap-x-8 gap-y-3.5">
                    {activa.causas.map((c, i) => (
                      <motion.li
                        key={c.texto}
                        initial={{ opacity: 0, y: 8 }}
                        animate={{ opacity: 1, y: 0 }}
                        transition={{ delay: 0.06 + i * 0.05, duration: 0.3 }}
                        className="flex items-start gap-2.5"
                      >
                        <span
                          aria-hidden
                          className={`mt-[7px] h-2 w-2 shrink-0 rounded-[3px] ${
                            c.critico ? 'bg-fasti-red' : 'bg-fasti-green'
                          }`}
                        />
                        <span
                          className={`text-[14px] leading-snug ${
                            c.critico ? 'font-bold text-ink' : 'font-medium text-ink-soft'
                          }`}
                        >
                          {c.texto}
                          {c.critico && (
                            <span className="ml-2 rounded-pill bg-fasti-redSoft px-2 py-0.5 text-[9.5px] font-black uppercase tracking-wider text-[#C22A10]">
                              crítico
                            </span>
                          )}
                        </span>
                      </motion.li>
                    ))}
                  </ul>

                  <FootNote className="mt-auto border-t border-ink-line pt-4">
                    Ninguna de estas causas está confirmada. Se enumeran para poder descartarlas
                    con datos, una por una.
                  </FootNote>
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
                <div className="max-w-[34ch] text-center">
                  <Icon name="lupa" className="mx-auto h-9 w-9 text-ink-line" stroke={1.4} />
                  <p className="mt-4 text-[15px] font-semibold leading-relaxed text-ink-muted">
                    Abrimos una rama a la vez.
                    <br />
                    Ver las {totalCausas} causas juntas no ayuda a decidir.
                  </p>
                </div>
              </motion.div>
            )}
          </AnimatePresence>
        </div>
      </div>
    </Slide>
  );
}
