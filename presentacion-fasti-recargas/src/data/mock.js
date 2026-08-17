/**
 * ─────────────────────────────────────────────────────────────────────────────
 *  FUENTES DE DATOS — separación estricta
 * ─────────────────────────────────────────────────────────────────────────────
 *  'publico'   → Dato público verificable (IFT / Walmex). Se cita la fuente.
 *  'fasti'     → Información preliminar reportada por FASTI. Pendiente de
 *                validación mediante datos transaccionales.
 *  'pendiente' → Información que aún NO tenemos y debemos solicitar a FASTI.
 *  'demo'      → Número inventado únicamente para ilustrar la interfaz.
 *                NO es un dato de FASTI ni una proyección.
 *
 *  Regla del proyecto: ningún número 'demo' se presenta sin su etiqueta.
 * ─────────────────────────────────────────────────────────────────────────────
 */

export const ORIGEN = {
  publico: {
    id: 'publico',
    label: 'Dato público',
    tone: 'green',
    help: 'Cifra publicada por una fuente oficial y verificable.',
  },
  fasti: {
    id: 'fasti',
    label: 'Preliminar FASTI',
    tone: 'yellow',
    help: 'Información preliminar reportada por FASTI. Pendiente de validación con datos transaccionales.',
  },
  pendiente: {
    id: 'pendiente',
    label: 'Por confirmar',
    tone: 'neutral',
    help: 'Información que aún no tenemos y forma parte de lo que solicitamos a FASTI.',
  },
  demo: {
    id: 'demo',
    label: 'Demo / ejemplo',
    tone: 'neutral',
    help: 'Número ilustrativo para mostrar la interfaz. No corresponde a operación real.',
  },
};

/* ── Paleta categórica de series ──────────────────────────────────────────────
   Validada para visión con deficiencia de color (deutan / protan / tritan)
   sobre superficie clara. El color sigue a la entidad, nunca a su posición. */
export const SERIE = {
  telcel: '#55A437',
  att: '#155E8F',
  movistar: '#BC70C4',
  omv: '#B93D0B',
  otros: '#7C8A78',
};

/* ── Colores de estado — reservados, nunca se usan como "serie 5" ─────────── */
export const ESTADO = {
  ok: { color: '#2F6B1C', bg: '#E8F5E1', label: 'Dentro de lo esperado', icon: '●' },
  alerta: { color: '#8A5A00', bg: '#FFF3D6', label: 'Desviación moderada', icon: '▲' },
  critico: { color: '#C22A10', bg: '#FFE7E1', label: 'Requiere revisión', icon: '■' },
};

/* ═══════════════════════════════════════════════════════════════════════════
   1. MERCADO MÓVIL MEXICANO — IFT, 3T 2024
   Fuente: Instituto Federal de Telecomunicaciones,
   "Análisis sobre el mercado de Operadores Móviles Virtuales en México 2025".
   ═══════════════════════════════════════════════════════════════════════════ */

export const MERCADO_TOTAL_LINEAS = 148.3; // millones, 3T 2024

export const PARTICIPACION_MERCADO = [
  { id: 'telcel', nombre: 'Telcel', valor: 56.18, color: SERIE.telcel },
  { id: 'att', nombre: 'AT&T', valor: 15.03, color: SERIE.att },
  { id: 'movistar', nombre: 'Telefónica / Movistar', valor: 14.57, color: SERIE.movistar },
  { id: 'omv', nombre: 'OMV', valor: 14.22, color: SERIE.omv, expandible: true },
];

/* Dentro de la categoría OMV — participación sobre líneas OMV (IFT, 3T24).
   Sólo BAIT tiene cifra publicada en el análisis; el resto se agrupa. */
export const DESGLOSE_OMV = [
  { id: 'bait', nombre: 'BAIT', participacionOmv: 70.74, origen: 'publico' },
  { id: 'resto', nombre: 'Resto de OMV', participacionOmv: 29.26, origen: 'publico' },
];

/* ═══════════════════════════════════════════════════════════════════════════
   2. CRECIMIENTO OMV — líneas móviles de telefonía atendidas por OMV
   ═══════════════════════════════════════════════════════════════════════════ */

export const CRECIMIENTO_OMV = [
  { periodo: '2022', lineas: 10.57, etiqueta: '2022' },
  { periodo: '3T 2024', lineas: 21.08, etiqueta: '3T 2024' },
];

export const CRECIMIENTO_OMV_PCT = 99.5; // aproximado, 2022 → 3T2024

/* ═══════════════════════════════════════════════════════════════════════════
   3. BAIT — dos métricas que NO son equivalentes y no deben graficarse juntas
   ═══════════════════════════════════════════════════════════════════════════ */

export const BAIT_IFT = {
  metrica: 'Líneas móviles',
  valor: 14.9,
  unidad: 'millones',
  corte: '3T 2024',
  participacionOmv: 70.74,
  fuente: 'IFT — Análisis sobre el mercado de OMV en México 2025',
  origen: 'publico',
};

export const BAIT_WALMEX = {
  metrica: 'Usuarios activos',
  valor: 26.8,
  unidad: 'millones',
  corte: '2T 2026',
  crecimientoAnual: 25,
  ingresoTrimestral: 3.8, // miles de millones MXN
  fuente: 'Wal-Mart de México — Resultados financieros 2T26',
  origen: 'publico',
};

export const ADVERTENCIA_METODOLOGICA =
  'Usuarios activos reportados por Walmex no son directamente equivalentes a líneas móviles reportadas por el IFT. Son métricas distintas, con cortes distintos: no deben sumarse ni graficarse en una misma serie de evolución.';

/* ═══════════════════════════════════════════════════════════════════════════
   4. SÍNTOMA REPORTADO POR FASTI (preliminar, sin causa documentada)
   ═══════════════════════════════════════════════════════════════════════════ */

export const SINTOMA_FASTI = {
  caidaAprox: 30, // %
  operador: 'Telcel',
  dimensiones: ['Número de operaciones', 'Importe'],
  patron: 'Gradual',
  alcance: 'Se percibe de manera general en las tiendas',
  conclusion: 'No existe actualmente una conclusión documentada de por qué sucede',
  origen: 'fasti',
};

/* ═══════════════════════════════════════════════════════════════════════════
   5. HIPÓTESIS — a dónde se fue el consumo
   ═══════════════════════════════════════════════════════════════════════════ */

export const CAMINOS = [
  {
    id: 'A',
    titulo: 'Migración interna',
    resumen: 'El cliente cambió de operador, pero Fasti conserva la transacción.',
    patron: [
      { texto: 'Telcel', dir: 'baja' },
      { texto: 'Otro operador dentro de Fasti', dir: 'sube' },
    ],
    interpretacion:
      'La categoría no se perdió: se redistribuyó. El trabajo es de mix y portafolio, no de recuperación de tráfico.',
    implicacion: 'Ajustar catálogo, denominaciones y comunicación por operador.',
    comoSeComprueba: [
      'Venta total de recargas por mes, no sólo Telcel',
      'Mix por operador antes y después de la caída',
      'Misma tienda, mismo periodo, comparación año contra año',
    ],
    acento: 'green',
  },
  {
    id: 'B',
    titulo: 'Migración externa',
    resumen: 'Fasti podría estar perdiendo la transacción completa.',
    patron: [
      { texto: 'Telcel', dir: 'baja' },
      { texto: 'Otros operadores Fasti no crecen', dir: 'plano' },
    ],
    interpretacion:
      'El consumo salió del canal. La recarga sigue ocurriendo, pero en otro lugar.',
    implicacion: 'Recuperar relevancia del canal físico frente a canales digitales.',
    posiblesDestinos: [
      'App Telcel',
      'Aplicación bancaria',
      'Wallet',
      'App del operador',
      'Otra tienda',
      'Comercio electrónico',
      'Recarga automática',
    ],
    comoSeComprueba: [
      'Venta total de la categoría, no sólo Telcel',
      'Tráfico de tickets FASTI en el mismo periodo',
      'Penetración de recargas sobre tickets totales',
    ],
    acento: 'yellow',
  },
  {
    id: 'C',
    titulo: 'Oportunidad interna',
    resumen: 'Sin evidencia de migración equivalente: el punto de venta explica parte.',
    patron: [
      { texto: 'Telcel', dir: 'baja' },
      { texto: 'Tráfico FASTI estable', dir: 'plano' },
      { texto: 'Oferta disponible', dir: 'plano' },
    ],
    interpretacion:
      'Si el cliente sigue entrando y el servicio está disponible, la caída tiene componente de ejecución.',
    implicacion: 'Es la hipótesis con mayor margen de acción a corto plazo.',
    investigar: [
      'Ofrecimiento del cajero',
      'Visibilidad',
      'Capacitación',
      'Meta comercial',
      'Publicidad',
      'Experiencia de usuario',
      'Fallas',
      'Tiempos de respuesta',
    ],
    comoSeComprueba: [
      'Dispersión entre tiendas: si es mercado, cae parejo',
      'Correlación entre disponibilidad técnica y venta',
      'Comparativo de tiendas con y sin material en punto de venta',
    ],
    acento: 'green',
  },
];

/* ═══════════════════════════════════════════════════════════════════════════
   6. PORTAFOLIO — universo disponible en VSAFE
   El estado frente a FASTI es 'porConfirmar' hasta contrastar catálogos.
   ═══════════════════════════════════════════════════════════════════════════ */

export const PORTAFOLIO = {
  tradicionales: [
    'Telcel',
    'Paquetes de Datos Telcel',
    'Movistar',
    'AT&T',
    'Unefon',
  ],
  omv: [
    'BAIT',
    'Virgin Mobile',
    'Oui Mobile',
    'Flash Mobile',
    'WiMo',
    'Netwey',
    'Newww',
    'FreedomPop',
    'Chip Macropay',
    'Valor Telecom',
    'Soriana Móvil',
    'Yobi Telecom',
    'Diri',
    'Pillofon',
    'MiMovil',
    'JRMóvil',
    'TelMovil',
    'Axios Mobile',
    'WIK',
    'Ultracel',
    'Rincel',
    'Altcel',
    'Beneleit Móvil',
    'Likephone',
    'CFE TEIT',
    'Internet para el Bienestar',
    'BigCel',
  ],
};

export const ESTADOS_CATALOGO = {
  disponible: { simbolo: '✓', label: 'Disponible', desc: 'Habilitado y operando en Fasti hoy.' },
  porConfirmar: { simbolo: '?', label: 'Por confirmar', desc: 'Existe en VSAFE. Falta verificar si está habilitado en Fasti.' },
  oportunidad: { simbolo: '+', label: 'Oportunidad de habilitación', desc: 'Candidato a habilitar según demanda observada.' },
};

/* ═══════════════════════════════════════════════════════════════════════════
   7. ÁRBOL DE POSIBLES CAUSAS
   'critico' marca únicamente síntomas que exigen revisión inmediata.
   ═══════════════════════════════════════════════════════════════════════════ */

export const ARBOL_CAUSAS = [
  {
    id: 'mercado',
    titulo: 'Mercado',
    icono: 'mercado',
    causas: [
      { texto: 'Crecimiento OMV' },
      { texto: 'Migración de Telcel' },
      { texto: 'Ofertas más agresivas' },
      { texto: 'Mayor cantidad de datos por recarga' },
      { texto: 'Cambios de prepago a otros esquemas' },
    ],
  },
  {
    id: 'canal',
    titulo: 'Canal',
    icono: 'canal',
    causas: [
      { texto: 'App operador' },
      { texto: 'Banca móvil' },
      { texto: 'Wallets' },
      { texto: 'Recarga automática' },
      { texto: 'Otros retailers' },
      { texto: 'E-commerce' },
    ],
  },
  {
    id: 'comercial',
    titulo: 'Fasti comercial',
    icono: 'comercial',
    causas: [
      { texto: 'Cajero no ofrece recarga', critico: true },
      { texto: 'No existen metas' },
      { texto: 'No existen incentivos' },
      { texto: 'Baja publicidad' },
      { texto: 'Falta de visibilidad' },
      { texto: 'Falta de campañas por operador' },
      { texto: 'Diferencias entre tiendas' },
    ],
  },
  {
    id: 'operacion',
    titulo: 'Fasti operación',
    icono: 'operacion',
    causas: [
      { texto: 'Capacitación' },
      { texto: 'Proceso de captura' },
      { texto: 'Desconocimiento del catálogo' },
      { texto: 'Negación del servicio después de un error', critico: true },
      { texto: 'Disponibilidad del servicio' },
      { texto: 'Lentitud' },
    ],
  },
  {
    id: 'portafolio',
    titulo: 'Portafolio',
    icono: 'portafolio',
    causas: [
      { texto: 'OMV no habilitado' },
      { texto: 'Nueva marca no disponible' },
      { texto: 'Denominación no disponible' },
      { texto: 'Producto no visible' },
    ],
  },
  {
    id: 'tecnologia',
    titulo: 'Tecnología',
    icono: 'tecnologia',
    causas: [
      { texto: 'API' },
      { texto: 'Conectividad tienda' },
      { texto: 'Latencia' },
      { texto: 'Rechazos', critico: true },
      { texto: 'Fallas operador' },
      { texto: 'Incidentes puntuales' },
    ],
  },
];

/* ═══════════════════════════════════════════════════════════════════════════
   8. PALANCAS COMERCIALES
   ═══════════════════════════════════════════════════════════════════════════ */

export const PALANCAS = [
  {
    id: 'visibilidad',
    numero: '01',
    titulo: 'Visibilidad en tienda',
    subtitulo: 'Que se vea que aquí se recarga',
    items: ['Carteles', 'Colgantes', 'Viniles', 'Señalización en caja', 'Monitor', '"Aquí puedes recargar"'],
    acento: 'green',
  },
  {
    id: 'ofrecimiento',
    numero: '02',
    titulo: 'Ofrecimiento del cajero',
    subtitulo: 'La palanca más barata y la menos usada',
    ejemplo: '¿Gusta realizar alguna recarga de tiempo aire?',
    notaEjemplo: 'Ejemplo de referencia, no frase definitiva. La redacción final la define FASTI.',
    items: ['Guion breve', 'Momento del cobro', 'Sin fricción en fila', 'Medible por tienda'],
    acento: 'yellow',
  },
  {
    id: 'incentivos',
    numero: '03',
    titulo: 'Incentivos',
    subtitulo: 'Lo que se mide y se reconoce, se ejecuta',
    items: ['Meta por tienda', 'Meta vs histórico', 'Reconocimientos', 'Premios', 'Concurso mensual'],
    ejemplo: 'RETO FASTI RECARGAS',
    notaEjemplo:
      'Ejemplo conceptual. Se propone sobre la categoría completa y no sólo Telcel, para maximizar la venta total.',
    acento: 'green',
  },
  {
    id: 'portafolio',
    numero: '04',
    titulo: 'Portafolio',
    subtitulo: 'Vender lo que el cliente está pidiendo hoy',
    items: [
      'Habilitar operadores relevantes',
      'Promocionar nuevos operadores',
      'Analizar mix',
      'Detectar demanda no atendida',
    ],
    acento: 'green',
  },
];

/* ═══════════════════════════════════════════════════════════════════════════
   9. DASHBOARD — MOCKUP. Todo lo de aquí es DEMO salvo donde se indique.
   ═══════════════════════════════════════════════════════════════════════════ */

export const DASHBOARD_KPIS = [
  { id: 'venta', label: 'Venta hoy', valor: 148320, formato: 'moneda', origen: 'demo' },
  { id: 'meta', label: 'Meta hoy', valor: 165000, formato: 'moneda', origen: 'demo' },
  { id: 'cumplimiento', label: 'Cumplimiento', valor: 89.9, formato: 'porcentaje', origen: 'demo' },
  { id: 'transacciones', label: 'Transacciones', valor: 1284, formato: 'entero', origen: 'demo' },
  {
    id: 'disponibilidad',
    label: 'Disponibilidad',
    valor: 99.98,
    formato: 'porcentaje2',
    origen: 'vsafe',
    nota: 'Disponibilidad de la plataforma VSAFE. Es el único indicador de esta fila que no es demo.',
  },
];

export const OPERADORES_FILTRO = [
  { id: 'todas', label: 'Todas', color: '#2F6B1C' },
  { id: 'telcel', label: 'Telcel', color: SERIE.telcel },
  { id: 'att', label: 'AT&T', color: SERIE.att },
  { id: 'movistar', label: 'Movistar', color: SERIE.movistar },
  { id: 'bait', label: 'BAIT', color: SERIE.omv },
  { id: 'otros', label: 'Otros', color: SERIE.otros },
];

/* Mezcla por operador para cada tienda (demo). Suma 1.0 */
const mixDemo = (telcel, att, movistar, bait, otros) => ({ telcel, att, movistar, bait, otros });

export const TIENDAS_DEMO = [
  { id: 'FASTI 012', zona: 'Veracruz Centro', venta: 9840, meta: 9500, ultima: '2 min', estado: 'ok', mix: mixDemo(0.58, 0.13, 0.11, 0.14, 0.04) },
  { id: 'FASTI 027', zona: 'Boca del Río', venta: 12470, meta: 12000, ultima: '1 min', estado: 'ok', mix: mixDemo(0.54, 0.14, 0.12, 0.16, 0.04) },
  { id: 'FASTI 034', zona: 'Veracruz Norte', venta: 4120, meta: 8800, ultima: '30 min', estado: 'critico', mix: mixDemo(0.61, 0.12, 0.10, 0.13, 0.04) },
  { id: 'FASTI 051', zona: 'Xalapa', venta: 8930, meta: 9600, ultima: '4 min', estado: 'alerta', mix: mixDemo(0.52, 0.15, 0.13, 0.16, 0.04) },
  { id: 'FASTI 063', zona: 'Córdoba', venta: 7610, meta: 7400, ultima: '3 min', estado: 'ok', mix: mixDemo(0.56, 0.14, 0.11, 0.15, 0.04) },
  { id: 'FASTI 087', zona: 'Orizaba', venta: 5240, meta: 8100, ultima: '12 min', estado: 'critico', mix: mixDemo(0.47, 0.17, 0.14, 0.18, 0.04) },
  { id: 'FASTI 094', zona: 'Veracruz Sur', venta: 10120, meta: 10400, ultima: '2 min', estado: 'alerta', mix: mixDemo(0.55, 0.14, 0.12, 0.15, 0.04) },
  { id: 'FASTI 106', zona: 'Coatzacoalcos', venta: 11380, meta: 11000, ultima: '1 min', estado: 'ok', mix: mixDemo(0.57, 0.13, 0.11, 0.15, 0.04) },
  { id: 'FASTI 112', zona: 'Poza Rica', venta: 6180, meta: 9200, ultima: '8 min', estado: 'critico', mix: mixDemo(0.50, 0.16, 0.13, 0.17, 0.04) },
  { id: 'FASTI 128', zona: 'Minatitlán', venta: 8760, meta: 8500, ultima: '5 min', estado: 'ok', mix: mixDemo(0.56, 0.14, 0.11, 0.15, 0.04) },
  { id: 'FASTI 141', zona: 'Tuxpan', venta: 7290, meta: 7900, ultima: '6 min', estado: 'alerta', mix: mixDemo(0.53, 0.15, 0.12, 0.16, 0.04) },
  { id: 'FASTI 155', zona: 'Veracruz Centro', venta: 9950, meta: 9700, ultima: '2 min', estado: 'ok', mix: mixDemo(0.58, 0.13, 0.11, 0.14, 0.04) },
];

export const ALERTAS_DEMO = [
  {
    id: 'a1',
    nivel: 'critico',
    texto: 'FASTI 034 lleva 30 minutos sin registrar recargas.',
    tienda: 'FASTI 034',
    causasProbables: ['conectividad', 'proceso-caja', 'falla-operador'],
  },
  {
    id: 'a2',
    nivel: 'critico',
    texto: 'Venta Telcel FASTI 087 está 35% debajo del comportamiento esperado.',
    tienda: 'FASTI 087',
    causasProbables: ['mercado-demanda', 'no-ofrecimiento', 'portafolio'],
  },
  {
    id: 'a3',
    nivel: 'alerta',
    texto: 'FASTI 112 presenta múltiples operaciones rechazadas.',
    tienda: 'FASTI 112',
    causasProbables: ['falla-operador', 'lentitud', 'capacitacion'],
  },
  {
    id: 'a4',
    nivel: 'alerta',
    texto: '8 tiendas muestran una caída simultánea.',
    tienda: null,
    causasProbables: ['falla-operador', 'conectividad', 'mercado-demanda'],
  },
];

export const CAUSAS_DIAGNOSTICO = [
  { id: 'mercado-demanda', label: 'Mercado / demanda', grupo: 'Externo' },
  { id: 'falla-operador', label: 'Falla operador', grupo: 'Externo' },
  { id: 'conectividad', label: 'Conectividad', grupo: 'Técnico' },
  { id: 'lentitud', label: 'Lentitud', grupo: 'Técnico' },
  { id: 'proceso-caja', label: 'Proceso caja', grupo: 'Operación' },
  { id: 'capacitacion', label: 'Capacitación', grupo: 'Operación' },
  { id: 'no-ofrecimiento', label: 'No ofrecimiento', grupo: 'Comercial' },
  { id: 'falta-publicidad', label: 'Falta publicidad', grupo: 'Comercial' },
  { id: 'portafolio', label: 'Portafolio', grupo: 'Comercial' },
  { id: 'otro', label: 'Otro', grupo: '—' },
];

/* Curva intradía demo para el dashboard (transacciones por hora) */
export const CURVA_DIA_DEMO = [
  { hora: '07', tx: 22 }, { hora: '08', tx: 48 }, { hora: '09', tx: 71 },
  { hora: '10', tx: 86 }, { hora: '11', tx: 94 }, { hora: '12', tx: 108 },
  { hora: '13', tx: 121 }, { hora: '14', tx: 132 }, { hora: '15', tx: 118 },
  { hora: '16', tx: 104 }, { hora: '17', tx: 112 }, { hora: '18', tx: 126 },
  { hora: '19', tx: 119 }, { hora: '20', tx: 89 }, { hora: '21', tx: 34 },
];

/* ═══════════════════════════════════════════════════════════════════════════
   10. KPI ESTRATÉGICO — penetración (ejemplo ilustrativo)
   ═══════════════════════════════════════════════════════════════════════════ */

export const PENETRACION_EJEMPLO = [
  { tienda: 'Tienda A', tickets: 1200, recargas: 24, penetracion: 2.0 },
  { tienda: 'Tienda B', tickets: 900, recargas: 36, penetracion: 4.0 },
];

/* ═══════════════════════════════════════════════════════════════════════════
   11. INFORMACIÓN QUE NECESITAMOS DE FASTI
   ═══════════════════════════════════════════════════════════════════════════ */

export const SOLICITUD_INFO = [
  {
    id: 'transacciones',
    titulo: 'Transacciones',
    pregunta: '¿Qué pasó exactamente, tienda por tienda?',
    items: ['2025–2026', 'Tienda', 'Fecha', 'Hora', 'Operador', 'Monto', 'Denominación', 'Estatus', 'Rechazos'],
    responde: 'Permite separar caída de mercado y caída de ejecución.',
    prioridad: 1,
  },
  {
    id: 'tiendas',
    titulo: 'Tiendas',
    pregunta: '¿Contra qué universo comparamos?',
    items: ['Catálogo', 'Ubicación', 'Horarios', 'Formato'],
    responde: 'Permite agrupar por zona y formato en lugar de promediar todo.',
    prioridad: 2,
  },
  {
    id: 'trafico',
    titulo: 'Tráfico',
    pregunta: '¿Sigue entrando la misma gente?',
    items: ['Tickets diarios', 'Ticket promedio', 'Si está disponible: tráfico / clientes'],
    responde: 'Es la pieza que distingue el Camino B del Camino C.',
    prioridad: 1,
  },
  {
    id: 'portafolio',
    titulo: 'Portafolio',
    pregunta: '¿Estamos ofreciendo lo que el mercado pide?',
    items: ['Operadores habilitados', 'OMV habilitados', 'Denominaciones', 'Fecha de última actualización'],
    responde: 'Contrasta el catálogo Fasti contra el universo disponible en VSAFE.',
    prioridad: 1,
  },
  {
    id: 'operacion',
    titulo: 'Operación',
    pregunta: '¿El servicio estuvo disponible cuando se pidió?',
    items: ['Histórico de fallas', 'Incidentes', 'Tiempos de respuesta', 'Procedimiento actual'],
    responde: 'Descarta o confirma la hipótesis técnica antes de invertir en comercial.',
    prioridad: 2,
  },
  {
    id: 'comercial',
    titulo: 'Comercial',
    pregunta: '¿Qué se ha intentado ya y cómo funcionó?',
    items: ['Campañas', 'Promociones', 'Material POP', 'Incentivos anteriores'],
    responde: 'Evita repetir lo que ya se probó y aprovecha lo que sí movió la aguja.',
    prioridad: 3,
  },
];

/* ═══════════════════════════════════════════════════════════════════════════
   12. ROADMAP Y PILOTO
   ═══════════════════════════════════════════════════════════════════════════ */

export const FASES = [
  {
    id: 0,
    nombre: 'Datos',
    desc: 'Recopilar información.',
    detalle: 'Recepción y normalización de transacciones, catálogo de tiendas y tráfico.',
    entregable: 'Base transaccional normalizada 2025–2026',
    requiere: 'Los seis bloques de información solicitados a FASTI',
  },
  {
    id: 1,
    nombre: 'Diagnóstico',
    desc: 'Mercado vs Fasti.',
    detalle: 'Separar el efecto de mercado del efecto de ejecución, tienda por tienda.',
    entregable: 'Informe de causas con evidencia por hipótesis',
    requiere: 'Fase 0 completa',
  },
  {
    id: 2,
    nombre: 'Línea base',
    desc: 'Metas por tienda.',
    detalle: 'Definir comportamiento esperado por tienda y por operador, no un promedio de red.',
    entregable: 'Meta y penetración esperada por tienda',
    requiere: 'Diagnóstico validado con FASTI',
  },
  {
    id: 3,
    nombre: 'Piloto',
    desc: '30 días.',
    detalle: 'Cuatro grupos, intervención escalonada, con grupo de control.',
    entregable: 'Tiendas asignadas, material y guion en operación',
    requiere: 'Línea base y selección de tiendas comparables',
  },
  {
    id: 4,
    nombre: 'Medición',
    desc: 'Determinar qué acciones funcionan.',
    detalle: 'Comparar contra control e histórico. Aislar la palanca que sí mueve la venta.',
    entregable: 'Efecto atribuible a cada palanca',
    requiere: '30 días de piloto cerrados',
  },
  {
    id: 5,
    nombre: 'Escalamiento',
    desc: 'Implementar en la red FASTI.',
    detalle: 'Llevar únicamente lo que demostró efecto, con monitoreo permanente.',
    entregable: 'Modelo operativo y monitoreo en la red',
    requiere: 'Resultados del piloto aprobados por Dirección',
  },
];

export const GRUPOS_PILOTO = [
  {
    id: 'A',
    nombre: 'Control',
    desc: 'Operación actual.',
    componentes: [],
    proposito: 'Sin control no hay forma de saber si el cambio lo causó la intervención o el mes.',
    acento: 'neutral',
  },
  {
    id: 'B',
    nombre: 'Visibilidad',
    desc: 'Publicidad + comunicación.',
    componentes: ['Publicidad'],
    proposito: 'Mide cuánto aporta que el cliente sepa que aquí se recarga.',
    acento: 'green',
  },
  {
    id: 'C',
    nombre: 'Venta activa',
    desc: 'Publicidad + ofrecimiento del cajero.',
    componentes: ['Publicidad', 'Ofrecimiento'],
    proposito: 'Aísla el efecto del ofrecimiento por encima de la visibilidad.',
    acento: 'green',
  },
  {
    id: 'D',
    nombre: 'Modelo completo',
    desc: 'Publicidad + ofrecimiento + incentivos + monitoreo.',
    componentes: ['Publicidad', 'Ofrecimiento', 'Incentivos', 'Monitoreo'],
    proposito: 'Techo alcanzable del modelo, para saber cuánto vale escalarlo.',
    acento: 'green',
  },
];

export const KPIS_PILOTO = [
  { id: 'venta', label: 'Venta', unidad: '$', desc: 'Importe total de la categoría, no sólo Telcel.' },
  { id: 'recargas', label: 'Recargas', unidad: '#', desc: 'Número de operaciones exitosas.' },
  { id: 'ticket', label: 'Ticket promedio', unidad: '$', desc: 'Importe medio por recarga.' },
  { id: 'penetracion', label: 'Recargas / 100 tickets', unidad: '%', desc: 'Conversión del tráfico que ya tenemos.' },
  { id: 'crecimiento', label: 'Crecimiento vs histórico', unidad: '%', desc: 'Contra la misma tienda, mismo periodo.' },
  { id: 'cumplimiento', label: 'Cumplimiento meta', unidad: '%', desc: 'Contra la línea base de la Fase 2.' },
  { id: 'mix', label: 'Mix por operador', unidad: '%', desc: 'Detecta migración interna y demanda no atendida.' },
  { id: 'disponibilidad', label: 'Disponibilidad', unidad: '%', desc: 'Tiempo con servicio operable.' },
  { id: 'rechazos', label: 'Rechazos', unidad: '#', desc: 'Operaciones no completadas y su causa.' },
  { id: 'silencio', label: 'Tiempo sin transacciones', unidad: 'min', desc: 'Ventanas de silencio por tienda.' },
];

/* ═══════════════════════════════════════════════════════════════════════════
   13. FUENTES
   ═══════════════════════════════════════════════════════════════════════════ */

export const FUENTES = [
  {
    id: 'ift',
    entidad: 'Instituto Federal de Telecomunicaciones / actual Comisión Reguladora de Telecomunicaciones',
    documento: '«Análisis sobre el mercado de Operadores Móviles Virtuales en México 2025»',
    usoEnEstaPresentacion: 'Total de líneas móviles, participación por operador, líneas OMV y participación de BAIT.',
    nota: 'La información de 2024 corresponde al tercer trimestre.',
  },
  {
    id: 'walmex',
    entidad: 'Wal-Mart de México',
    documento: 'Resultados financieros 2T26',
    usoEnEstaPresentacion: 'Usuarios activos BAIT, crecimiento anual e ingresos trimestrales.',
    nota: 'Métrica de usuarios activos: no equivalente a líneas móviles del IFT.',
  },
  {
    id: 'manual',
    entidad: 'FASTI',
    documento: 'Manual de Identidad Gráfica FASTI 2026',
    usoEnEstaPresentacion: 'Logotipo, variantes autorizadas, proporción cromática y tipografías.',
    nota: 'El manual especifica Pantone. Los valores HEX de esta presentación son equivalentes digitales aproximados, no valores oficiales del manual.',
  },
  {
    id: 'fasti-preliminar',
    entidad: 'FASTI / VENTEKS',
    documento: 'Información preliminar de operación',
    usoEnEstaPresentacion: 'Caída aproximada de 30% en Tiempo Aire, concentrada en Telcel.',
    nota: 'Información preliminar proporcionada por FASTI / VENTEKS. Pendiente de validación mediante datos transaccionales.',
  },
];
