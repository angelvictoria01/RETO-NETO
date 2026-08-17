import React from 'react';
import { motion, AnimatePresence } from 'framer-motion';
import { Slide } from '../components/Slide.jsx';
import { FastiLogo, Slogan, BrandBackdrop } from '../components/Brand.jsx';
import {
  Card,
  Counter,
  FootNote,
  Icon,
  Kicker,
  Lead,
  Reveal,
  SlideTitle,
  SourceTag,
} from '../components/ui.jsx';
import { SINTOMA_FASTI } from '../data/mock.js';

/* ═══════════════════════════════ 1 · PORTADA ═══════════════════════════════ */

export function Portada() {
  return (
    <Slide sinEncabezado padding="px-0" pt="pt-0" pb="pb-0">
      <div className="relative grid h-full grid-cols-[1.05fr_1fr]">
        <div aria-hidden className="pointer-events-none absolute inset-0 overflow-hidden">
          <svg className="absolute -bottom-[62%] -left-[26%] h-[150%] w-auto" viewBox="0 0 600 600">
            <circle cx="300" cy="300" r="300" fill="#4E9E2E" opacity="0.05" />
            <circle cx="245" cy="335" r="252" fill="#6BC248" opacity="0.06" />
            <circle cx="185" cy="270" r="196" fill="#4E9E2E" opacity="0.045" />
          </svg>
          <svg className="absolute -right-[14%] -top-[42%] h-[118%] w-auto" viewBox="0 0 400 400">
            <circle cx="200" cy="200" r="200" fill="#6BC248" opacity="0.05" />
            <circle cx="248" cy="164" r="152" fill="#4E9E2E" opacity="0.035" />
          </svg>
          <div
            className="absolute inset-x-0 bottom-0 h-[8px]"
            style={{ background: 'linear-gradient(90deg,#7FBB48 0%,#6BC248 45%,#52B474 100%)' }}
          />
        </div>

        <div className="relative z-[1] flex flex-col justify-center px-20">
          <Reveal delay={0.05}>
            <Kicker>Propuesta de análisis · 2026</Kicker>
          </Reveal>

          <Reveal delay={0.14}>
            <h1 className="mt-5 text-[5.6rem] font-black leading-[0.92] tracking-[-0.035em] text-ink">
              RECARGAS
              <br />
              <span className="text-fasti-greenDeep">FASTI</span>
            </h1>
          </Reveal>

          <Reveal delay={0.26}>
            <p className="mt-6 max-w-[24ch] text-[1.9rem] font-light leading-[1.2] tracking-[-0.015em] text-ink-soft">
              Entendiendo la caída para recuperar el crecimiento
            </p>
          </Reveal>

          <Reveal delay={0.38}>
            <div className="mt-10 flex items-center gap-3 text-[13px] font-semibold uppercase tracking-[0.16em] text-ink-muted">
              {['Mercado', 'Operación', 'Tecnología', 'Ejecución comercial'].map((t, i) => (
                <React.Fragment key={t}>
                  {i > 0 && <span aria-hidden className="text-fasti-green">·</span>}
                  <span>{t}</span>
                </React.Fragment>
              ))}
            </div>
          </Reveal>

          <Reveal delay={0.48}>
            <p className="mt-6 max-w-[46ch] text-[15px] leading-relaxed text-ink-soft">
              Propuesta de análisis y plan de recuperación de venta de Tiempo Aire.
            </p>
          </Reveal>

          <Reveal delay={0.58}>
            <div className="mt-12 flex items-center gap-5">
              <div className="text-[12px] font-semibold uppercase tracking-[0.14em] text-ink-muted">
                Presenta
              </div>
              <span aria-hidden className="h-5 w-px bg-ink-line" />
              <div className="text-[15px] font-bold tracking-tight text-ink">
                VENTEKS <span className="text-ink-muted">/</span>{' '}
                <span className="text-fasti-greenDeep">VSAFE</span>
              </div>
            </div>
          </Reveal>
        </div>

        <div className="relative z-[1] flex flex-col items-center justify-center gap-8 px-16">
          <FastiLogo variant="lockup" height={280} animate />
          <Reveal delay={0.7}>
            <div className="max-w-[34ch] text-center text-[13px] leading-relaxed text-ink-muted">
              Documento de trabajo para Dirección General y Dirección de Operaciones.
              <br />
              <span className="font-semibold text-ink-soft">
                Diagnóstico · Hipótesis · Propuesta de trabajo.
              </span>
            </div>
          </Reveal>
        </div>
      </div>
    </Slide>
  );
}

/* ═══════════════════════════ 2 · EL SÍNTOMA ════════════════════════════════ */

export function Sintoma({ step = 0 }) {
  const hechos = [
    { icono: 'grafica', titulo: 'Operaciones e importe', texto: 'La disminución se observa en las dos dimensiones, no sólo en el monto.' },
    { icono: 'reloj', titulo: 'Gradual', texto: 'No hay un corte abrupto: el descenso se acumuló con el tiempo.' },
    { icono: 'tienda', titulo: 'Generalizada', texto: 'Se percibe de manera general en las tiendas de la red.' },
    { icono: 'lupa', titulo: 'Sin causa documentada', texto: 'No existe hoy una conclusión escrita de por qué está sucediendo.' },
  ];

  return (
    <Slide seccion="Punto de partida" kicker="01 · El síntoma">
      <div className="grid flex-1 grid-cols-[0.86fr_1.14fr] items-center gap-16">
        <div>
          <Reveal>
            <SlideTitle>
              Fasti reporta una caída
              <br />
              <span className="text-fasti-greenDeep">en la venta de Tiempo Aire.</span>
            </SlideTitle>
          </Reveal>

          <Reveal delay={0.12}>
            <div className="mt-9 flex items-end gap-5">
              <div className="text-[7.5rem] font-black leading-[0.8] tracking-[-0.05em] text-ink">
                <Counter value={SINTOMA_FASTI.caidaAprox} suffix="%" duration={1.6} />
              </div>
              <div className="mb-3">
                <div className="text-[15px] font-bold uppercase tracking-[0.1em] text-ink-soft">
                  aproximado
                </div>
                <div className="text-[13px] text-ink-muted">de disminución reportada</div>
              </div>
            </div>
          </Reveal>

          <Reveal delay={0.2}>
            <div className="mt-6 flex flex-wrap items-center gap-3">
              <SourceTag origen="fasti" />
              <span className="text-[12px] text-ink-muted">
                Preocupación concentrada en{' '}
                <span className="font-bold text-ink">{SINTOMA_FASTI.operador}</span>.
              </span>
            </div>
          </Reveal>

          <Reveal delay={0.3}>
            <FootNote className="mt-7 max-w-[44ch] border-l-2 border-fasti-yellow pl-4">
              Información preliminar proporcionada por FASTI / VENTEKS. Pendiente de validación
              mediante datos transaccionales.
            </FootNote>
          </Reveal>
        </div>

        <div className="grid grid-cols-2 gap-5">
          {hechos.map((h, i) => (
            <Reveal key={h.titulo} delay={0.34 + i * 0.09}>
              <Card className="h-full p-6">
                <div className="flex h-10 w-10 items-center justify-center rounded-xl bg-fasti-greenSoft text-fasti-greenInk">
                  <Icon name={h.icono} className="h-5 w-5" />
                </div>
                <div className="mt-4 text-[15px] font-bold tracking-tight text-ink">{h.titulo}</div>
                <p className="mt-1.5 text-[12.5px] leading-relaxed text-ink-soft">{h.texto}</p>
              </Card>
            </Reveal>
          ))}
        </div>
      </div>

      <AnimatePresence>
        {step >= 1 && (
          <motion.div
            initial={{ opacity: 0, y: 18 }}
            animate={{ opacity: 1, y: 0 }}
            exit={{ opacity: 0, y: 18 }}
            transition={{ duration: 0.45, ease: [0.16, 1, 0.3, 1] }}
            className="mt-8"
          >
            <div className="rounded-card border border-fasti-green/35 bg-fasti-greenMist px-8 py-5">
              <p className="text-center text-[19px] font-semibold leading-snug tracking-[-0.01em] text-ink">
                Tenemos un síntoma claro.{' '}
                <span className="text-fasti-greenDeep">Todavía no tenemos su causa.</span>
              </p>
            </div>
          </motion.div>
        )}
      </AnimatePresence>
    </Slide>
  );
}
Sintoma.steps = 2;

/* ═══════════════════════ 3 · LA PREGUNTA CENTRAL ═══════════════════════════ */

const CAMINOS_PREGUNTA = [
  { n: '1', titulo: 'Mercado', pregunta: '¿Cambió el MERCADO?', icono: 'mercado' },
  { n: '2', titulo: 'Consumidor', pregunta: '¿Cambió el CONSUMIDOR?', icono: 'usuarios' },
  { n: '3', titulo: 'Fasti', pregunta: '¿Existe una oportunidad dentro de FASTI?', icono: 'tienda' },
];

const CUARTO = {
  n: '4',
  titulo: 'Portafolio',
  pregunta: '¿FASTI tiene actualmente todo el PORTAFOLIO que el consumidor solicita?',
  icono: 'portafolio',
};

export function PreguntaCentral({ step = 0 }) {
  return (
    <Slide sinEncabezado fondo="verdeFuerte" className="text-white">
      <div className="flex h-full flex-col items-center justify-center">
        <motion.div
          layout
          transition={{ duration: 0.6, ease: [0.16, 1, 0.3, 1] }}
          className="flex flex-col items-center"
        >
          <motion.h2
            layout
            initial={{ opacity: 0, y: 20 }}
            animate={{ opacity: 1, y: 0 }}
            transition={{ duration: 0.7, ease: [0.16, 1, 0.3, 1] }}
            className={`text-center font-black tracking-[-0.035em] text-white transition-all ${
              step === 0 ? 'text-[5.2rem] leading-[0.95]' : 'text-[2.9rem] leading-[1.05]'
            }`}
          >
            ¿QUÉ ESTÁ PASANDO
            <br />
            CON LAS RECARGAS?
          </motion.h2>

          {step === 0 && (
            <motion.div
              initial={{ opacity: 0 }}
              animate={{ opacity: 1 }}
              transition={{ delay: 0.9, duration: 0.6 }}
              className="mt-12 flex items-center gap-3 text-[13px] font-semibold uppercase tracking-[0.2em] text-white/60"
            >
              <span>Tres caminos posibles</span>
              <Icon name="flecha" className="h-4 w-4" />
            </motion.div>
          )}
        </motion.div>

        <AnimatePresence>
          {step >= 1 && (
            <motion.div
              initial={{ opacity: 0 }}
              animate={{ opacity: 1 }}
              className="mt-12 grid w-full max-w-[1180px] grid-cols-3 gap-7"
            >
              {CAMINOS_PREGUNTA.map((c, i) => (
                <motion.div
                  key={c.n}
                  initial={{ opacity: 0, y: 34, scale: 0.97 }}
                  animate={{ opacity: 1, y: 0, scale: 1 }}
                  transition={{ delay: 0.1 + i * 0.16, duration: 0.6, ease: [0.16, 1, 0.3, 1] }}
                  className="rounded-card border border-white/20 bg-white/10 p-8 backdrop-blur-sm"
                >
                  <div className="flex items-center justify-between">
                    <div className="grid h-11 w-11 place-items-center rounded-xl bg-white/15 text-white">
                      <Icon name={c.icono} className="h-5 w-5" />
                    </div>
                    <span className="text-[2.6rem] font-black leading-none text-white/25">{c.n}</span>
                  </div>
                  <div className="mt-6 text-[11px] font-bold uppercase tracking-[0.2em] text-white/60">
                    {c.titulo}
                  </div>
                  <p className="mt-2 text-[1.35rem] font-bold leading-[1.2] tracking-[-0.01em] text-white">
                    {c.pregunta}
                  </p>
                </motion.div>
              ))}
            </motion.div>
          )}
        </AnimatePresence>

        <AnimatePresence>
          {step >= 2 && (
            <motion.div
              initial={{ opacity: 0, y: 26 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ duration: 0.6, ease: [0.16, 1, 0.3, 1] }}
              className="mt-7 w-full max-w-[1180px]"
            >
              <div className="flex items-center gap-8 rounded-card border-2 border-fasti-yellow bg-fasti-yellow/15 px-8 py-6">
                <div className="grid h-12 w-12 shrink-0 place-items-center rounded-xl bg-fasti-yellow text-ink">
                  <Icon name={CUARTO.icono} className="h-6 w-6" stroke={2} />
                </div>
                <div className="min-w-0">
                  <div className="text-[11px] font-bold uppercase tracking-[0.2em] text-fasti-yellow">
                    Y una cuarta que suele quedarse fuera · {CUARTO.titulo}
                  </div>
                  <p className="mt-1 text-[1.6rem] font-bold leading-tight tracking-[-0.015em] text-white">
                    {CUARTO.pregunta}
                  </p>
                </div>
                <span className="ml-auto text-[3.4rem] font-black leading-none text-white/20">
                  {CUARTO.n}
                </span>
              </div>
            </motion.div>
          )}
        </AnimatePresence>
      </div>

      <div className="absolute bottom-8 left-1/2 -translate-x-1/2">
        <Slogan className="text-[15px] !text-white/45" />
      </div>
    </Slide>
  );
}
PreguntaCentral.steps = 3;
