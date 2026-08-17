import React, { useEffect, useLayoutEffect, useRef, useState } from 'react';

export const STAGE_W = 1600;
export const STAGE_H = 900;

/**
 * Escenario 16:9 fijo (1600×900) escalado para llenar la ventana sin recortar.
 * Garantiza que la composición se vea idéntica en laptop y en proyector.
 * Por debajo de 720px de ancho conmuta a un modo fluido con desplazamiento
 * vertical, para consulta desde teléfono.
 */
export function Stage({ children, compact }) {
  const wrapRef = useRef(null);
  const [scale, setScale] = useState(1);

  useLayoutEffect(() => {
    if (compact) return undefined;
    const el = wrapRef.current;
    if (!el) return undefined;
    const measure = () => {
      const { width, height } = el.getBoundingClientRect();
      setScale(Math.min(width / STAGE_W, height / STAGE_H));
    };
    measure();
    const ro = new ResizeObserver(measure);
    ro.observe(el);
    window.addEventListener('resize', measure);
    return () => {
      ro.disconnect();
      window.removeEventListener('resize', measure);
    };
  }, [compact]);

  if (compact) {
    return (
      <div className="h-full w-full overflow-y-auto overflow-x-hidden">
        <div className="min-h-full w-full">{children}</div>
      </div>
    );
  }

  return (
    <div ref={wrapRef} className="grid h-full w-full place-items-center overflow-hidden">
      <div
        style={{
          width: STAGE_W,
          height: STAGE_H,
          transform: `scale(${scale})`,
          transformOrigin: 'center center',
        }}
        className="relative shrink-0 overflow-hidden bg-white"
      >
        {children}
      </div>
    </div>
  );
}

/** Detecta ventanas angostas para activar el modo fluido. */
export function useCompact(breakpoint = 720) {
  const [compact, setCompact] = useState(
    typeof window !== 'undefined' ? window.innerWidth < breakpoint : false
  );
  useEffect(() => {
    const on = () => setCompact(window.innerWidth < breakpoint);
    window.addEventListener('resize', on);
    return () => window.removeEventListener('resize', on);
  }, [breakpoint]);
  return compact;
}
