"use client";

import { useEffect, useMemo, useState } from "react";
import Link from "next/link";
import { BellRing, MoreVertical } from "lucide-react";
import { format } from "date-fns";
import { api, ApiError } from "@/lib/api";
import type { AlarmDto } from "@/types";
import { useRealtimeStore } from "@/store/realtimeStore";
import { Card } from "@/components/ui/Card";
import { TableSkeleton } from "@/components/ui/Skeleton";
import { EmptyState } from "@/components/ui/EmptyState";
import { StatusBadge } from "@/components/ui/StatusBadge";
import { severityVisual, alarmStatusVisual, priorityLabel } from "@/lib/status";
import { formatDuration, formatSlaRemaining } from "@/lib/time";
import { AlarmActionModal, type AlarmActionKind } from "@/components/alarms/AlarmActionModal";

const STATUS_FILTERS: { value: string; label: string }[] = [
  { value: "", label: "Todas" },
  { value: "NEW", label: "Nuevas" },
  { value: "UNASSIGNED", label: "Sin asignar" },
  { value: "ACKNOWLEDGED", label: "Reconocidas" },
  { value: "DIAGNOSING", label: "En diagnostico" },
  { value: "RESOLVED", label: "Resueltas" },
  { value: "CLOSED", label: "Cerradas" },
];

const ACTIONS: { kind: AlarmActionKind; label: string }[] = [
  { kind: "acknowledge", label: "Reconocer" },
  { kind: "assign", label: "Asignar" },
  { kind: "priority", label: "Cambiar prioridad" },
  { kind: "start-diagnosis", label: "Iniciar diagnostico" },
  { kind: "create-incident", label: "Crear incidente" },
  { kind: "create-ticket", label: "Crear ticket" },
  { kind: "silence", label: "Silenciar" },
  { kind: "false-positive", label: "Falso positivo" },
  { kind: "duplicate", label: "Duplicada" },
  { kind: "resolve", label: "Resolver" },
  { kind: "close", label: "Cerrar" },
  { kind: "reopen", label: "Reabrir" },
];

function ActionsMenu({ onAction }: { onAction: (kind: AlarmActionKind) => void }) {
  const [open, setOpen] = useState(false);
  return (
    <div className="relative">
      <button
        onClick={() => setOpen((v) => !v)}
        className="flex h-8 w-8 items-center justify-center rounded-lg text-muted hover:bg-surface-muted hover:text-foreground"
      >
        <MoreVertical className="h-4 w-4" />
      </button>
      {open && (
        <>
          <div className="fixed inset-0 z-40" onClick={() => setOpen(false)} />
          <div className="absolute right-0 z-50 mt-1 w-48 rounded-lg border border-border bg-surface py-1 shadow-lg">
            {ACTIONS.map((a) => (
              <button
                key={a.kind}
                onClick={() => {
                  setOpen(false);
                  onAction(a.kind);
                }}
                className="block w-full px-3 py-1.5 text-left text-xs text-foreground hover:bg-surface-muted"
              >
                {a.label}
              </button>
            ))}
          </div>
        </>
      )}
    </div>
  );
}

function SlaCell({ dueAt }: { dueAt: string }) {
  const sla = formatSlaRemaining(dueAt);
  return <span className={sla.breached ? "text-status-critical" : "text-muted"}>{sla.label}</span>;
}

export default function AlarmsPage() {
  const { alarms, setAlarms } = useRealtimeStore();
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [status, setStatus] = useState("NEW");
  const [activeAction, setActiveAction] = useState<{ alarm: AlarmDto; kind: AlarmActionKind } | null>(null);

  function load() {
    api
      .get<AlarmDto[]>("/api/alarms")
      .then(setAlarms)
      .catch((err) => setError(err instanceof ApiError ? err.message : "Error al cargar alarmas"))
      .finally(() => setLoading(false));
  }

  useEffect(load, [setAlarms]);

  const list = useMemo(() => {
    let items = Object.values(alarms);
    if (status) items = items.filter((a) => a.status === status);
    return items.sort((a, b) => new Date(b.raisedAt).getTime() - new Date(a.raisedAt).getTime());
  }, [alarms, status]);

  const allAlarms = useMemo(() => Object.values(alarms), [alarms]);

  return (
    <div className="space-y-4">
      <div className="flex flex-col justify-between gap-3 sm:flex-row sm:items-center">
        <div>
          <h1 className="text-lg font-semibold text-foreground">Centro de Alarmas</h1>
          <p className="text-sm text-muted">Condiciones anormales detectadas por el motor de reglas, en tiempo real</p>
        </div>
        <div className="flex flex-wrap gap-1.5">
          {STATUS_FILTERS.map((s) => (
            <button
              key={s.value}
              onClick={() => setStatus(status === s.value ? "" : s.value)}
              className={`rounded-full px-3 py-1.5 text-xs font-medium transition ${
                status === s.value ? "bg-primary text-primary-foreground" : "bg-surface-muted text-muted hover:text-foreground"
              }`}
            >
              {s.label}
            </button>
          ))}
        </div>
      </div>

      {error && <p className="rounded-lg bg-status-critical/10 px-3 py-2 text-sm text-status-critical">{error}</p>}

      <Card className="overflow-hidden">
        {loading ? (
          <TableSkeleton rows={6} cols={8} />
        ) : list.length === 0 ? (
          <EmptyState icon={BellRing} title="Sin alarmas" description="No hay alarmas que coincidan con el filtro seleccionado." />
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full text-sm">
              <thead className="border-b border-border bg-surface-muted text-left text-xs font-medium text-muted">
                <tr>
                  <th className="px-3 py-2.5">Severidad</th>
                  <th className="px-3 py-2.5">Estado</th>
                  <th className="px-3 py-2.5">Cliente / Sucursal</th>
                  <th className="px-3 py-2.5">Equipo</th>
                  <th className="px-3 py-2.5">Componente</th>
                  <th className="px-3 py-2.5">Codigo</th>
                  <th className="px-3 py-2.5">Descripcion</th>
                  <th className="px-3 py-2.5">Inicio</th>
                  <th className="px-3 py-2.5">Duracion</th>
                  <th className="px-3 py-2.5">Responsable</th>
                  <th className="px-3 py-2.5">SLA</th>
                  <th className="px-3 py-2.5"></th>
                </tr>
              </thead>
              <tbody>
                {list.map((a) => (
                  <tr key={a.id} className="border-b border-border last:border-0 hover:bg-surface-muted/60">
                    <td className="px-3 py-2.5"><StatusBadge visual={severityVisual(a.severity)} /></td>
                    <td className="px-3 py-2.5"><StatusBadge visual={alarmStatusVisual(a.status)} /></td>
                    <td className="px-3 py-2.5 text-muted">
                      <p className="text-foreground">{a.clientName}</p>
                      <p className="text-xs">{a.branchName}</p>
                    </td>
                    <td className="px-3 py-2.5">
                      <Link href={`/devices/${a.deviceId}`} className="font-medium text-foreground hover:text-primary">
                        {a.deviceName}
                      </Link>
                    </td>
                    <td className="px-3 py-2.5 text-xs text-muted">{a.componentName ?? "-"}</td>
                    <td className="px-3 py-2.5 text-xs text-muted">{a.code}</td>
                    <td className="px-3 py-2.5 text-foreground">
                      {a.message}
                      <p className="text-xs text-muted">Prioridad: {priorityLabel(a.priority)}</p>
                    </td>
                    <td className="px-3 py-2.5 text-xs text-muted">{format(new Date(a.raisedAt), "dd/MM HH:mm")}</td>
                    <td className="px-3 py-2.5 text-xs text-muted">{formatDuration(a.raisedAt, a.resolvedAt ?? a.closedAt)}</td>
                    <td className="px-3 py-2.5 text-xs text-muted">{a.assignedToUserName ?? "Sin asignar"}</td>
                    <td className="px-3 py-2.5 text-xs"><SlaCell dueAt={a.slaDueAt} /></td>
                    <td className="px-3 py-2.5">
                      <ActionsMenu onAction={(kind) => setActiveAction({ alarm: a, kind })} />
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </Card>

      {activeAction && (
        <AlarmActionModal
          alarm={activeAction.alarm}
          action={activeAction.kind}
          otherAlarms={allAlarms}
          onClose={() => setActiveAction(null)}
          onDone={() => {
            setActiveAction(null);
            load();
          }}
        />
      )}
    </div>
  );
}
