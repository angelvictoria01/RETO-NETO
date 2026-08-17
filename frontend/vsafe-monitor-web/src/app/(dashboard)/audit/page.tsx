"use client";

import { useEffect, useState } from "react";
import { ScrollText } from "lucide-react";
import { format } from "date-fns";
import { api, ApiError } from "@/lib/api";
import type { TimelineEntry } from "@/types";
import { Card } from "@/components/ui/Card";
import { TableSkeleton } from "@/components/ui/Skeleton";
import { EmptyState } from "@/components/ui/EmptyState";

export default function AuditPage() {
  const [entries, setEntries] = useState<TimelineEntry[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    api
      .get<TimelineEntry[]>("/api/audit?take=300")
      .then(setEntries)
      .catch((err) => setError(err instanceof ApiError ? err.message : "Error al cargar auditoria"))
      .finally(() => setLoading(false));
  }, []);

  return (
    <div className="space-y-4">
      <div>
        <h1 className="text-lg font-semibold text-foreground">Auditoria</h1>
        <p className="text-sm text-muted">Registro inmutable de toda la actividad de la plataforma</p>
      </div>

      {error && <p className="rounded-lg bg-status-critical/10 px-3 py-2 text-sm text-status-critical">{error}</p>}

      <Card className="overflow-hidden">
        {loading ? (
          <TableSkeleton rows={10} cols={5} />
        ) : entries.length === 0 ? (
          <EmptyState icon={ScrollText} title="Sin actividad" />
        ) : (
          <div className="max-h-[70vh] overflow-auto">
            <table className="w-full text-sm">
              <thead className="sticky top-0 border-b border-border bg-surface-muted text-left text-xs font-medium text-muted">
                <tr>
                  <th className="px-4 py-2.5">Fecha</th>
                  <th className="px-4 py-2.5">Entidad</th>
                  <th className="px-4 py-2.5">Accion</th>
                  <th className="px-4 py-2.5">Usuario</th>
                  <th className="px-4 py-2.5">Detalle</th>
                </tr>
              </thead>
              <tbody>
                {entries.map((e, idx) => (
                  <tr key={idx} className="border-b border-border last:border-0 hover:bg-surface-muted/60">
                    <td className="px-4 py-2.5 text-xs text-muted">{format(new Date(e.timestamp), "dd/MM/yyyy HH:mm:ss")}</td>
                    <td className="px-4 py-2.5 text-foreground">{e.entityType}</td>
                    <td className="px-4 py-2.5 text-muted">{e.action}</td>
                    <td className="px-4 py-2.5 text-muted">{e.performedByUserName ?? "Sistema"}</td>
                    <td className="px-4 py-2.5 text-xs text-muted">{e.detailsJson ?? "-"}</td>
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
