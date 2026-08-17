"use client";

import { useEffect, useMemo, useState } from "react";
import Link from "next/link";
import { FileWarning } from "lucide-react";
import { format } from "date-fns";
import { api, ApiError } from "@/lib/api";
import type { IncidentDto } from "@/types";
import { useRealtimeStore } from "@/store/realtimeStore";
import { Card } from "@/components/ui/Card";
import { TableSkeleton } from "@/components/ui/Skeleton";
import { EmptyState } from "@/components/ui/EmptyState";
import { StatusBadge } from "@/components/ui/StatusBadge";
import { severityVisual, incidentStatusLabel, priorityLabel } from "@/lib/status";

const STATUS_OPTIONS = ["OPEN", "IN_PROGRESS", "RESOLVED", "CLOSED"];

export default function IncidentsPage() {
  const { incidents, setIncidents } = useRealtimeStore();
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [status, setStatus] = useState("");

  useEffect(() => {
    api
      .get<IncidentDto[]>("/api/incidents")
      .then(setIncidents)
      .catch((err) => setError(err instanceof ApiError ? err.message : "Error al cargar incidentes"))
      .finally(() => setLoading(false));
  }, [setIncidents]);

  const list = useMemo(() => {
    let items = Object.values(incidents);
    if (status) items = items.filter((i) => i.status === status);
    return items.sort((a, b) => new Date(b.openedAt).getTime() - new Date(a.openedAt).getTime());
  }, [incidents, status]);

  return (
    <div className="space-y-4">
      <div className="flex flex-col justify-between gap-3 sm:flex-row sm:items-center">
        <div>
          <h1 className="text-lg font-semibold text-foreground">Incidentes</h1>
          <p className="text-sm text-muted">Afectaciones operativas que requieren seguimiento</p>
        </div>
        <div className="flex flex-wrap gap-1.5">
          {STATUS_OPTIONS.map((s) => (
            <button
              key={s}
              onClick={() => setStatus(status === s ? "" : s)}
              className={`rounded-full px-3 py-1.5 text-xs font-medium transition ${
                status === s ? "bg-primary text-primary-foreground" : "bg-surface-muted text-muted hover:text-foreground"
              }`}
            >
              {incidentStatusLabel(s as never)}
            </button>
          ))}
        </div>
      </div>

      {error && <p className="rounded-lg bg-status-critical/10 px-3 py-2 text-sm text-status-critical">{error}</p>}

      <Card className="overflow-hidden">
        {loading ? (
          <TableSkeleton rows={6} cols={6} />
        ) : list.length === 0 ? (
          <EmptyState icon={FileWarning} title="Sin incidentes" description="No hay incidentes que coincidan con el filtro seleccionado." />
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full text-sm">
              <thead className="border-b border-border bg-surface-muted text-left text-xs font-medium text-muted">
                <tr>
                  <th className="px-4 py-2.5">Folio</th>
                  <th className="px-4 py-2.5">Severidad</th>
                  <th className="px-4 py-2.5">Titulo</th>
                  <th className="px-4 py-2.5">Prioridad</th>
                  <th className="px-4 py-2.5">Estado</th>
                  <th className="px-4 py-2.5">Responsable</th>
                  <th className="px-4 py-2.5">Abierto</th>
                  <th className="px-4 py-2.5">SLA</th>
                </tr>
              </thead>
              <tbody>
                {list.map((i) => (
                  <tr key={i.id} className="border-b border-border last:border-0 hover:bg-surface-muted/60">
                    <td className="px-4 py-2.5 text-xs font-medium text-foreground">{i.folioNumber}</td>
                    <td className="px-4 py-2.5"><StatusBadge visual={severityVisual(i.severity)} /></td>
                    <td className="px-4 py-2.5">
                      <Link href={`/incidents/${i.id}`} className="font-medium text-foreground hover:text-primary">
                        {i.title}
                      </Link>
                      <p className="text-xs text-muted">{i.clientName} &middot; {i.branchName}</p>
                    </td>
                    <td className="px-4 py-2.5 text-muted">{priorityLabel(i.priority)}</td>
                    <td className="px-4 py-2.5 text-muted">{incidentStatusLabel(i.status)}</td>
                    <td className="px-4 py-2.5 text-muted">{i.assignedToUserName ?? "Sin asignar"}</td>
                    <td className="px-4 py-2.5 text-xs text-muted">{format(new Date(i.openedAt), "dd/MM HH:mm")}</td>
                    <td className="px-4 py-2.5">
                      {i.slaBreached ? (
                        <span className="rounded-full bg-status-critical/10 px-2 py-0.5 text-xs font-medium text-status-critical">Incumplido</span>
                      ) : (
                        <span className="rounded-full bg-status-normal/10 px-2 py-0.5 text-xs font-medium text-status-normal">En tiempo</span>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </Card>
    </div>
  );
}
