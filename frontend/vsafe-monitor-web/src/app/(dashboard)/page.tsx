"use client";

import { useEffect, useState, useCallback } from "react";
import {
  Server, Wifi, WifiOff, BellRing, FileWarning, Ticket, Gauge, TimerReset, RefreshCw,
} from "lucide-react";
import {
  BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, Cell,
} from "recharts";
import { api, ApiError } from "@/lib/api";
import type { DashboardSummary } from "@/types";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/Card";
import { Skeleton } from "@/components/ui/Skeleton";
import { deviceStatusVisual } from "@/lib/status";
import { Button } from "@/components/ui/Button";

const STATUS_COLORS: Record<string, string> = {
  ONLINE: "#16a34a",
  ONLINE_WITH_WARNING: "#ca8a04",
  DEGRADED: "#ea580c",
  PARTIAL_SERVICE: "#ea580c",
  OUT_OF_SERVICE: "#dc2626",
  OFFLINE: "#6b7280",
  MAINTENANCE: "#2563eb",
  SECURITY_LOCK: "#dc2626",
  WAITING_FOR_PART: "#6b7280",
  RETIRED: "#6b7280",
  UNKNOWN: "#6b7280",
};

function KpiCard({
  icon: Icon, label, value, hint, tone = "default",
}: {
  icon: typeof Server; label: string; value: string | number; hint?: string; tone?: "default" | "critical" | "warning" | "normal";
}) {
  const toneClass = {
    default: "text-foreground",
    critical: "text-status-critical",
    warning: "text-status-warning",
    normal: "text-status-normal",
  }[tone];

  return (
    <Card>
      <CardContent className="flex items-start justify-between">
        <div>
          <p className="text-xs font-medium text-muted">{label}</p>
          <p className={`mt-1 text-2xl font-semibold ${toneClass}`}>{value}</p>
          {hint && <p className="mt-1 text-xs text-muted">{hint}</p>}
        </div>
        <div className="rounded-lg bg-surface-muted p-2 text-muted">
          <Icon className="h-4.5 w-4.5" />
        </div>
      </CardContent>
    </Card>
  );
}

export default function DashboardPage() {
  const [summary, setSummary] = useState<DashboardSummary | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);

  const load = useCallback(async () => {
    try {
      const data = await api.get<DashboardSummary>("/api/dashboard/summary");
      setSummary(data);
      setError(null);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "No se pudo cargar el dashboard");
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    load();
    const interval = setInterval(load, 20000);
    return () => clearInterval(interval);
  }, [load]);

  return (
    <div className="space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-lg font-semibold text-foreground">Dashboard ejecutivo</h1>
          <p className="text-sm text-muted">Vision general de la operacion VSAFE en tiempo real</p>
        </div>
        <Button variant="secondary" onClick={load}>
          <RefreshCw className="h-3.5 w-3.5" /> Actualizar
        </Button>
      </div>

      {error && <p className="rounded-lg bg-status-critical/10 px-3 py-2 text-sm text-status-critical">{error}</p>}

      {loading && !summary ? (
        <div className="grid grid-cols-2 gap-4 md:grid-cols-4">
          {Array.from({ length: 8 }).map((_, i) => (
            <Skeleton key={i} className="h-24" />
          ))}
        </div>
      ) : summary ? (
        <>
          <div className="grid grid-cols-2 gap-4 md:grid-cols-4">
            <KpiCard icon={Server} label="Equipos totales" value={summary.totalDevices} />
            <KpiCard icon={Wifi} label="En linea" value={summary.onlineDevices} tone="normal" />
            <KpiCard icon={WifiOff} label="Fuera de linea" value={summary.offlineDevices} tone={summary.offlineDevices > 0 ? "critical" : "default"} />
            <KpiCard icon={Gauge} label="Health score promedio" value={`${summary.averageHealthScore}%`} />
            <KpiCard
              icon={BellRing}
              label="Alarmas activas criticas"
              value={summary.activeAlarmsCritical}
              tone={summary.activeAlarmsCritical > 0 ? "critical" : "default"}
              hint={`${summary.activeAlarmsDegraded} degradadas / ${summary.activeAlarmsWarning} advertencia`}
            />
            <KpiCard icon={FileWarning} label="Incidentes abiertos" value={summary.openIncidents} tone={summary.openIncidents > 0 ? "warning" : "default"} />
            <KpiCard icon={Ticket} label="Tickets abiertos" value={summary.openTickets} />
            <KpiCard icon={TimerReset} label="Cumplimiento SLA" value={`${summary.slaComplianceRatePercent}%`} tone={summary.slaComplianceRatePercent < 80 ? "critical" : "normal"} />
          </div>

          <div className="grid grid-cols-1 gap-4 lg:grid-cols-3">
            <Card className="lg:col-span-2">
              <CardHeader>
                <CardTitle>Equipos por estado operativo</CardTitle>
              </CardHeader>
              <CardContent className="h-72">
                <ResponsiveContainer width="100%" height="100%">
                  <BarChart data={summary.statusBreakdown} layout="vertical" margin={{ left: 24 }}>
                    <CartesianGrid strokeDasharray="3 3" horizontal={false} stroke="var(--border)" />
                    <XAxis type="number" allowDecimals={false} stroke="var(--muted)" fontSize={12} />
                    <YAxis
                      type="category"
                      dataKey="status"
                      width={140}
                      stroke="var(--muted)"
                      fontSize={11}
                      tickFormatter={(v) => deviceStatusVisual(v).label}
                    />
                    <Tooltip
                      formatter={(value) => [value, "Equipos"] as [number, string]}
                      labelFormatter={(label) => deviceStatusVisual(label as never).label}
                      contentStyle={{ background: "var(--surface)", border: "1px solid var(--border)", borderRadius: 8, fontSize: 12 }}
                    />
                    <Bar dataKey="count" radius={[0, 4, 4, 0]}>
                      {summary.statusBreakdown.map((entry) => (
                        <Cell key={entry.status} fill={STATUS_COLORS[entry.status] ?? "#6b7280"} />
                      ))}
                    </Bar>
                  </BarChart>
                </ResponsiveContainer>
              </CardContent>
            </Card>

            <Card>
              <CardHeader>
                <CardTitle>Salud por cliente</CardTitle>
              </CardHeader>
              <CardContent className="space-y-3">
                {summary.clientHealth.map((c) => (
                  <div key={c.clientId} className="flex items-center justify-between rounded-lg bg-surface-muted px-3 py-2">
                    <div>
                      <p className="text-sm font-medium text-foreground">{c.clientName}</p>
                      <p className="text-xs text-muted">{c.deviceCount} equipos &middot; {c.activeAlarms} alarmas activas</p>
                    </div>
                    <span className="text-sm font-semibold text-foreground">{c.averageHealthScore}%</span>
                  </div>
                ))}
              </CardContent>
            </Card>
          </div>
        </>
      ) : null}
    </div>
  );
}
