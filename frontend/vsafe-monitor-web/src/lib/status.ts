import {
  CheckCircle2, AlertTriangle, AlertOctagon, XCircle, WifiOff, Wrench, Lock, PackageSearch,
  Archive, HelpCircle, AlertCircle, UserX, UserCheck, Eye, Search, Wifi, Clock, Package,
  Calendar, HardHat, RotateCcw, XOctagon, Copy, BellOff, type LucideIcon,
} from "lucide-react";
import type { DeviceStatus, Severity, AlarmStatus, AlarmPriority, IncidentStatus, TicketStatus } from "@/types";

export interface StatusVisual {
  label: string;
  colorClass: string;
  bgClass: string;
  dotClass: string;
  icon: LucideIcon;
}

const DEVICE_STATUS_MAP: Record<DeviceStatus, StatusVisual> = {
  ONLINE: { label: "En linea", colorClass: "text-status-normal", bgClass: "bg-status-normal/10", dotClass: "bg-status-normal", icon: CheckCircle2 },
  ONLINE_WITH_WARNING: { label: "En linea (advertencia)", colorClass: "text-status-warning", bgClass: "bg-status-warning/10", dotClass: "bg-status-warning", icon: AlertTriangle },
  DEGRADED: { label: "Degradado", colorClass: "text-status-degraded", bgClass: "bg-status-degraded/10", dotClass: "bg-status-degraded", icon: AlertTriangle },
  PARTIAL_SERVICE: { label: "Servicio parcial", colorClass: "text-status-degraded", bgClass: "bg-status-degraded/10", dotClass: "bg-status-degraded", icon: AlertOctagon },
  OUT_OF_SERVICE: { label: "Fuera de servicio", colorClass: "text-status-critical", bgClass: "bg-status-critical/10", dotClass: "bg-status-critical", icon: XCircle },
  OFFLINE: { label: "Sin comunicacion", colorClass: "text-status-offline", bgClass: "bg-status-offline/10", dotClass: "bg-status-offline", icon: WifiOff },
  MAINTENANCE: { label: "Mantenimiento", colorClass: "text-status-maintenance", bgClass: "bg-status-maintenance/10", dotClass: "bg-status-maintenance", icon: Wrench },
  SECURITY_LOCK: { label: "Bloqueo de seguridad", colorClass: "text-status-critical", bgClass: "bg-status-critical/10", dotClass: "bg-status-critical", icon: Lock },
  WAITING_FOR_PART: { label: "Esperando refaccion", colorClass: "text-status-offline", bgClass: "bg-status-offline/10", dotClass: "bg-status-offline", icon: PackageSearch },
  RETIRED: { label: "Retirado", colorClass: "text-status-offline", bgClass: "bg-status-offline/10", dotClass: "bg-status-offline", icon: Archive },
  UNKNOWN: { label: "Desconocido", colorClass: "text-status-offline", bgClass: "bg-status-offline/10", dotClass: "bg-status-offline", icon: HelpCircle },
};

const SEVERITY_MAP: Record<Severity, StatusVisual> = {
  NORMAL: { label: "Normal", colorClass: "text-status-normal", bgClass: "bg-status-normal/10", dotClass: "bg-status-normal", icon: CheckCircle2 },
  WARNING: { label: "Advertencia", colorClass: "text-status-warning", bgClass: "bg-status-warning/10", dotClass: "bg-status-warning", icon: AlertTriangle },
  DEGRADED: { label: "Degradado", colorClass: "text-status-degraded", bgClass: "bg-status-degraded/10", dotClass: "bg-status-degraded", icon: AlertOctagon },
  CRITICAL: { label: "Critico", colorClass: "text-status-critical", bgClass: "bg-status-critical/10", dotClass: "bg-status-critical", icon: XCircle },
};

const ALARM_STATUS_MAP: Record<AlarmStatus, StatusVisual> = {
  NEW: { label: "Nueva", colorClass: "text-status-critical", bgClass: "bg-status-critical/10", dotClass: "bg-status-critical", icon: AlertCircle },
  UNASSIGNED: { label: "Sin asignar", colorClass: "text-status-warning", bgClass: "bg-status-warning/10", dotClass: "bg-status-warning", icon: UserX },
  ASSIGNED: { label: "Asignada", colorClass: "text-status-warning", bgClass: "bg-status-warning/10", dotClass: "bg-status-warning", icon: UserCheck },
  ACKNOWLEDGED: { label: "Reconocida", colorClass: "text-status-warning", bgClass: "bg-status-warning/10", dotClass: "bg-status-warning", icon: Eye },
  DIAGNOSING: { label: "En diagnostico", colorClass: "text-status-warning", bgClass: "bg-status-warning/10", dotClass: "bg-status-warning", icon: Search },
  REMOTE_ATTENTION: { label: "Atencion remota", colorClass: "text-status-warning", bgClass: "bg-status-warning/10", dotClass: "bg-status-warning", icon: Wifi },
  WAITING_FOR_CUSTOMER: { label: "Espera de cliente", colorClass: "text-status-maintenance", bgClass: "bg-status-maintenance/10", dotClass: "bg-status-maintenance", icon: Clock },
  WAITING_FOR_PART: { label: "Espera de refaccion", colorClass: "text-status-maintenance", bgClass: "bg-status-maintenance/10", dotClass: "bg-status-maintenance", icon: Package },
  VISIT_SCHEDULED: { label: "Visita programada", colorClass: "text-status-maintenance", bgClass: "bg-status-maintenance/10", dotClass: "bg-status-maintenance", icon: Calendar },
  TECHNICIAN_ON_SITE: { label: "Tecnico en sitio", colorClass: "text-status-warning", bgClass: "bg-status-warning/10", dotClass: "bg-status-warning", icon: HardHat },
  RESOLVED: { label: "Resuelta", colorClass: "text-status-normal", bgClass: "bg-status-normal/10", dotClass: "bg-status-normal", icon: CheckCircle2 },
  CLOSED: { label: "Cerrada", colorClass: "text-status-normal", bgClass: "bg-status-normal/10", dotClass: "bg-status-normal", icon: CheckCircle2 },
  REOPENED: { label: "Reabierta", colorClass: "text-status-critical", bgClass: "bg-status-critical/10", dotClass: "bg-status-critical", icon: RotateCcw },
  FALSE_POSITIVE: { label: "Falso positivo", colorClass: "text-status-offline", bgClass: "bg-status-offline/10", dotClass: "bg-status-offline", icon: XOctagon },
  DUPLICATE: { label: "Duplicada", colorClass: "text-status-offline", bgClass: "bg-status-offline/10", dotClass: "bg-status-offline", icon: Copy },
  SUPPRESSED: { label: "Silenciada", colorClass: "text-status-offline", bgClass: "bg-status-offline/10", dotClass: "bg-status-offline", icon: BellOff },
  MAINTENANCE: { label: "En mantenimiento", colorClass: "text-status-maintenance", bgClass: "bg-status-maintenance/10", dotClass: "bg-status-maintenance", icon: Wrench },
};

const PRIORITY_LABEL: Record<AlarmPriority, string> = {
  LOW: "Baja",
  MEDIUM: "Media",
  HIGH: "Alta",
  CRITICAL: "Critica",
};

const INCIDENT_STATUS_LABEL: Record<IncidentStatus, string> = {
  OPEN: "Abierto",
  IN_PROGRESS: "En progreso",
  RESOLVED: "Resuelto",
  CLOSED: "Cerrado",
};

const TICKET_STATUS_LABEL: Record<TicketStatus, string> = {
  OPEN: "Abierto",
  IN_PROGRESS: "En progreso",
  PENDING: "Pendiente",
  RESOLVED: "Resuelto",
  CLOSED: "Cerrado",
};

export function deviceStatusVisual(status: DeviceStatus): StatusVisual {
  return DEVICE_STATUS_MAP[status] ?? DEVICE_STATUS_MAP.UNKNOWN;
}

export function severityVisual(severity: Severity): StatusVisual {
  return SEVERITY_MAP[severity] ?? SEVERITY_MAP.WARNING;
}

export function alarmStatusVisual(status: AlarmStatus): StatusVisual {
  return ALARM_STATUS_MAP[status] ?? ALARM_STATUS_MAP.NEW;
}

export function alarmStatusLabel(status: AlarmStatus): string {
  return ALARM_STATUS_MAP[status]?.label ?? status;
}

export function priorityLabel(priority: AlarmPriority): string {
  return PRIORITY_LABEL[priority] ?? priority;
}

export function incidentStatusLabel(status: IncidentStatus): string {
  return INCIDENT_STATUS_LABEL[status] ?? status;
}

export function ticketStatusLabel(status: TicketStatus): string {
  return TICKET_STATUS_LABEL[status] ?? status;
}
