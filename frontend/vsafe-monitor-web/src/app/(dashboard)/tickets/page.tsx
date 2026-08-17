"use client";

import { useEffect, useMemo, useState } from "react";
import Link from "next/link";
import { Ticket } from "lucide-react";
import { format } from "date-fns";
import { api, ApiError } from "@/lib/api";
import type { TicketDto } from "@/types";
import { useRealtimeStore } from "@/store/realtimeStore";
import { Card } from "@/components/ui/Card";
import { TableSkeleton } from "@/components/ui/Skeleton";
import { EmptyState } from "@/components/ui/EmptyState";
import { ticketStatusLabel } from "@/lib/status";

const PRIORITY_CLASS: Record<string, string> = {
  LOW: "bg-status-normal/10 text-status-normal",
  MEDIUM: "bg-status-warning/10 text-status-warning",
  HIGH: "bg-status-degraded/10 text-status-degraded",
  CRITICAL: "bg-status-critical/10 text-status-critical",
};

const SERVICE_TYPE_LABEL: Record<string, string> = {
  REMOTE: "Remoto",
  ON_SITE: "En sitio",
  PREVENTIVE: "Preventivo",
};

export default function TicketsPage() {
  const { tickets, setTickets } = useRealtimeStore();
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    api
      .get<TicketDto[]>("/api/tickets")
      .then(setTickets)
      .catch((err) => setError(err instanceof ApiError ? err.message : "Error al cargar tickets"))
      .finally(() => setLoading(false));
  }, [setTickets]);

  const list = useMemo(
    () => Object.values(tickets).sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime()),
    [tickets]
  );

  return (
    <div className="space-y-4">
      <div>
        <h1 className="text-lg font-semibold text-foreground">Tickets</h1>
        <p className="text-sm text-muted">Registro formal de atencion ligado a incidentes</p>
      </div>

      {error && <p className="rounded-lg bg-status-critical/10 px-3 py-2 text-sm text-status-critical">{error}</p>}

      <Card className="overflow-hidden">
        {loading ? (
          <TableSkeleton rows={6} cols={6} />
        ) : list.length === 0 ? (
          <EmptyState icon={Ticket} title="Sin tickets" description="Aun no se ha creado ningun ticket." />
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full text-sm">
              <thead className="border-b border-border bg-surface-muted text-left text-xs font-medium text-muted">
                <tr>
                  <th className="px-4 py-2.5">Ticket</th>
                  <th className="px-4 py-2.5">Asunto</th>
                  <th className="px-4 py-2.5">Tipo</th>
                  <th className="px-4 py-2.5">Prioridad</th>
                  <th className="px-4 py-2.5">Estado</th>
                  <th className="px-4 py-2.5">Tecnico</th>
                  <th className="px-4 py-2.5">Programado</th>
                  <th className="px-4 py-2.5">Creado</th>
                </tr>
              </thead>
              <tbody>
                {list.map((t) => (
                  <tr key={t.id} className="border-b border-border last:border-0 hover:bg-surface-muted/60">
                    <td className="px-4 py-2.5">
                      <Link href={`/incidents/${t.incidentId}`} className="font-medium text-foreground hover:text-primary">
                        {t.ticketNumber}
                      </Link>
                    </td>
                    <td className="px-4 py-2.5 text-foreground">{t.subject}</td>
                    <td className="px-4 py-2.5 text-muted">{SERVICE_TYPE_LABEL[t.serviceType] ?? t.serviceType}</td>
                    <td className="px-4 py-2.5">
                      <span className={`rounded-full px-2 py-0.5 text-xs font-medium ${PRIORITY_CLASS[t.priority]}`}>{t.priority}</span>
                    </td>
                    <td className="px-4 py-2.5 text-muted">{ticketStatusLabel(t.status)}</td>
                    <td className="px-4 py-2.5 text-muted">{t.assignedToUserName ?? "Sin asignar"}</td>
                    <td className="px-4 py-2.5 text-xs text-muted">{t.scheduledDate ? format(new Date(t.scheduledDate), "dd/MM HH:mm") : "-"}</td>
                    <td className="px-4 py-2.5 text-xs text-muted">{format(new Date(t.createdAt), "dd/MM HH:mm")}</td>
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
