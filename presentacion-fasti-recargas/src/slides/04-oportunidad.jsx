import React, { useEffect, useMemo, useRef, useState } from 'react';
import { motion, AnimatePresence } from 'framer-motion';
import {
  Area,
  AreaChart,
  CartesianGrid,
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
  InfoDot,
  Kicker,
  KpiCard,
  Lead,
  Legend,
  Reveal,
  SegmentedControl,
  SlideTitle,
  SourceTag,
  fmtEntero,
  fmtMoneda,
} from '../components/ui.jsx';
import {
  ALERTAS_DEMO,
  CAUSAS_DIAGNOSTICO,
  CURVA_DIA_DEMO,
  DASHBOARD_KPIS,
  ESTADO,
  OPERADORES_FILTRO,
  PALANCAS,
  PENETRACION_EJEMPLO,
  TIENDAS_DEMO,
} from '../data/mock.js';

/* ═════════════════ 11 · DE VENTA REACTIVA A CATEGORÍA ═════════════════════ */

const FLUJO_REACTIVO = ['Cliente pide recarga', 'Cajero procesa', 'Venta'];
const FLUJO_PROACTIVO = [
  'Cliente compra',
  'Recordatorio POS',
  'Cajero ofrece',
  'Recarga',
  'Medición',
  'Meta',
  'Monitoreo',
  'Retroalimentación',
];

function Paso({ texto, tono = 'neutral', indice }) {
  const estilos =
    tono === 'verde'
      ? 'border-fasti-green bg-fasti-greenMist text-fasti-greenInk'
      : tono === 'amarillo'
        ? 'border-fasti-yellow bg-fasti-yellowSoft text-[#8A5A00]'
        : 'border-ink-line bg-white text-ink-soft';
  return (
    <div
      className={`flex shrink-0 items-center gap-2 rounded-pill border-2 px-4 py-2.5 text-[13px] font-bold ${estilos}`}
    >
      {indice != null && (
        <span className="tnum text-[10px] font-black opacity-50">{String(indice).padStart(2, '0')}</span>
      )}
      {texto}
    </div>
  );
}

export function ReactivaProactiva({ step = 0 }) {
  return (
    <Slide seccion="La oportunidad" kicker="09 · De reactiva a administrada">
      <Reveal>
        <SlideTitle>
          Hoy la recarga es principalmente
          <br />
          <span className="text-ink-muted">una venta reactiva.</span>
        </SlideTitle>
      </Reveal>

      <div className="mt-10 flex flex-1 flex-col justify-center gap-12">
        {/* Flujo actual */}
        <div>
          <Kicker className="!text-ink-muted">Modelo actual</Kicker>
          <div className="mt-4 flex flex-wrap items-center gap-3">
            {FLUJO_REACTIVO.map((p, i) => (
              <React.Fragment key={p}>
                {i > 0 && <Icon name="flecha" className="h-4 w-4 shrink-0 text-ink-line" />}
                <Reveal delay={0.1 + i * 0.1}>
                  <Paso texto={p} />
                </Reveal>
              </React.Fragment>
            ))}
            <Reveal delay={0.45}>
              <span className="ml-4 text-[12.5px] italic text-ink-muted">
                La venta ocurre sólo si el cliente la inicia.
              </span>
            </Reveal>
          </div>
        </div>

        {/* Transformación */}
        <AnimatePresence>
          {step >= 1 && (
            <motion.div
              initial={{ opacity: 0, scaleX: 0.6 }}
              animate={{ opacity: 1, scaleX: 1 }}
              transition={{ duration: 0.6, ease: [0.16, 1, 0.3, 1] }}
              className="flex items-center gap-6"
            >
              <div className="flex items-center gap-4 rounded-pill border-2 border-fasti-greenDeep bg-white px-7 py-3.5 shadow-card">
                <span className="text-[15px] font-black uppercase tracking-[0.12em] text-ink-muted">
                  Reactiva
                </span>
                <motion.span
                  animate={{ x: [0, 6, 0] }}
                  transition={{ duration: 1.8, repeat: Infinity, ease: 'easeInOut' }}
                  className="text-fasti-greenDeep"
                >
                  <Icon name="flecha" className="h-5 w-5" stroke={2.4} />
                </motion.span>
                <span className="text-[15px] font-black uppercase tracking-[0.12em] text-fasti-greenDeep">
                  Proactiva
                </span>
              </div>
              <div
                aria-hidden
                className="h-px flex-1"
                style={{ background: 'linear-gradient(90deg,#DCE7D6,#6BC248)' }}
              />
            </motion.div>
          )}
        </AnimatePresence>

        {/* Flujo propuesto */}
        <AnimatePresence>
          {step >= 2 && (
            <motion.div initial={{ opacity: 0 }} animate={{ opacity: 1 }}>
              <Kicker>Proponemos convertirla en una categoría administrada</Kicker>
              <div className="mt-4 flex flex-wrap items-center gap-2.5">
                {FLUJO_PROACTIVO.map((p, i) => (
                  <React.Fragment key={p}>
                    {i > 0 && (
                      <motion.span
                        initial={{ opacity: 0 }}
                        animate={{ opacity: 1 }}
                        transition={{ delay: 0.06 + i * 0.08 }}
                      >
                        <Icon name="flecha" className="h-4 w-4 shrink-0 text-fasti-green" />
                      </motion.span>
                    )}
                    <motion.div
                      initial={{ opacity: 0, y: 12 }}
                      animate={{ opacity: 1, y: 0 }}
                      transition={{ delay: 0.06 + i * 0.08, duration: 0.4 }}
                    >
                      <Paso texto={p} indice={i + 1} tono={i === 1 || i === 2 ? 'amarillo' : 'verde'} />
                    </motion.div>
                  </React.Fragment>
                ))}
              </div>
              <Lead className="mt-6">
                La diferencia no está en la tecnología: la transacción ya funciona. Está en que la
                categoría tenga dueño, meta y seguimiento, como cualquier otra del piso de venta.
              </Lead>
            </motion.div>
          )}
        </AnimatePresence>
      </div>
    </Slide>
  );
}
ReactivaProactiva.steps = 3;

/* ══════════════════════ 12 · PALANCAS COMERCIALES ═════════════════════════ */

export function Palancas() {
  const [abierta, setAbierta] = useState(null);

  return (
    <Slide seccion="La oportunidad" kicker="10 · Palancas comerciales">
      <div className="flex items-start justify-between gap-12">
        <Reveal>
          <SlideTitle>
            Cuatro palancas
            <br />
            <span className="text-fasti-greenDeep">que sí están bajo control de Fasti.</span>
          </SlideTitle>
        </Reveal>
        <Reveal delay={0.1}>
          <Lead className="max-w-[38ch] pt-2 text-right">
            El mercado no se negocia. Estas cuatro sí, y se pueden medir por separado en el piloto.
          </Lead>
        </Reveal>
      </div>

      <div className="mt-9 grid flex-1 grid-cols-4 gap-6">
        {PALANCAS.map((p, i) => {
          const on = abierta === p.id;
          const amarilla = p.acento === 'yellow';
          return (
            <motion.button
              key={p.id}
              type="button"
              onClick={() => setAbierta(on ? null : p.id)}
              aria-expanded={on}
              initial={{ opacity: 0, y: 24 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ delay: 0.12 + i * 0.09, duration: 0.5, ease: [0.16, 1, 0.3, 1] }}
              className={`group flex flex-col overflow-hidden rounded-card border-2 bg-white p-7 text-left shadow-card transition-colors ${
                on
                  ? amarilla
                    ? 'border-fasti-yellow'
                    : 'border-fasti-greenDeep'
                  : 'border-ink-line hover:border-fasti-green/55'
              }`}
            >
              <div className="flex items-start justify-between">
                <span
                  className={`text-[2.6rem] font-black leading-none tracking-[-0.04em] ${
                    on ? (amarilla ? 'text-fasti-yellow' : 'text-fasti-greenDeep') : 'text-[#E8EFE4]'
                  }`}
                >
                  {p.numero}
                </span>
                <span
                  className={`grid h-10 w-10 place-items-center rounded-xl transition ${
                    on
                      ? amarilla
                        ? 'bg-fasti-yellow text-ink'
                        : 'bg-fasti-greenDeep text-white'
                      : 'bg-[#F1F4EF] text-ink-soft'
                  }`}
                >
                  <Icon
                    name={
                      p.id === 'visibilidad'
                        ? 'megafono'
                        : p.id === 'ofrecimiento'
                          ? 'caja'
                          : p.id === 'incentivos'
                            ? 'meta'
                            : 'portafolio'
                    }
                    className="h-5 w-5"
                  />
                </span>
              </div>

              <div className="mt-5 text-[1.3rem] font-black leading-[1.12] tracking-[-0.02em] text-ink">
                {p.titulo}
              </div>
              <div className="mt-1.5 text-[12px] leading-snug text-ink-muted">{p.subtitulo}</div>

              <AnimatePresence initial={false}>
                {on && (
                  <motion.div
                    initial={{ opacity: 0, height: 0 }}
                    animate={{ opacity: 1, height: 'auto' }}
                    exit={{ opacity: 0, height: 0 }}
                    transition={{ duration: 0.38, ease: [0.16, 1, 0.3, 1] }}
                    className="overflow-hidden"
                  >
                    <ul className="mt-5 space-y-2 border-t border-ink-line pt-5">
                      {p.items.map((it) => (
                        <li key={it} className="flex items-start gap-2 text-[12.5px] leading-snug text-ink-soft">
                          <Icon
                            name="check"
                            className={`mt-[3px] h-3.5 w-3.5 shrink-0 ${
                              amarilla ? 'text-[#8A5A00]' : 'text-fasti-greenDeep'
                            }`}
                            stroke={2.5}
                          />
                          {it}
                        </li>
                      ))}
                    </ul>

                    {p.ejemplo && (
                      <div
                        className={`mt-5 rounded-2xl p-4 ${
                          amarilla ? 'bg-fasti-yellowSoft' : 'bg-fasti-greenMist'
                        }`}
                      >
                        <div className="text-[9.5px] font-black uppercase tracking-[0.16em] text-ink-muted">
                          Ejemplo
                        </div>
                        <div className="mt-1.5 text-[14px] font-bold leading-snug text-ink">
                          {p.id === 'ofrecimiento' ? `«${p.ejemplo}»` : p.ejemplo}
                        </div>
                        <div className="mt-2 text-[10.5px] leading-snug text-ink-muted">
                          {p.notaEjemplo}
                        </div>
                      </div>
                    )}
                  </motion.div>
                )}
              </AnimatePresence>

              {!on && (
                <div className="mt-auto flex items-center gap-2 pt-6 text-[11px] font-bold uppercase tracking-[0.1em] text-ink-muted transition group-hover:text-fasti-greenDeep">
                  Desplegar
                  <Icon name="flecha" className="h-3.5 w-3.5" />
                </div>
              )}
            </motion.button>
          );
        })}
      </div>
    </Slide>
  );
}

/* ═══════════════════ 13 · CENTRO DE MONITOREO COMERCIAL ═══════════════════ */

const fmtKpi = (k) => {
  if (k.formato === 'moneda') return fmtMoneda(k.valor);
  if (k.formato === 'porcentaje') return `${k.valor.toFixed(1)}%`;
  if (k.formato === 'porcentaje2') return `${k.valor.toFixed(2)}%`;
  return fmtEntero(k.valor);
};

function Semaforo({ estado }) {
  const e = ESTADO[estado];
  return (
    <span
      className="inline-flex items-center gap-1.5 rounded-pill px-2.5 py-1 text-[10.5px] font-black uppercase tracking-[0.06em]"
      style={{ background: e.bg, color: e.color }}
    >
      <span aria-hidden className="text-[8px]">
        {e.icon}
      </span>
      {estado === 'ok' ? 'Esperado' : estado === 'alerta' ? 'Desviación' : 'Revisar'}
    </span>
  );
}

export function Monitoreo() {
  const [operador, setOperador] = useState('todas');
  const [causaAbierta, setCausaAbierta] = useState(null);
  const alertasRef = useRef(null);

  // Al desplegar una causa, la alerta se acerca a la vista dentro del panel.
  useEffect(() => {
    if (!causaAbierta || !alertasRef.current) return;
    const el = alertasRef.current.querySelector(`[data-alerta="${causaAbierta}"]`);
    const t = setTimeout(() => el?.scrollIntoView({ behavior: 'smooth', block: 'nearest' }), 380);
    return () => clearTimeout(t);
  }, [causaAbierta]);

  const tiendas = useMemo(() => {
    if (operador === 'todas') return TIENDAS_DEMO;
    const key = operador === 'bait' ? 'bait' : operador;
    return TIENDAS_DEMO.map((t) => ({
      ...t,
      venta: Math.round(t.venta * (t.mix[key] ?? 0.04)),
      meta: Math.round(t.meta * (t.mix[key] ?? 0.04)),
    }));
  }, [operador]);

  const kpis = useMemo(() => {
    if (operador === 'todas') return DASHBOARD_KPIS;
    const venta = tiendas.reduce((s, t) => s + t.venta, 0);
    const meta = tiendas.reduce((s, t) => s + t.meta, 0);
    const factor = venta / TIENDAS_DEMO.reduce((s, t) => s + t.venta, 0);
    return DASHBOARD_KPIS.map((k) => {
      if (k.id === 'venta') return { ...k, valor: venta };
      if (k.id === 'meta') return { ...k, valor: meta };
      if (k.id === 'cumplimiento') return { ...k, valor: (venta / meta) * 100 };
      if (k.id === 'transacciones') return { ...k, valor: Math.round(k.valor * factor) };
      return k;
    });
  }, [operador, tiendas]);

  const alerta = ALERTAS_DEMO.find((a) => a.id === causaAbierta) ?? null;

  return (
    <Slide seccion="La oportunidad" kicker="11 · Centro de monitoreo" padding="px-14" pb="pb-[86px]">
      <div className="flex items-center justify-between gap-8">
        <div>
          <div className="text-[10px] font-black uppercase tracking-[0.2em] text-ink-muted">Fasti</div>
          <h2 className="text-[2.2rem] font-black leading-none tracking-[-0.03em] text-ink">
            Centro de Monitoreo de Recargas
          </h2>
        </div>
        <div className="flex items-center gap-4">
          <SourceTag origen="demo" label="Mockup demostrativo" />
          <span className="max-w-[30ch] text-[11px] leading-snug text-ink-muted">
            Todas las cifras son ejemplo, salvo la disponibilidad de plataforma.
          </span>
        </div>
      </div>

      {/* KPIs */}
      <div className="mt-6 grid grid-cols-5 gap-4">
        {kpis.map((k, i) => (
          <Reveal key={k.id} delay={i * 0.06}>
            <Card
              accent={k.id === 'disponibilidad' ? 'green' : undefined}
              className="flex h-full flex-col justify-between p-4"
            >
              <div className="flex items-start justify-between gap-2">
                <span className="text-[10px] font-black uppercase tracking-[0.1em] text-ink-muted">
                  {k.label}
                </span>
                {k.id === 'disponibilidad' ? (
                  <SourceTag origen="publico" label="VSAFE real" size="xs" />
                ) : (
                  <SourceTag origen="demo" label="Demo" size="xs" />
                )}
              </div>
              <div
                className={`tnum mt-2 text-[1.85rem] font-black leading-none tracking-[-0.03em] ${
                  k.id === 'disponibilidad' ? 'text-fasti-greenDeep' : 'text-ink'
                }`}
              >
                {fmtKpi(k)}
              </div>
              {k.nota && <div className="mt-1.5 text-[9.5px] leading-tight text-ink-muted">{k.nota}</div>}
            </Card>
          </Reveal>
        ))}
      </div>

      {/* Filtro por operador */}
      <div className="mt-5 flex items-center gap-4">
        <span className="text-[11px] font-black uppercase tracking-[0.14em] text-ink-muted">
          Operador
        </span>
        <SegmentedControl
          label="Filtrar por operador"
          value={operador}
          onChange={setOperador}
          options={OPERADORES_FILTRO}
        />
        <span className="ml-auto text-[11px] text-ink-muted">
          El color sigue al operador, no a su posición en la lista.
        </span>
      </div>

      <div className="mt-5 grid min-h-0 flex-1 grid-cols-[1.45fr_1fr] gap-6">
        {/* Tabla de tiendas */}
        <Card className="flex min-h-0 flex-col overflow-hidden">
          <div className="flex items-center justify-between border-b border-ink-line px-5 py-3">
            <span className="text-[11px] font-black uppercase tracking-[0.14em] text-ink-soft">
              Tiendas · {tiendas.length}
            </span>
            <div className="flex items-center gap-3">
              {Object.entries(ESTADO).map(([k, e]) => (
                <span key={k} className="flex items-center gap-1.5 text-[10px] font-semibold text-ink-muted">
                  <span aria-hidden style={{ color: e.color }}>
                    {e.icon}
                  </span>
                  {e.label}
                </span>
              ))}
            </div>
          </div>

          <div className="min-h-0 flex-1 overflow-y-auto">
            <table className="w-full border-collapse text-left">
              <thead className="sticky top-0 z-10 bg-white">
                <tr className="border-b border-ink-line text-[10px] font-black uppercase tracking-[0.1em] text-ink-muted">
                  <th className="px-5 py-2.5">Tienda</th>
                  <th className="px-3 py-2.5 text-right">Venta</th>
                  <th className="px-3 py-2.5 text-right">Meta</th>
                  <th className="px-3 py-2.5">Cumplimiento</th>
                  <th className="px-3 py-2.5 text-right">Última</th>
                  <th className="px-5 py-2.5">Estatus</th>
                </tr>
              </thead>
              <tbody>
                {tiendas.map((t) => {
                  const pct = (t.venta / t.meta) * 100;
                  const e = ESTADO[t.estado];
                  return (
                    <tr
                      key={t.id}
                      className="border-b border-[#F2F6F0] transition hover:bg-fasti-greenMist/60"
                    >
                      <td className="px-5 py-2.5">
                        <div className="text-[12.5px] font-bold text-ink">{t.id}</div>
                        <div className="text-[10.5px] text-ink-muted">{t.zona}</div>
                      </td>
                      <td className="tnum px-3 py-2.5 text-right text-[12.5px] font-bold text-ink">
                        {fmtMoneda(t.venta)}
                      </td>
                      <td className="tnum px-3 py-2.5 text-right text-[12.5px] text-ink-soft">
                        {fmtMoneda(t.meta)}
                      </td>
                      <td className="px-3 py-2.5">
                        <div className="flex items-center gap-2">
                          <div className="h-1.5 w-[74px] overflow-hidden rounded-pill bg-[#EFF4EC]">
                            <div
                              className="h-full rounded-pill"
                              style={{
                                width: `${Math.min(pct, 100)}%`,
                                background: e.color,
                              }}
                            />
                          </div>
                          <span className="tnum text-[11.5px] font-bold" style={{ color: e.color }}>
                            {pct.toFixed(0)}%
                          </span>
                        </div>
                      </td>
                      <td className="tnum px-3 py-2.5 text-right text-[11.5px] text-ink-soft">
                        {t.ultima}
                      </td>
                      <td className="px-5 py-2.5">
                        <Semaforo estado={t.estado} />
                      </td>
                    </tr>
                  );
                })}
              </tbody>
            </table>
          </div>
        </Card>

        {/* Alertas + curva */}
        <div className="flex min-h-0 flex-col gap-5">
          <Card className="flex min-h-0 flex-1 flex-col overflow-hidden">
            <div className="flex items-center justify-between border-b border-ink-line px-5 py-3">
              <span className="text-[11px] font-black uppercase tracking-[0.14em] text-ink-soft">
                Alertas
              </span>
              <SourceTag origen="demo" label="Demo" size="xs" />
            </div>
            <div ref={alertasRef} className="min-h-0 flex-1 space-y-2.5 overflow-y-auto p-4">
              {ALERTAS_DEMO.map((a) => {
                const e = ESTADO[a.nivel];
                const on = causaAbierta === a.id;
                return (
                  <div
                    key={a.id}
                    data-alerta={a.id}
                    className="rounded-2xl border p-3.5"
                    style={{ borderColor: on ? e.color : '#E3EADF', background: on ? e.bg : '#fff' }}
                  >
                    <div className="flex items-start gap-2.5">
                      <span aria-hidden className="mt-0.5 text-[10px]" style={{ color: e.color }}>
                        {e.icon}
                      </span>
                      <p className="min-w-0 flex-1 text-[12.5px] font-semibold leading-snug text-ink">
                        {a.texto}
                      </p>
                      <button
                        type="button"
                        onClick={() => setCausaAbierta(on ? null : a.id)}
                        aria-expanded={on}
                        className={`shrink-0 rounded-pill border px-2.5 py-1 text-[10.5px] font-black uppercase tracking-wider transition ${
                          on
                            ? 'border-fasti-greenDeep bg-fasti-greenDeep text-white'
                            : 'border-ink-line bg-white text-ink-soft hover:border-fasti-green hover:text-fasti-greenInk'
                        }`}
                      >
                        Ver causa
                      </button>
                    </div>

                    <AnimatePresence initial={false}>
                      {on && (
                        <motion.div
                          initial={{ opacity: 0, height: 0 }}
                          animate={{ opacity: 1, height: 'auto' }}
                          exit={{ opacity: 0, height: 0 }}
                          transition={{ duration: 0.32 }}
                          className="overflow-hidden"
                        >
                          <div className="mt-3 border-t border-white/70 pt-3">
                            <div className="text-[9.5px] font-black uppercase tracking-[0.14em] text-ink-muted">
                              Clasificación de causa · el operador del centro elige
                            </div>
                            <div className="mt-2 flex flex-wrap gap-1.5">
                              {CAUSAS_DIAGNOSTICO.map((c) => {
                                const sugerida = a.causasProbables.includes(c.id);
                                return (
                                  <span
                                    key={c.id}
                                    title={`Grupo: ${c.grupo}`}
                                    className={`rounded-pill border px-2 py-0.5 text-[10.5px] font-semibold ${
                                      sugerida
                                        ? 'border-fasti-greenDeep bg-white text-fasti-greenInk'
                                        : 'border-ink-line bg-white/70 text-ink-muted'
                                    }`}
                                  >
                                    {c.label}
                                  </span>
                                );
                              })}
                            </div>
                            <p className="mt-2.5 text-[10.5px] leading-snug text-ink-muted">
                              Resaltadas: causas más probables según el patrón. Clasificar cada
                              alerta es lo que convierte el monitoreo en diagnóstico.
                            </p>
                          </div>
                        </motion.div>
                      )}
                    </AnimatePresence>
                  </div>
                );
              })}
            </div>
          </Card>

          <Card className="p-4">
            <div className="mb-2 flex items-center justify-between">
              <span className="text-[10px] font-black uppercase tracking-[0.12em] text-ink-soft">
                Transacciones por hora
              </span>
              <SourceTag origen="demo" label="Demo" size="xs" />
            </div>
            <div className="h-[112px] w-full">
              <ResponsiveContainer width="100%" height="100%">
                <AreaChart data={CURVA_DIA_DEMO} margin={{ top: 6, right: 6, bottom: 0, left: -22 }}>
                  <defs>
                    <linearGradient id="gVerde" x1="0" y1="0" x2="0" y2="1">
                      <stop offset="0%" stopColor="#6BC248" stopOpacity={0.35} />
                      <stop offset="100%" stopColor="#6BC248" stopOpacity={0.02} />
                    </linearGradient>
                  </defs>
                  <CartesianGrid stroke="#EDF2EA" vertical={false} />
                  <XAxis
                    dataKey="hora"
                    tickLine={false}
                    axisLine={{ stroke: '#E3EADF' }}
                    tick={{ fill: '#7C8A78', fontSize: 9 }}
                    interval={1}
                  />
                  <YAxis tickLine={false} axisLine={false} tick={{ fill: '#7C8A78', fontSize: 9 }} width={34} />
                  <RTooltip
                    content={<ChartTooltip formatter={(v) => `${v} tx`} />}
                    cursor={{ stroke: '#4E9E2E', strokeWidth: 1, strokeDasharray: '3 3' }}
                  />
                  <Area
                    type="monotone"
                    dataKey="tx"
                    name="Transacciones"
                    stroke="#4E9E2E"
                    strokeWidth={2}
                    fill="url(#gVerde)"
                    dot={false}
                    activeDot={{ r: 4, strokeWidth: 2, stroke: '#fff' }}
                  />
                </AreaChart>
              </ResponsiveContainer>
            </div>
          </Card>
        </div>
      </div>
    </Slide>
  );
}

/* ═══════════════════ 14 · KPI ESTRATÉGICO: PENETRACIÓN ════════════════════ */

export function Penetracion({ step = 0 }) {
  const [a, b] = PENETRACION_EJEMPLO;

  return (
    <Slide seccion="La oportunidad" kicker="12 · KPI estratégico">
      <div className="flex flex-1 flex-col justify-center">
        <Reveal>
          <p className="text-[3rem] font-bold leading-[1.08] tracking-[-0.03em] text-ink-muted">
            No sólo debemos medir cuánto vendemos.
          </p>
        </Reveal>

        <AnimatePresence>
          {step >= 1 && (
            <motion.p
              initial={{ opacity: 0, y: 22 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ duration: 0.6, ease: [0.16, 1, 0.3, 1] }}
              className="mt-4 text-[3.4rem] font-black leading-[1.04] tracking-[-0.035em] text-ink"
            >
              Debemos medir qué porcentaje
              <br />
              <span className="text-fasti-greenDeep">del tráfico convertimos.</span>
            </motion.p>
          )}
        </AnimatePresence>

        <AnimatePresence>
          {step >= 2 && (
            <motion.div
              initial={{ opacity: 0, y: 24 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ duration: 0.55 }}
              className="mt-11 grid grid-cols-[1fr_1.25fr] items-center gap-14"
            >
              {/* Fórmula */}
              <Card accent="green" className="p-8">
                <div className="text-[11px] font-black uppercase tracking-[0.16em] text-fasti-greenInk">
                  Indicador · Penetración de recargas
                </div>
                <div className="mt-6 flex flex-col items-center gap-2 text-center">
                  <span className="text-[16px] font-bold text-ink">Número de recargas</span>
                  <span aria-hidden className="h-px w-[220px] bg-ink" />
                  <span className="text-[16px] font-bold text-ink">
                    Número total de tickets FASTI
                  </span>
                  <span className="mt-3 text-[15px] font-bold text-ink-soft">× 100</span>
                </div>
                <p className="mt-7 text-[12.5px] leading-relaxed text-ink-soft">
                  Es el único indicador que separa «vino menos gente» de «no le ofrecimos». Se
                  puede comparar entre tiendas de tamaños distintos.
                </p>
              </Card>

              {/* Comparativo */}
              <div>
                <div className="mb-4 flex items-center justify-between">
                  <Kicker>Ejemplo ilustrativo · dos tiendas</Kicker>
                  <SourceTag origen="demo" label="Ejemplo ilustrativo" />
                </div>

                <div className="grid grid-cols-2 gap-6">
                  {[a, b].map((t, i) => {
                    const mejor = i === 1;
                    return (
                      <Card
                        key={t.tienda}
                        accent={mejor ? 'green' : undefined}
                        className="p-6"
                      >
                        <div className="text-[13px] font-black uppercase tracking-[0.12em] text-ink-soft">
                          {t.tienda}
                        </div>
                        <dl className="mt-4 space-y-1.5">
                          <div className="flex items-baseline justify-between">
                            <dt className="text-[12px] text-ink-muted">Tickets</dt>
                            <dd className="tnum text-[16px] font-bold text-ink">
                              {t.tickets.toLocaleString('es-MX')}
                            </dd>
                          </div>
                          <div className="flex items-baseline justify-between">
                            <dt className="text-[12px] text-ink-muted">Recargas</dt>
                            <dd className="tnum text-[16px] font-bold text-ink">{t.recargas}</dd>
                          </div>
                        </dl>
                        <div className="mt-5 border-t border-ink-line pt-4">
                          <div className="text-[10px] font-black uppercase tracking-[0.14em] text-ink-muted">
                            Penetración
                          </div>
                          <div
                            className={`text-[3.4rem] font-black leading-none tracking-[-0.04em] ${
                              mejor ? 'text-fasti-greenDeep' : 'text-ink-soft'
                            }`}
                          >
                            <Counter value={t.penetracion} decimals={1} suffix="%" />
                          </div>
                          <div className="mt-3 h-2 w-full overflow-hidden rounded-pill bg-[#EFF4EC]">
                            <motion.div
                              initial={{ width: 0 }}
                              animate={{ width: `${(t.penetracion / 5) * 100}%` }}
                              transition={{ duration: 1, delay: 0.3 + i * 0.15 }}
                              className="h-full rounded-pill"
                              style={{ background: mejor ? '#4E9E2E' : '#B7C4B2' }}
                            />
                          </div>
                        </div>
                      </Card>
                    );
                  })}
                </div>

                <AnimatePresence>
                  {step >= 3 && (
                    <motion.div
                      initial={{ opacity: 0, y: 14 }}
                      animate={{ opacity: 1, y: 0 }}
                      transition={{ duration: 0.45 }}
                    >
                      <Aviso tono="green" className="mt-6">
                        La Tienda B <strong className="font-bold text-ink">convierte dos veces mejor</strong>{' '}
                        su tráfico en recargas, aun vendiendo con menos tickets. Esa diferencia no la
                        explica el mercado: la explica lo que ocurre en la caja.
                      </Aviso>
                    </motion.div>
                  )}
                </AnimatePresence>
              </div>
            </motion.div>
          )}
        </AnimatePresence>
      </div>
    </Slide>
  );
}
Penetracion.steps = 4;
