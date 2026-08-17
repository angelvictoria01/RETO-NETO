"use client";

import { useEffect, useMemo, useState } from "react";
import { Cpu, PlayCircle, StopCircle, Zap } from "lucide-react";
import { api, ApiError } from "@/lib/api";
import type { DeviceListItem, ScenarioCatalogItem } from "@/types";
import { useRealtimeStore } from "@/store/realtimeStore";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/Card";
import { Button } from "@/components/ui/Button";
import { deviceStatusVisual } from "@/lib/status";
import { StatusBadge } from "@/components/ui/StatusBadge";

export default function SimulatorControlPage() {
  const { devices, setDevices } = useRealtimeStore();
  const [scenarios, setScenarios] = useState<ScenarioCatalogItem[]>([]);
  const [deviceId, setDeviceId] = useState("");
  const [eventType, setEventType] = useState("");
  const [severity, setSeverity] = useState("");
  const [duration, setDuration] = useState(60);
  const [loading, setLoading] = useState(true);
  const [busy, setBusy] = useState(false);
  const [feedback, setFeedback] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    Promise.all([
      api.get<DeviceListItem[]>("/api/devices"),
      api.get<ScenarioCatalogItem[]>("/api/simulator/scenarios"),
    ])
      .then(([d, s]) => {
        setDevices(d);
        setScenarios(s);
        if (d.length > 0) setDeviceId(d[0].id);
        if (s.length > 0) {
          setEventType(s[0].eventType);
          setSeverity(s[0].defaultSeverity);
        }
      })
      .catch((err) => setError(err instanceof ApiError ? err.message : "No se pudo cargar el panel"))
      .finally(() => setLoading(false));
  }, [setDevices]);

  const deviceList = useMemo(() => Object.values(devices).sort((a, b) => a.name.localeCompare(b.name)), [devices]);
  const selectedDevice = devices[deviceId];
  const selectedScenario = scenarios.find((s) => s.eventType === eventType);

  function handleScenarioChange(value: string) {
    setEventType(value);
    const scenario = scenarios.find((s) => s.eventType === value);
    if (scenario) setSeverity(scenario.defaultSeverity);
  }

  async function activate() {
    if (!deviceId || !eventType) return;
    setBusy(true);
    setError(null);
    setFeedback(null);
    try {
      await api.post("/api/simulator/scenarios/activate", { deviceId, eventType, severity, durationSeconds: duration });
      setFeedback(`Falla "${selectedScenario?.label}" activada en ${selectedDevice?.name}. Se normalizara sola en ${duration}s o puedes forzarlo abajo.`);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "No se pudo activar el escenario");
    } finally {
      setBusy(false);
    }
  }

  async function normalize() {
    if (!deviceId || !eventType) return;
    setBusy(true);
    setError(null);
    setFeedback(null);
    try {
      await api.post("/api/simulator/scenarios/normalize", { deviceId, eventType });
      setFeedback(`Solicitud de normalizacion enviada a ${selectedDevice?.name}.`);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "No se pudo normalizar el escenario");
    } finally {
      setBusy(false);
    }
  }

  async function attackCombo() {
    if (!deviceId) return;
    setBusy(true);
    setError(null);
    setFeedback(null);
    try {
      await api.post("/api/simulator/scenarios/attack-combo", { deviceId });
      setFeedback(`Secuencia de ataque fisico combinado iniciada en ${selectedDevice?.name} (vibracion -> temperatura -> perdida de energia).`);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "No se pudo iniciar la secuencia");
    } finally {
      setBusy(false);
    }
  }

  const categories = Array.from(new Set(scenarios.map((s) => s.category)));

  return (
    <div className="space-y-4">
      <div>
        <h1 className="text-lg font-semibold text-foreground">Panel de control del simulador</h1>
        <p className="text-sm text-muted">Activa o normaliza manualmente fallas en cualquier equipo simulado para demostrar el flujo en vivo</p>
      </div>

      {error && <p className="rounded-lg bg-status-critical/10 px-3 py-2 text-sm text-status-critical">{error}</p>}
      {feedback && <p className="rounded-lg bg-primary/10 px-3 py-2 text-sm text-primary">{feedback}</p>}

      <div className="grid grid-cols-1 gap-4 lg:grid-cols-3">
        <Card className="lg:col-span-2">
          <CardHeader><CardTitle className="flex items-center gap-1.5"><Cpu className="h-4 w-4" />Escenario manual</CardTitle></CardHeader>
          <CardContent className="space-y-4">
            <div>
              <label className="mb-1 block text-xs font-medium text-muted">Equipo</label>
              <select value={deviceId} onChange={(e) => setDeviceId(e.target.value)} className="w-full rounded-lg border border-border bg-background px-3 py-2 text-sm text-foreground outline-none focus:border-primary" disabled={loading}>
                {deviceList.map((d) => (
                  <option key={d.id} value={d.id}>{d.name} ({d.serialNumber})</option>
                ))}
              </select>
              {selectedDevice && (
                <div className="mt-1.5">
                  <StatusBadge visual={deviceStatusVisual(selectedDevice.status)} />
                </div>
              )}
            </div>

            <div>
              <label className="mb-1 block text-xs font-medium text-muted">Escenario</label>
              <select value={eventType} onChange={(e) => handleScenarioChange(e.target.value)} className="w-full rounded-lg border border-border bg-background px-3 py-2 text-sm text-foreground outline-none focus:border-primary" disabled={loading}>
                {categories.map((cat) => (
                  <optgroup key={cat} label={cat}>
                    {scenarios.filter((s) => s.category === cat).map((s) => (
                      <option key={s.eventType} value={s.eventType}>{s.label}</option>
                    ))}
                  </optgroup>
                ))}
              </select>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="mb-1 block text-xs font-medium text-muted">Severidad</label>
                <select value={severity} onChange={(e) => setSeverity(e.target.value)} className="w-full rounded-lg border border-border bg-background px-3 py-2 text-sm text-foreground outline-none focus:border-primary">
                  <option value="WARNING">Advertencia</option>
                  <option value="DEGRADED">Degradado</option>
                  <option value="CRITICAL">Critico</option>
                </select>
              </div>
              <div>
                <label className="mb-1 block text-xs font-medium text-muted">Duracion (segundos)</label>
                <input type="number" min={10} max={3600} value={duration} onChange={(e) => setDuration(Number(e.target.value))} className="w-full rounded-lg border border-border bg-background px-3 py-2 text-sm text-foreground outline-none focus:border-primary" />
              </div>
            </div>

            <div className="flex flex-wrap gap-2 pt-2">
              <Button onClick={activate} disabled={busy || !deviceId}>
                <PlayCircle className="h-3.5 w-3.5" /> Activar falla
              </Button>
              <Button variant="secondary" onClick={normalize} disabled={busy || !deviceId}>
                <StopCircle className="h-3.5 w-3.5" /> Normalizar falla
              </Button>
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader><CardTitle className="flex items-center gap-1.5"><Zap className="h-4 w-4" />Escenario compuesto</CardTitle></CardHeader>
          <CardContent className="space-y-3">
            <p className="text-xs text-muted">
              Regla 13: dispara vibracion anormal, temperatura extrema y perdida de energia en
              secuencia sobre el mismo equipo para activar la alarma de posible ataque fisico
              combinado (severidad critica).
            </p>
            <Button variant="danger" onClick={attackCombo} disabled={busy || !deviceId} className="w-full">
              Iniciar ataque fisico combinado
            </Button>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
