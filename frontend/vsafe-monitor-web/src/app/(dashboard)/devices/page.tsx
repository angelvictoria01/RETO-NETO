"use client";

import { useEffect, useMemo, useState } from "react";
import Link from "next/link";
import { Search, Server } from "lucide-react";
import { api, ApiError } from "@/lib/api";
import type { DeviceListItem } from "@/types";
import { useRealtimeStore } from "@/store/realtimeStore";
import { Card } from "@/components/ui/Card";
import { TableSkeleton } from "@/components/ui/Skeleton";
import { EmptyState } from "@/components/ui/EmptyState";
import { StatusBadge } from "@/components/ui/StatusBadge";
import { deviceStatusVisual } from "@/lib/status";
import { formatDistanceToNow } from "date-fns";
import { es } from "date-fns/locale";

const STATUS_OPTIONS = [
  "ONLINE", "ONLINE_WITH_WARNING", "DEGRADED", "PARTIAL_SERVICE", "OUT_OF_SERVICE",
  "OFFLINE", "MAINTENANCE", "SECURITY_LOCK", "WAITING_FOR_PART", "RETIRED", "UNKNOWN",
];

function MetricBar({ label, value }: { label: string; value: number | null }) {
  const v = value ?? 0;
  const color = v >= 90 ? "bg-status-critical" : v >= 80 ? "bg-status-degraded" : v >= 70 ? "bg-status-warning" : "bg-status-normal";
  return (
    <div className="w-16">
      <div className="flex justify-between text-[10px] text-muted">
        <span>{label}</span>
        <span>{value == null ? "-" : `${Math.round(value)}%`}</span>
      </div>
      <div className="mt-0.5 h-1.5 w-full overflow-hidden rounded-full bg-surface-muted">
        <div className={`h-full ${color}`} style={{ width: `${Math.min(v, 100)}%` }} />
      </div>
    </div>
  );
}

export default function DevicesPage() {
  const { devices, setDevices } = useRealtimeStore();
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [search, setSearch] = useState("");
  const [status, setStatus] = useState("");

  useEffect(() => {
    api
      .get<DeviceListItem[]>("/api/devices")
      .then(setDevices)
      .catch((err) => setError(err instanceof ApiError ? err.message : "Error al cargar equipos"))
      .finally(() => setLoading(false));
  }, [setDevices]);

  const list = useMemo(() => {
    let items = Object.values(devices);
    if (status) items = items.filter((d) => d.status === status);
    if (search) {
      const q = search.toLowerCase();
      items = items.filter(
        (d) => d.name.toLowerCase().includes(q) || d.serialNumber.toLowerCase().includes(q) || d.clientName.toLowerCase().includes(q)
      );
    }
    return items.sort((a, b) => a.name.localeCompare(b.name));
  }, [devices, search, status]);

  return (
    <div className="space-y-4">
      <div className="flex flex-col justify-between gap-3 sm:flex-row sm:items-center">
        <div>
          <h1 className="text-lg font-semibold text-foreground">Equipos</h1>
          <p className="text-sm text-muted">{list.length} equipos mostrados</p>
        </div>
        <div className="flex flex-wrap gap-2">
          <div className="relative">
            <Search className="pointer-events-none absolute left-2.5 top-2.5 h-4 w-4 text-muted" />
            <input
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              placeholder="Buscar por nombre, serie o cliente"
              className="w-64 rounded-lg border border-border bg-surface py-2 pl-8 pr-3 text-sm text-foreground outline-none focus:border-primary"
            />
          </div>
          <select
            value={status}
            onChange={(e) => setStatus(e.target.value)}
            className="rounded-lg border border-border bg-surface px-3 py-2 text-sm text-foreground outline-none focus:border-primary"
          >
            <option value="">Todos los estados</option>
            {STATUS_OPTIONS.map((s) => (
              <option key={s} value={s}>{deviceStatusVisual(s as never).label}</option>
            ))}
          </select>
        </div>
      </div>

      {error && <p className="rounded-lg bg-status-critical/10 px-3 py-2 text-sm text-status-critical">{error}</p>}

      <Card className="overflow-hidden">
        {loading ? (
          <TableSkeleton rows={8} cols={6} />
        ) : list.length === 0 ? (
          <EmptyState icon={Server} title="Sin equipos" description="No hay equipos que coincidan con los filtros aplicados." />
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full text-sm">
              <thead className="border-b border-border bg-surface-muted text-left text-xs font-medium text-muted">
                <tr>
                  <th className="px-4 py-2.5">Equipo</th>
                  <th className="px-4 py-2.5">Cliente / Sucursal</th>
                  <th className="px-4 py-2.5">Estado</th>
                  <th className="px-4 py-2.5">Health</th>
                  <th className="px-4 py-2.5">Recursos</th>
                  <th className="px-4 py-2.5">Ultima comunicacion</th>
                  <th className="px-4 py-2.5">Alarmas</th>
                </tr>
              </thead>
              <tbody>
                {list.map((d) => (
                  <tr key={d.id} className="border-b border-border last:border-0 hover:bg-surface-muted/60">
                    <td className="px-4 py-2.5">
                      <Link href={`/devices/${d.id}`} className="font-medium text-foreground hover:text-primary">
                        {d.name}
                      </Link>
                      <p className="text-xs text-muted">{d.serialNumber} &middot; {d.modelName}</p>
                    </td>
                    <td className="px-4 py-2.5 text-muted">
                      <p className="text-foreground">{d.clientName}</p>
                      <p className="text-xs">{d.branchName}</p>
                    </td>
                    <td className="px-4 py-2.5">
                      <StatusBadge visual={deviceStatusVisual(d.status)} />
                    </td>
                    <td className="px-4 py-2.5">
                      <span className="font-medium text-foreground">{d.healthScore}</span>
                      <span className="text-muted">/100</span>
                    </td>
                    <td className="px-4 py-2.5">
                      <div className="flex gap-2">
                        <MetricBar label="CPU" value={d.lastCpuPercent} />
                        <MetricBar label="MEM" value={d.lastMemoryPercent} />
                        <MetricBar label="DISK" value={d.lastDiskPercent} />
                      </div>
                    </td>
                    <td className="px-4 py-2.5 text-xs text-muted">
                      {d.lastHeartbeatAt
                        ? formatDistanceToNow(new Date(d.lastHeartbeatAt), { addSuffix: true, locale: es })
                        : "Nunca"}
                    </td>
                    <td className="px-4 py-2.5">
                      {d.activeAlarmCount > 0 ? (
                        <span className="rounded-full bg-status-critical/10 px-2 py-0.5 text-xs font-medium text-status-critical">
                          {d.activeAlarmCount}
                        </span>
                      ) : (
                        <span className="text-xs text-muted">-</span>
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
