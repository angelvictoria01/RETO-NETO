import React, { useState } from 'react';
import { motion, AnimatePresence } from 'framer-motion';
import {
  Bar,
  BarChart,
  CartesianGrid,
  Cell,
  LabelList,
  ResponsiveContainer,
  Tooltip as RTooltip,
  XAxis,
  YAxis,
} from 'recharts';
import { Slide } from '../components/Slide.jsx';
import {
  Aviso,
  Card,
  ChartTooltip,
  Counter,
  FootNote,
  Icon,
  Kicker,
  Legend,
  Lead,
  Reveal,
  SlideTitle,
  SourceTag,
} from '../components/ui.jsx';
import {
  ADVERTENCIA_METODOLOGICA,
  BAIT_IFT,
  BAIT_WALMEX,
  CRECIMIENTO_OMV,
  CRECIMIENTO_OMV_PCT,
  DESGLOSE_OMV,
  MERCADO_TOTAL_LINEAS,
  PARTICIPACION_MERCADO,
} from '../data/mock.js';

const FUENTE_IFT =
  'Fuente: IFT, «Análisis sobre el mercado de Operadores Móviles Virtuales en México 2025». Información 2024 correspondiente al tercer trimestre.';

/* ══════════════════ 4 · EL MERCADO YA NO ES EL MISMO ═══════════════════════ */

export function Mercado({ step = 0 }) {
  const [expandido, setExpandido] = useState(false);
  const [hover, setHover] = useState(null);
  const abierto = expandido || step >= 2;

  const leyenda = PARTICIPACION_MERCADO.map((o) => ({
    id: o.id,
    label: o.nombre,
    color: o.color,
    valor: `${o.valor.toLocaleString('es-MX', { minimumFractionDigits: 2 })}%`,
  }));

  return (
    <Slide seccion="El mercado" kicker="02 · Contexto de mercado">
      <div className="flex items-start justify-between gap-14">
        <Reveal>
          <SlideTitle>
            El mercado ya no
            <br />
            <span className="text-fasti-greenDeep">es el mismo.</span>
          </SlideTitle>
        </Reveal>

        <Reveal delay={0.1}>
          <Card className="flex items-center gap-6 px-7 py-5">
            <div>
              <div className="text-[11px] font-bold uppercase tracking-[0.12em] text-ink-muted">
                Total de líneas móviles · México
              </div>
              <div className="mt-1 flex items-baseline gap-2">
                <span className="text-[2.6rem] font-black leading-none tracking-[-0.03em] text-ink">
                  <Counter value={MERCADO_TOTAL_LINEAS} decimals={1} />
                </span>
                <span className="text-[15px] font-bold text-ink-soft">millones</span>
              </div>
            </div>
            <span aria-hidden className="h-12 w-px bg-ink-line" />
            <div className="flex flex-col gap-2">
              <SourceTag origen="publico" size="xs" />
              <span className="text-[11px] font-semibold text-ink-muted">Corte 3T 2024</span>
            </div>
          </Card>
        </Reveal>
      </div>

      {/* ── Barra de participación 100% apilada ──────────────────────────── */}
      <div className="mt-10">
        <div className="mb-3 flex items-end justify-between">
          <Kicker>Participación por operador · % de líneas móviles</Kicker>
          <button
            type="button"
            onClick={() => setExpandido((v) => !v)}
            className={`inline-flex items-center gap-2 rounded-pill border px-4 py-2 text-[12px] font-bold transition ${
              abierto
                ? 'border-series-omv bg-series-omv text-white'
                : 'border-ink-line bg-white text-ink-soft hover:border-series-omv hover:text-series-omv'
            }`}
            style={abierto ? { background: '#B93D0B', borderColor: '#B93D0B' } : undefined}
          >
            <Icon name="lupa" className="h-4 w-4" />
            {abierto ? 'Contraer categoría OMV' : 'Expandir la categoría OMV'}
          </button>
        </div>

        <div
          className="flex h-[104px] w-full gap-[3px] overflow-hidden"
          onMouseLeave={() => setHover(null)}
        >
          {PARTICIPACION_MERCADO.map((o) => {
            const esOmv = o.id === 'omv';
            const dim = hover && hover !== o.id;
            return (
              <motion.div
                key={o.id}
                layout
                onMouseEnter={() => setHover(o.id)}
                animate={{ opacity: dim ? 0.45 : 1 }}
                transition={{ layout: { duration: 0.65, ease: [0.16, 1, 0.3, 1] }, opacity: { duration: 0.2 } }}
                style={{ flexGrow: o.valor, flexBasis: 0 }}
                className="relative flex min-w-0 gap-[3px]"
              >
                {esOmv && abierto ? (
                  DESGLOSE_OMV.map((sub, si) => (
                    <motion.div
                      key={sub.id}
                      layout
                      initial={{ opacity: 0 }}
                      animate={{ opacity: 1 }}
                      transition={{ delay: 0.15 + si * 0.1, duration: 0.45 }}
                      style={{
                        flexGrow: sub.participacionOmv,
                        flexBasis: 0,
                        background: si === 0 ? '#B93D0B' : '#E0A78E',
                      }}
                      className="relative min-w-0 rounded-[4px]"
                    >
                      <div className="absolute inset-x-0 bottom-2 px-1 text-center">
                        <div
                          className={`truncate text-[11px] font-black leading-tight ${
                            si === 0 ? 'text-white' : 'text-[#5A2408]'
                          }`}
                        >
                          {si === 0 ? sub.nombre : 'Resto'}
                        </div>
                        <div
                          className={`tnum text-[10px] font-bold leading-tight ${
                            si === 0 ? 'text-white/85' : 'text-[#5A2408]/80'
                          }`}
                        >
                          {sub.participacionOmv}%
                        </div>
                      </div>
                    </motion.div>
                  ))
                ) : (
                  <div
                    className="relative min-w-0 flex-1 rounded-[4px]"
                    style={{ background: o.color }}
                  >
                    <div className="absolute inset-x-0 bottom-2.5 px-2 text-center">
                      <div className="truncate text-[12px] font-black leading-tight text-white">
                        {o.id === 'movistar' ? 'Movistar' : o.nombre}
                      </div>
                      <div className="tnum text-[13px] font-black text-white/95">
                        {o.valor.toLocaleString('es-MX', { minimumFractionDigits: 2 })}%
                      </div>
                    </div>
                    {o.expandible && !abierto && (
                      <span className="absolute right-2 top-2 rounded-full bg-white/25 px-2 py-0.5 text-[9px] font-bold uppercase tracking-wider text-white">
                        expandible
                      </span>
                    )}
                  </div>
                )}
              </motion.div>
            );
          })}
        </div>

        <Legend items={leyenda} className="mt-5" activo={hover} onHover={setHover} />

        <AnimatePresence>
          {abierto && (
            <motion.div
              initial={{ opacity: 0, y: 14 }}
              animate={{ opacity: 1, y: 0 }}
              exit={{ opacity: 0, y: 8 }}
              transition={{ duration: 0.45, ease: [0.16, 1, 0.3, 1] }}
              className="mt-6 grid grid-cols-3 gap-5"
            >
              {[
                {
                  dato: `${(MERCADO_TOTAL_LINEAS * (PARTICIPACION_MERCADO[3].valor / 100)).toFixed(2)} M`,
                  titulo: 'Líneas en la categoría OMV',
                  texto: 'Equivale a más que Movistar y casi tanto como AT&T.',
                },
                {
                  dato: `${DESGLOSE_OMV[0].participacionOmv}%`,
                  titulo: 'Lo concentra BAIT',
                  texto: 'Un solo jugador explica la mayor parte de la categoría.',
                },
                {
                  dato: `${DESGLOSE_OMV[1].participacionOmv}%`,
                  titulo: 'Se reparte entre el resto',
                  texto: 'Decenas de marcas pequeñas compitiendo por el mismo cliente.',
                },
              ].map((c, i) => (
                <motion.div
                  key={c.titulo}
                  initial={{ opacity: 0, y: 10 }}
                  animate={{ opacity: 1, y: 0 }}
                  transition={{ delay: 0.08 + i * 0.09, duration: 0.4 }}
                >
                  <Card className="flex items-center gap-5 p-5">
                    <span className="tnum shrink-0 text-[1.7rem] font-black leading-none tracking-[-0.03em] text-ink">
                      {c.dato}
                    </span>
                    <span aria-hidden className="h-9 w-px shrink-0 bg-ink-line" />
                    <span className="min-w-0">
                      <span className="block text-[12.5px] font-bold leading-tight text-ink">
                        {c.titulo}
                      </span>
                      <span className="mt-0.5 block text-[11.5px] leading-snug text-ink-muted">
                        {c.texto}
                      </span>
                    </span>
                  </Card>
                </motion.div>
              ))}
            </motion.div>
          )}
        </AnimatePresence>
      </div>

      {/* ── Mensaje y lectura ────────────────────────────────────────────── */}
      <div className="mt-auto grid grid-cols-[1.25fr_1fr] items-end gap-12 pt-8">
        <AnimatePresence mode="wait">
          {step >= 1 ? (
            <motion.div
              key="mensaje"
              initial={{ opacity: 0, y: 16 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ duration: 0.5, ease: [0.16, 1, 0.3, 1] }}
            >
              <p className="text-[2.05rem] font-bold leading-[1.15] tracking-[-0.02em] text-ink">
                Telcel sigue siendo el líder,
                <br />
                <span className="text-fasti-greenDeep">pero el mercado se está pulverizando.</span>
              </p>
              <Lead className="mt-4">
                Uno de cada siete usuarios móviles del país ya está en un operador virtual. La
                categoría «OMV» dejó de ser una fila residual del reporte.
              </Lead>
            </motion.div>
          ) : (
            <motion.div key="hint" initial={{ opacity: 0 }} animate={{ opacity: 1 }}>
              <Lead>
                Cuatro bloques concentran la totalidad de las líneas móviles del país. El cuarto
                bloque no es un operador: es una categoría completa.
              </Lead>
            </motion.div>
          )}
        </AnimatePresence>

        <div className="justify-self-end text-right">
          <FootNote className="max-w-[46ch]">{FUENTE_IFT}</FootNote>
        </div>
      </div>
    </Slide>
  );
}
Mercado.steps = 3;

/* ═════════════════ 5 · LOS OMV DEJARON DE SER MARGINALES ═══════════════════ */

export function CrecimientoOmv({ step = 0 }) {
  const data = CRECIMIENTO_OMV.map((d) => ({ ...d, esFinal: d.periodo === '3T 2024' }));

  return (
    <Slide seccion="El mercado" kicker="03 · Crecimiento OMV">
      <Reveal>
        <SlideTitle>
          Los OMV dejaron
          <br />
          <span className="text-fasti-greenDeep">de ser marginales.</span>
        </SlideTitle>
      </Reveal>

      <div className="mt-9 grid flex-1 grid-cols-[1fr_1.15fr] items-center gap-16">
        <div>
          <Reveal delay={0.1}>
            <div className="text-[11px] font-bold uppercase tracking-[0.16em] text-ink-muted">
              Líneas móviles de telefonía atendidas por OMV
            </div>
          </Reveal>

          <div className="mt-7 space-y-7">
            {CRECIMIENTO_OMV.map((d, i) => (
              <Reveal key={d.periodo} delay={0.18 + i * 0.14}>
                <div className="flex items-end gap-5">
                  <div className="w-[92px] shrink-0 pb-2 text-[13px] font-bold uppercase tracking-[0.1em] text-ink-muted">
                    {d.etiqueta}
                  </div>
                  <div className="flex items-baseline gap-2">
                    <span
                      className={`text-[4.2rem] font-black leading-[0.85] tracking-[-0.04em] ${
                        i === 1 ? 'text-fasti-greenDeep' : 'text-ink-soft'
                      }`}
                    >
                      <Counter value={d.lineas} decimals={2} duration={1.5} />
                    </span>
                    <span className="text-[15px] font-bold text-ink-soft">millones</span>
                  </div>
                </div>
              </Reveal>
            ))}
          </div>

          <AnimatePresence>
            {step >= 1 && (
              <motion.div
                initial={{ opacity: 0, y: 18 }}
                animate={{ opacity: 1, y: 0 }}
                transition={{ duration: 0.55, ease: [0.16, 1, 0.3, 1] }}
                className="mt-9"
              >
                <div className="inline-flex items-center gap-5 rounded-card border-2 border-fasti-green bg-fasti-greenMist px-7 py-5">
                  <Icon name="grafica" className="h-7 w-7 text-fasti-greenDeep" stroke={2} />
                  <div>
                    <div className="text-[11px] font-bold uppercase tracking-[0.14em] text-fasti-greenInk">
                      Crecimiento aproximado
                    </div>
                    <div className="text-[3.1rem] font-black leading-none tracking-[-0.03em] text-fasti-greenDeep">
                      <Counter value={CRECIMIENTO_OMV_PCT} decimals={1} prefix="+" suffix="%" />
                    </div>
                  </div>
                </div>
              </motion.div>
            )}
          </AnimatePresence>

          <Reveal delay={0.5}>
            <div className="mt-7 flex items-center gap-3">
              <SourceTag origen="publico" />
              <span className="text-[12px] text-ink-muted">2022 → 3T 2024</span>
            </div>
          </Reveal>
        </div>

        {/* Comparativo de barras — una sola serie, sin leyenda, con etiqueta directa */}
        <Card className="p-7">
          <div className="mb-4 flex items-center justify-between">
            <div className="text-[12px] font-bold uppercase tracking-[0.12em] text-ink-soft">
              Líneas OMV · millones
            </div>
            <SourceTag origen="publico" size="xs" />
          </div>
          <div className="h-[330px] w-full">
            <ResponsiveContainer width="100%" height="100%">
              <BarChart data={data} margin={{ top: 28, right: 12, bottom: 8, left: 4 }} barCategoryGap="34%">
                <CartesianGrid stroke="#EDF2EA" vertical={false} />
                <XAxis
                  dataKey="etiqueta"
                  tickLine={false}
                  axisLine={{ stroke: '#E3EADF' }}
                  tick={{ fill: '#4B5A46', fontSize: 13, fontWeight: 700 }}
                  dy={6}
                />
                <YAxis
                  tickLine={false}
                  axisLine={false}
                  tick={{ fill: '#7C8A78', fontSize: 12 }}
                  width={34}
                  domain={[0, 24]}
                />
                <RTooltip
                  cursor={{ fill: 'rgba(107,194,72,0.07)' }}
                  content={<ChartTooltip formatter={(v) => `${v} millones`} />}
                />
                <Bar dataKey="lineas" name="Líneas OMV" radius={[6, 6, 0, 0]} isAnimationActive>
                  {data.map((d) => (
                    <Cell key={d.periodo} fill={d.esFinal ? '#4E9E2E' : '#B7DCA5'} />
                  ))}
                  <LabelList
                    dataKey="lineas"
                    position="top"
                    offset={10}
                    className="tnum"
                    fill="#1D2B18"
                    fontSize={17}
                    fontWeight={800}
                  />
                </Bar>
              </BarChart>
            </ResponsiveContainer>
          </div>
          <p className="mt-3 text-[12.5px] leading-relaxed text-ink-soft">
            En menos de dos años prácticamente se duplicó el número de líneas de telefonía
            atendidas por OMV.
          </p>
        </Card>
      </div>

      <FootNote className="mt-6">{FUENTE_IFT}</FootNote>
    </Slide>
  );
}
CrecimientoOmv.steps = 2;

/* ══════════════════════════ 6 · EL EFECTO BAIT ═════════════════════════════ */

export function EfectoBait({ step = 0 }) {
  return (
    <Slide seccion="El mercado" kicker="04 · El efecto BAIT">
      <div className="flex items-start justify-between gap-12">
        <Reveal>
          <SlideTitle>
            BAIT cambió la escala
            <br />
            <span className="text-fasti-greenDeep">del mercado OMV.</span>
          </SlideTitle>
        </Reveal>
        <Reveal delay={0.1}>
          <Lead className="max-w-[40ch] pt-2 text-right">
            Dos fuentes públicas describen el mismo fenómeno con métricas distintas. Las
            presentamos por separado, a propósito.
          </Lead>
        </Reveal>
      </div>

      <div className="mt-9 grid flex-1 grid-cols-2 items-stretch gap-8">
        {/* Tarjeta IFT */}
        <Reveal delay={0.16}>
          <Card accent="green" className="flex h-full flex-col p-8">
            <div className="flex items-center justify-between">
              <div className="text-[11px] font-black uppercase tracking-[0.16em] text-fasti-greenInk">
                IFT · Líneas
              </div>
              <SourceTag origen="publico" size="xs" />
            </div>

            <div className="mt-7">
              <div className="text-[12px] font-bold uppercase tracking-[0.1em] text-ink-muted">
                {BAIT_IFT.metrica} · {BAIT_IFT.corte}
              </div>
              <div className="mt-2 flex items-baseline gap-2.5">
                <span className="text-[5rem] font-black leading-[0.85] tracking-[-0.045em] text-ink">
                  <Counter value={BAIT_IFT.valor} decimals={1} />
                </span>
                <span className="text-[17px] font-bold text-ink-soft">millones</span>
              </div>
              <div className="mt-1 text-[12px] text-ink-muted">aproximadamente</div>
            </div>

            <div className="mt-8 rounded-2xl bg-fasti-greenMist p-5">
              <div className="flex items-baseline justify-between">
                <span className="text-[12px] font-bold uppercase tracking-[0.1em] text-fasti-greenInk">
                  Participación dentro de líneas OMV
                </span>
                <span className="tnum text-[2rem] font-black leading-none text-fasti-greenDeep">
                  <Counter value={BAIT_IFT.participacionOmv} decimals={2} suffix="%" />
                </span>
              </div>
              <div className="mt-3 h-2.5 w-full overflow-hidden rounded-pill bg-white">
                <motion.div
                  initial={{ width: 0 }}
                  animate={{ width: `${BAIT_IFT.participacionOmv}%` }}
                  transition={{ duration: 1.2, delay: 0.4, ease: [0.16, 1, 0.3, 1] }}
                  className="h-full rounded-pill"
                  style={{ background: '#B93D0B' }}
                />
              </div>
            </div>

            <FootNote className="mt-auto pt-6">{BAIT_IFT.fuente}</FootNote>
          </Card>
        </Reveal>

        {/* Tarjeta Walmex */}
        <Reveal delay={0.26}>
          <Card className="flex h-full flex-col p-8">
            <div className="flex items-center justify-between">
              <div className="text-[11px] font-black uppercase tracking-[0.16em] text-ink-soft">
                Walmex · Usuarios activos
              </div>
              <SourceTag origen="publico" size="xs" />
            </div>

            <div className="mt-7">
              <div className="text-[12px] font-bold uppercase tracking-[0.1em] text-ink-muted">
                {BAIT_WALMEX.metrica} · {BAIT_WALMEX.corte}
              </div>
              <div className="mt-2 flex items-baseline gap-2.5">
                <span className="text-[5rem] font-black leading-[0.85] tracking-[-0.045em] text-ink">
                  <Counter value={BAIT_WALMEX.valor} decimals={1} />
                </span>
                <span className="text-[17px] font-bold text-ink-soft">millones</span>
              </div>
              <div className="mt-1 text-[12px] text-ink-muted">reportados por la compañía</div>
            </div>

            <div className="mt-8 grid grid-cols-2 gap-4">
              <div className="rounded-2xl border border-ink-line p-4">
                <div className="text-[11px] font-bold uppercase tracking-[0.1em] text-ink-muted">
                  Crecimiento anual
                </div>
                <div className="tnum mt-1 text-[1.9rem] font-black leading-none text-ink">
                  <Counter value={BAIT_WALMEX.crecimientoAnual} prefix="+" suffix="%" />
                </div>
              </div>
              <div className="rounded-2xl border border-ink-line p-4">
                <div className="text-[11px] font-bold uppercase tracking-[0.1em] text-ink-muted">
                  Ingresos trimestrales
                </div>
                <div className="tnum mt-1 text-[1.9rem] font-black leading-none text-ink">
                  $<Counter value={BAIT_WALMEX.ingresoTrimestral} decimals={1} />
                  <span className="ml-1 text-[13px] font-bold text-ink-soft">mil M MXN</span>
                </div>
              </div>
            </div>

            <FootNote className="mt-auto pt-6">{BAIT_WALMEX.fuente}</FootNote>
          </Card>
        </Reveal>
      </div>

      {/* Advertencia metodológica — siempre visible, no es un extra */}
      <Reveal delay={0.36}>
        <Aviso titulo="Advertencia metodológica" className="mt-7">
          {ADVERTENCIA_METODOLOGICA}
        </Aviso>
      </Reveal>

      <AnimatePresence>
        {step >= 1 && (
          <motion.div
            initial={{ opacity: 0, y: 16 }}
            animate={{ opacity: 1, y: 0 }}
            transition={{ duration: 0.5 }}
            className="mt-5"
          >
            <p className="text-center text-[1.35rem] font-semibold leading-snug tracking-[-0.01em] text-ink">
              El crecimiento de nuevos modelos móviles{' '}
              <span className="text-fasti-greenDeep">
                puede estar redistribuyendo una parte del consumo
              </span>{' '}
              que anteriormente pertenecía a operadores tradicionales.
            </p>
          </motion.div>
        )}
      </AnimatePresence>
    </Slide>
  );
}
EfectoBait.steps = 2;

/* ═════════════════════════ 7 · EL PUENTE LÓGICO ════════════════════════════ */

export function Puente({ step = 0 }) {
  return (
    <Slide seccion="Del mercado a Fasti" kicker="05 · La pregunta que sigue">
      <div className="flex flex-1 flex-col items-center justify-center">
        <Reveal>
          <p className="max-w-[26ch] text-center text-[3.2rem] font-bold leading-[1.08] tracking-[-0.03em] text-ink-soft">
            El mercado mexicano
            <span className="text-ink"> sí está cambiando.</span>
          </p>
        </Reveal>

        <AnimatePresence>
          {step >= 1 && (
            <motion.div
              initial={{ opacity: 0, y: 26 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ duration: 0.6, ease: [0.16, 1, 0.3, 1] }}
              className="mt-12 flex flex-col items-center"
            >
              <div
                aria-hidden
                className="h-14 w-px"
                style={{ background: 'linear-gradient(180deg,#E3EADF,#6BC248)' }}
              />
              <p className="mt-10 max-w-[30ch] text-center text-[3.4rem] font-black leading-[1.05] tracking-[-0.035em] text-ink">
                Pero eso no demuestra
                <br />
                <span className="text-fasti-greenDeep">por sí solo</span> por qué
                <br />
                cayó Fasti.
              </p>
            </motion.div>
          )}
        </AnimatePresence>

        <AnimatePresence>
          {step >= 2 && (
            <motion.div
              initial={{ opacity: 0, y: 18 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ duration: 0.55 }}
              className="mt-12 grid max-w-[980px] grid-cols-3 gap-5"
            >
              {[
                { t: 'Correlación no es causa', d: 'Que el mercado se mueva no prueba que sea la razón de esta caída.' },
                { t: 'La red no es homogénea', d: 'Un efecto de mercado cae parejo. Uno de ejecución se dispersa entre tiendas.' },
                { t: 'Falta el dato propio', d: 'La respuesta está en las transacciones de Fasti, no en el promedio nacional.' },
              ].map((c, i) => (
                <motion.div
                  key={c.t}
                  initial={{ opacity: 0, y: 14 }}
                  animate={{ opacity: 1, y: 0 }}
                  transition={{ delay: 0.1 + i * 0.1, duration: 0.45 }}
                >
                  <Card className="h-full p-5">
                    <div className="text-[14px] font-bold tracking-tight text-ink">{c.t}</div>
                    <p className="mt-1.5 text-[12.5px] leading-relaxed text-ink-soft">{c.d}</p>
                  </Card>
                </motion.div>
              ))}
            </motion.div>
          )}
        </AnimatePresence>
      </div>
    </Slide>
  );
}
Puente.steps = 3;
