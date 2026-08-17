import React from 'react';
import { BrandBackdrop, FastiLogo } from './Brand.jsx';
import { Kicker } from './ui.jsx';

/**
 * Marco común de diapositiva: fondo de marca, encabezado discreto con logotipo
 * y sección, y área de contenido. El logotipo se usa en tamaño reducido y sin
 * alteraciones — la presencia de marca la lleva el color, no la repetición del logo.
 */
export function Slide({
  children,
  kicker,
  seccion,
  fondo = 'blanco',
  backdrop = 'normal',
  sinEncabezado = false,
  className = '',
  // `pb` reserva el carril inferior donde vive la barra de control del deck,
  // para que ningún contenido quede debajo de ella.
  padding = 'px-20',
  pt,
  pb = 'pb-[92px]',
}) {
  const paddingTop = pt ?? (sinEncabezado ? 'pt-14' : 'pt-24');
  const bg =
    fondo === 'verde'
      ? 'bg-fasti-greenMist'
      : fondo === 'verdeFuerte'
        ? ''
        : 'bg-white';

  const estiloFondo =
    fondo === 'verdeFuerte'
      ? { background: 'linear-gradient(135deg,#57A93A 0%,#4E9E2E 45%,#3F8524 100%)' }
      : undefined;

  return (
    <section className={`relative h-full w-full ${bg} ${className}`} style={estiloFondo}>
      {fondo !== 'verdeFuerte' && <BrandBackdrop intensity={backdrop} />}
      {fondo === 'verdeFuerte' && (
        <div aria-hidden className="pointer-events-none absolute inset-0 overflow-hidden">
          <svg className="absolute -left-[14%] -top-[30%] h-[180%] w-auto" viewBox="0 0 600 600">
            <circle cx="300" cy="300" r="300" fill="#fff" opacity="0.05" />
            <circle cx="230" cy="330" r="240" fill="#fff" opacity="0.05" />
          </svg>
        </div>
      )}

      {!sinEncabezado && (
        <header className="absolute inset-x-0 top-0 z-10 flex items-center justify-between px-20 pt-8">
          <div className="flex items-center gap-4">
            <FastiLogo height={30} />
            <span
              aria-hidden
              className={`h-5 w-px ${fondo === 'verdeFuerte' ? 'bg-white/25' : 'bg-ink-line'}`}
            />
            <span
              className={`text-[11px] font-semibold uppercase tracking-[0.2em] ${
                fondo === 'verdeFuerte' ? 'text-white/70' : 'text-ink-muted'
              }`}
            >
              {seccion ?? 'Recargas Fasti'}
            </span>
          </div>
          {kicker && (
            <Kicker className={fondo === 'verdeFuerte' ? '!text-white/75' : ''}>{kicker}</Kicker>
          )}
        </header>
      )}

      <div className={`relative z-[1] flex h-full w-full flex-col ${padding} ${paddingTop} ${pb}`}>
        {children}
      </div>
    </section>
  );
}
