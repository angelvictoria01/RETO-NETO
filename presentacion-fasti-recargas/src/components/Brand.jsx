import React from 'react';
import { motion } from 'framer-motion';

/**
 * Logotipo FASTI.
 *
 * Las imágenes provienen directamente del Manual de Identidad Gráfica FASTI 2026.
 * No se redibujan, no se recolorean y no se animan sus partes internas: el logo
 * entra completo, como una sola pieza, conservando su construcción y proporción.
 * `object-contain` + una sola dimensión libre garantizan que nunca se deforme.
 */
export function FastiLogo({ variant = 'logo', className = '', height = 56, animate = false }) {
  const src = variant === 'lockup' ? './brand/fasti-lockup.png' : variant === 'wordmark' ? './brand/fasti-wordmark.png' : './brand/fasti-logo.png';
  const alt =
    variant === 'lockup'
      ? 'Logotipo Fasti con eslogan ¡Sí lo tiene!'
      : variant === 'wordmark'
        ? 'Logotipo Fasti, versión tipográfica'
        : 'Logotipo Fasti';

  const img = (
    <img
      src={src}
      alt={alt}
      draggable={false}
      style={{ height, width: 'auto' }}
      className={`block object-contain select-none ${className}`}
    />
  );

  if (!animate) return img;

  // Transición del logo completo. Nunca de sus elementos internos.
  return (
    <motion.div
      initial={{ opacity: 0, scale: 0.94 }}
      animate={{ opacity: 1, scale: 1 }}
      transition={{ duration: 0.7, ease: [0.16, 1, 0.3, 1] }}
      className="inline-block"
    >
      {img}
    </motion.div>
  );
}

/** Eslogan de marca. La familia del manual es Poetsen One; degrada con gracia. */
export function Slogan({ className = '' }) {
  return <span className={`font-slogan text-fasti-greenDeep ${className}`}>¡Sí lo tiene!</span>;
}

/**
 * Fondo de marca: círculos verdes translúcidos superpuestos y barra inferior
 * en degradado, retomando el lenguaje gráfico de las páginas del manual.
 */
export function BrandBackdrop({ intensity = 'normal' }) {
  const o = intensity === 'soft' ? 0.55 : intensity === 'strong' ? 1.6 : 1;
  return (
    <div aria-hidden className="pointer-events-none absolute inset-0 overflow-hidden">
      {/* Arcos anclados a las esquinas: el motivo del manual, en volumen bajo,
          para que el fondo siga leyéndose como blanco y no compita con el dato. */}
      <svg
        className="absolute -bottom-[58%] -left-[24%] h-[128%] w-auto"
        viewBox="0 0 600 600"
        fill="none"
      >
        <circle cx="300" cy="300" r="300" fill="#4E9E2E" opacity={0.026 * o} />
        <circle cx="238" cy="336" r="252" fill="#6BC248" opacity={0.03 * o} />
        <circle cx="180" cy="272" r="196" fill="#4E9E2E" opacity={0.022 * o} />
      </svg>
      <svg
        className="absolute -right-[16%] -top-[38%] h-[112%] w-auto"
        viewBox="0 0 400 400"
        fill="none"
      >
        <circle cx="200" cy="200" r="200" fill="#6BC248" opacity={0.03 * o} />
        <circle cx="248" cy="164" r="152" fill="#4E9E2E" opacity={0.022 * o} />
      </svg>
      <div
        className="absolute inset-x-0 bottom-0 h-[6px]"
        style={{ background: 'linear-gradient(90deg,#7FBB48 0%,#6BC248 45%,#52B474 100%)' }}
      />
    </div>
  );
}
