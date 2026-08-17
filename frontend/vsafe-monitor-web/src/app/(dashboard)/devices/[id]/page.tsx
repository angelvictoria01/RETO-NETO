"use client";

import { useEffect, useState, useCallback } from "react";
import { useParams, useRouter } from "next/navigation";
import { ArrowLeft, Cpu, HardDrive, MemoryStick, Wifi, Wrench, RefreshCw } from "lucide-react";
import {
  LineChart, Line, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, Legend,
} from "recharts";
import { format } from "date-fns";
import { api, ApiError } from "@/lib/api";
import type { DeviceDetail, RemoteActionDto } from "@/types";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/Card";
import { Skeleton } from "@/components/ui/Skeleton";
import { StatusBadge } from "@/components/ui/StatusBadge";
import { deviceStatusVisual } from "@/lib/status";
import { Button } from "@/components/ui/Button";
import { ConfirmDialog } from "@/components/ui/ConfirmDialog";
import { useAuthStore } from "@/store/authStore";
import { useRealtimeStore } from "@/store/realtimeStore";

const REMOTE_ACTIONS = [
  { value: "REMOTE_DIAGNOSTIC", label: "Diagnostico remoto" },
  { value: "RESTART_SERVICE", label: "Reiniciar servicio" },
  { value: "RESTART_APPLICATION", label: "Reiniciar aplicacion" },
  { value: "REBOOT_DEVICE", label: "Reiniciar equipo" },
  { value: "CLEAR_JAM", label: "Limpiar atasco" },
  { value: "UNLOCK_DOOR_REMOTE", label: "Desbloquear puerta" },
  { value: "PING", label: "Ping" },
];

export default function DeviceDetailPage() {
  const params = useParams<{ id: string }>();
  const router = useRouter();
  const userId = useAuthStore((s) => s.userId);
  const deviceFromStore = useRealtimeStore((s) => s.devices[params.id]);

  const [detail, setDetail] = useState<DeviceDetail | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [pendingAction, setPendingAction] = useState<string | null>(null);
  const [executing, setExecuting] = useState(false);
  const [actionFeedback, setActionFeedback] = useState<string | null>(null);
  const [recentActions, setRecentActions] = useState<RemoteActionDto[]>([]);

  const load = useCallback(async () => {
    try {
      const [d, actions] = await Promise.all([
        api.get<DeviceDetail>(`/api/devices/${params.id}`),
        api.get<RemoteActionDto[]>(`/api/remote-actions?deviceId=${params.id}`),
      ]);
      setDetail(d);
      setRecentActions(actions);
      setError(null);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "No se pudo cargar el equipo");
    } finally {
      setLoading(false);
    }
  }, [params.id]);

  useEffect(() => {
    load();
  }, [load]);

  // Refleja el estado en vivo empujado por SignalR (status/health/ultimo heartbeat) sin esperar refresh manual.
  useEffect(() => {
    if (!deviceFromStore || !detail) return;
    setDetail((prev) =>
      prev
        ? {
            ...prev,
            status: deviceFromStore.status,
            isOnline: deviceFromStore.isOnline,
            healthScore: deviceFromStore.healthScore,
            lastHeartbeatAt: deviceFromStore.lastHeartbeatAt,
            lastCpuPercent: deviceFromStore.lastCpuPercent,
            lastMemoryPercent: deviceFromStore.lastMemoryPercent,
            lastDiskPercent: deviceFromStore.lastDiskPercent,
          }
        : prev
    );
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [deviceFromStore]);

  async function executeAction(actionType: string) {
    if (!detail || !userId) return;
    setExecuting(true);
    try {
      await api.post("/api/remote-actions", {
        deviceId: detail.id,
        actionType,
        requestedByUserId: userId,
      });
      setActionFeedback(`Comando "${actionType}" enviado al equipo. Esperando respuesta...`);
      setTimeout(load, 4000);
    } catch (err) {
      setActionFeedback(err instanceof ApiError ? err.message : "No se pudo ejecutar la accion");
    } finally {
      setExecuting(false);
      setPendingAction(null);
    }
  }

  if (loading) {
    return (
      <div className="space-y-4">
        <Skeleton className="h-8 w-64" />
        <Skeleton className="h-40" />
        <Skeleton className="h-72" />
      </div>
    );
  }

  if (error || !detail) {
    return <p className="rounded-lg bg-status-critical/10 px-3 py-2 text-sm text-status-critical">{error ?? "Equipo no encontrado"}</p>;
  }

  const visual = deviceStatusVisual(detail.status);
  const chartData = detail.recentTelemetry.map((t) => ({
    time: format(new Date(t.timestamp), "HH:mm"),
    CPU: Math.round(t.cpuPercent),
    Memoria: Math.round(t.memoryPercent),
    Disco: Math.round(t.diskPercent),
  }));

  return (
    <div className="space-y-5">
      <button onClick={() => router.push("/devices")} className="flex items-center gap-1.5 text-sm text-muted hover:text-foreground">
        <ArrowLeft className="h-4 w-4" /> Volver a equipos
      </button>

      <div className="flex flex-wrap items-start justify-between gap-3">
        <div>
          <div className="flex items-center gap-2">
            <h1 className="text-lg font-semibold text-foreground">{detail.name}</h1>
            <StatusBadge visual={visual} />
          </div>
          <p className="text-sm text-muted">
            {detail.serialNumber} &middot; {detail.modelName} &middot; {detail.clientName} / {detail.branchName}, {detail.city}
          </p>
        </div>
        <Button variant="secondary" onClick={load}>
          <RefreshCw className="h-3.5 w-3.5" /> Actualizar
        </Button>
      </div>

      <div className="grid grid-cols-2 gap-4 md:grid-cols-4">
        <Card><CardContent><p className="text-xs text-muted">Health Score</p><p className="mt-1 text-2xl font-semibold text-foreground">{detail.healthScore}</p></CardContent></Card>
        <Card><CardContent><p className="text-xs text-muted flex items-center gap-1"><Cpu className="h-3.5 w-3.5" />CPU</p><p className="mt-1 text-2xl font-semibold text-foreground">{detail.lastCpuPercent?.toFixed(0) ?? "-"}%</p></CardContent></Card>
        <Card><CardContent><p className="text-xs text-muted flex items-center gap-1"><MemoryStick className="h-3.5 w-3.5" />Memoria</p><p className="mt-1 text-2xl font-semibold text-foreground">{detail.lastMemoryPercent?.toFixed(0) ?? "-"}%</p></CardContent></Card>
        <Card><CardContent><p className="text-xs text-muted flex items-center gap-1"><HardDrive className="h-3.5 w-3.5" />Disco</p><p className="mt-1 text-2xl font-semibold text-foreground">{detail.lastDiskPercent?.toFixed(0) ?? "-"}%</p></CardContent></Card>
      </div>

      <Card>
        <CardHeader className="flex items-center justify-between">
          <CardTitle>Telemetria (ultimas 24h)</CardTitle>
          <span className="flex items-center gap-1.5 text-xs text-muted">
            <Wifi className="h-3.5 w-3.5" />
            {detail.lastHeartbeatAt ? `Ultimo heartbeat: ${format(new Date(detail.lastHeartbeatAt), "dd/MM HH:mm:ss")}` : "Sin heartbeat registrado"}
          </span>
        </CardHeader>
        <CardContent className="h-72">
          {chartData.length === 0 ? (
            <div className="flex h-full items-center justify-center text-sm text-muted">Sin datos de telemetria recientes</div>
          ) : (
            <ResponsiveContainer width="100%" height="100%">
              <LineChart data={chartData}>
                <CartesianGrid strokeDasharray="3 3" stroke="var(--border)" />
                <XAxis dataKey="time" stroke="var(--muted)" fontSize={11} />
                <YAxis stroke="var(--muted)" fontSize={11} domain={[0, 100]} />
                <Tooltip contentStyle={{ background: "var(--surface)", border: "1px solid var(--border)", borderRadius: 8, fontSize: 12 }} />
                <Legend wrapperStyle={{ fontSize: 12 }} />
                <Line type="monotone" dataKey="CPU" stroke="#3b82f6" strokeWidth={2} dot={false} />
                <Line type="monotone" dataKey="Memoria" stroke="#a855f7" strokeWidth={2} dot={false} />
                <Line type="monotone" dataKey="Disco" stroke="#ea580c" strokeWidth={2} dot={false} />
              </LineChart>
            </ResponsiveContainer>
          )}
        </CardContent>
      </Card>

      <div className="grid grid-cols-1 gap-4 lg:grid-cols-2">
        <Card>
          <CardHeader><CardTitle>Componentes</CardTitle></CardHeader>
          <CardContent className="space-y-2">
            {detail.components.length === 0 ? (
              <p className="text-sm text-muted">Sin componentes registrados</p>
            ) : (
              detail.components.map((c) => (
                <div key={c.id} className="flex items-center justify-between rounded-lg bg-surface-muted px-3 py-2 text-sm">
                  <div>
                    <p className="font-medium text-foreground">{c.name}</p>
                    <p className="text-xs text-muted">{c.type}</p>
                  </div>
                  <div className="text-right">
                    <p className="text-xs font-medium text-foreground">{c.lastValue ?? "-"}</p>
                    <p className="text-xs text-muted">{c.status}</p>
                  </div>
                </div>
              ))
            )}
          </CardContent>
        </Card>

        <Card>
          <CardHeader><CardTitle className="flex items-center gap-1.5"><Wrench className="h-4 w-4" />Acciones remotas simuladas</CardTitle></CardHeader>
          <CardContent className="space-y-3">
            <p className="text-xs text-muted">
              Diagnostico remoto y comandos de remediacion, enviados por MQTT y respondidos por el equipo simulado.
            </p>
            <div className="flex flex-wrap gap-2">
              {REMOTE_ACTIONS.map((a) => (
                <Button key={a.value} variant="secondary" onClick={() => setPendingAction(a.value)}>
                  {a.label}
                </Button>
              ))}
            </div>
            {actionFeedback && <p className="rounded-lg bg-primary/10 px-3 py-2 text-xs text-primary">{actionFeedback}</p>}

            {recentActions.length > 0 && (
              <div className="mt-3 space-y-1.5 border-t border-border pt-3">
                <p className="text-xs font-medium text-muted">Historial reciente</p>
                {recentActions.slice(0, 5).map((a) => (
                  <div key={a.id} className="flex items-center justify-between text-xs">
                    <span className="text-foreground">{a.actionType}</span>
                    <span className="text-muted">{a.status}</span>
                  </div>
                ))}
              </div>
            )}
          </CardContent>
        </Card>
      </div>

      <ConfirmDialog
        open={pendingAction !== null}
        title="Ejecutar accion remota"
        description={`Se enviara el comando "${pendingAction}" al equipo ${detail.serialNumber}. Esta accion queda registrada en la auditoria.`}
        confirmLabel="Ejecutar"
        loading={executing}
        onCancel={() => setPendingAction(null)}
        onConfirm={() => pendingAction && executeAction(pendingAction)}
      />
    </div>
  );
}
