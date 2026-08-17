"use client";

import { useEffect, useState } from "react";
import { api, ApiError } from "@/lib/api";
import { useAuthStore } from "@/store/authStore";
import type { AlarmDto, UserDto } from "@/types";
import { Button } from "@/components/ui/Button";

export type AlarmActionKind =
  | "acknowledge" | "assign" | "priority" | "start-diagnosis" | "silence"
  | "false-positive" | "duplicate" | "resolve" | "close" | "reopen" | "create-incident" | "create-ticket";

const TITLES: Record<AlarmActionKind, string> = {
  acknowledge: "Reconocer alarma",
  assign: "Asignar alarma",
  priority: "Cambiar prioridad",
  "start-diagnosis": "Iniciar diagnostico",
  silence: "Silenciar alarma",
  "false-positive": "Marcar como falso positivo",
  duplicate: "Marcar como duplicada",
  resolve: "Resolver alarma",
  close: "Cerrar alarma",
  reopen: "Reabrir alarma",
  "create-incident": "Crear incidente",
  "create-ticket": "Crear ticket",
};

export function AlarmActionModal({
  alarm, action, otherAlarms, onClose, onDone,
}: {
  alarm: AlarmDto;
  action: AlarmActionKind;
  otherAlarms: AlarmDto[];
  onClose: () => void;
  onDone: () => void;
}) {
  const userId = useAuthStore((s) => s.userId);
  const [users, setUsers] = useState<UserDto[]>([]);
  const [assigneeUserId, setAssigneeUserId] = useState("");
  const [priority, setPriority] = useState("MEDIUM");
  const [minutes, setMinutes] = useState(60);
  const [duplicateOfAlarmId, setDuplicateOfAlarmId] = useState("");
  const [text, setText] = useState("");
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (action === "assign") {
      api.get<UserDto[]>("/api/users").then((u) =>
        setUsers(u.filter((x) => x.role === "MONITORISTA" || x.role === "SOPORTE" || x.role === "SUPERVISOR"))
      );
    }
  }, [action]);

  async function submit() {
    if (!userId) return;
    setBusy(true);
    setError(null);
    try {
      switch (action) {
        case "acknowledge":
          await api.post(`/api/alarms/${alarm.id}/acknowledge`, { userId, comment: text || null });
          break;
        case "assign":
          if (!assigneeUserId) throw new ApiError(400, "Selecciona un responsable");
          await api.post(`/api/alarms/${alarm.id}/assign?performedByUserId=${userId}`, { assigneeUserId, comment: text || null });
          break;
        case "priority":
          await api.post(`/api/alarms/${alarm.id}/priority?performedByUserId=${userId}`, { priority, comment: text || null });
          break;
        case "start-diagnosis":
          await api.post(`/api/alarms/${alarm.id}/start-diagnosis?performedByUserId=${userId}`, { comment: text || null });
          break;
        case "silence":
          await api.post(`/api/alarms/${alarm.id}/silence?performedByUserId=${userId}`, { minutes, reason: text || null });
          break;
        case "false-positive":
          await api.post(`/api/alarms/${alarm.id}/false-positive?performedByUserId=${userId}`, { reason: text || null });
          break;
        case "duplicate":
          if (!duplicateOfAlarmId) throw new ApiError(400, "Selecciona la alarma original");
          await api.post(`/api/alarms/${alarm.id}/duplicate?performedByUserId=${userId}`, { duplicateOfAlarmId, reason: text || null });
          break;
        case "resolve":
          await api.post(`/api/alarms/${alarm.id}/resolve?performedByUserId=${userId}`, { comment: text || null });
          break;
        case "close":
          await api.post(`/api/alarms/${alarm.id}/close?performedByUserId=${userId}`, { comment: text || null });
          break;
        case "reopen":
          await api.post(`/api/alarms/${alarm.id}/reopen?performedByUserId=${userId}`, { reason: text || null });
          break;
        case "create-incident":
          await api.post(`/api/alarms/${alarm.id}/create-incident?performedByUserId=${userId}`);
          break;
        case "create-ticket": {
          const incidentId = await api.post<string>(`/api/alarms/${alarm.id}/create-incident?performedByUserId=${userId}`);
          await api.post("/api/tickets", {
            incidentId,
            subject: text || `Atencion: ${alarm.message}`,
            priority: alarm.priority,
            serviceType: "REMOTE",
            createdByUserId: userId,
          });
          break;
        }
      }
      onDone();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "No se pudo completar la accion");
    } finally {
      setBusy(false);
    }
  }

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-4" onClick={onClose}>
      <div className="w-full max-w-sm rounded-xl border border-border bg-surface p-5 shadow-xl" onClick={(e) => e.stopPropagation()}>
        <h3 className="mb-1 text-sm font-semibold text-foreground">{TITLES[action]}</h3>
        <p className="mb-3 text-xs text-muted">{alarm.deviceName} &middot; {alarm.message}</p>

        {action === "assign" && (
          <select value={assigneeUserId} onChange={(e) => setAssigneeUserId(e.target.value)} className="mb-2 w-full rounded-lg border border-border bg-background px-3 py-2 text-sm text-foreground">
            <option value="">Selecciona un responsable</option>
            {users.map((u) => <option key={u.id} value={u.id}>{u.fullName} ({u.role})</option>)}
          </select>
        )}

        {action === "priority" && (
          <select value={priority} onChange={(e) => setPriority(e.target.value)} className="mb-2 w-full rounded-lg border border-border bg-background px-3 py-2 text-sm text-foreground">
            <option value="LOW">Baja</option>
            <option value="MEDIUM">Media</option>
            <option value="HIGH">Alta</option>
            <option value="CRITICAL">Critica</option>
          </select>
        )}

        {action === "silence" && (
          <div className="mb-2">
            <label className="mb-1 block text-xs text-muted">Minutos a silenciar</label>
            <input type="number" min={5} max={1440} value={minutes} onChange={(e) => setMinutes(Number(e.target.value))} className="w-full rounded-lg border border-border bg-background px-3 py-2 text-sm text-foreground" />
          </div>
        )}

        {action === "duplicate" && (
          <select value={duplicateOfAlarmId} onChange={(e) => setDuplicateOfAlarmId(e.target.value)} className="mb-2 w-full rounded-lg border border-border bg-background px-3 py-2 text-sm text-foreground">
            <option value="">Selecciona la alarma original</option>
            {otherAlarms.filter((a) => a.id !== alarm.id).map((a) => (
              <option key={a.id} value={a.id}>{a.code} &middot; {a.deviceName} &middot; {a.message}</option>
            ))}
          </select>
        )}

        {action === "create-ticket" && (
          <input
            value={text}
            onChange={(e) => setText(e.target.value)}
            placeholder={`Atencion: ${alarm.message}`}
            className="mb-2 w-full rounded-lg border border-border bg-background px-3 py-2 text-sm text-foreground outline-none focus:border-primary"
          />
        )}

        {action !== "create-incident" && action !== "create-ticket" && (
          <textarea
            value={text}
            onChange={(e) => setText(e.target.value)}
            placeholder={action === "silence" || action === "false-positive" || action === "reopen" || action === "duplicate" ? "Motivo (opcional)" : "Comentario (opcional)"}
            rows={2}
            className="w-full resize-none rounded-lg border border-border bg-background px-3 py-2 text-sm text-foreground outline-none focus:border-primary"
          />
        )}

        {error && <p className="mt-2 rounded-lg bg-status-critical/10 px-3 py-2 text-xs text-status-critical">{error}</p>}

        <div className="mt-4 flex justify-end gap-2">
          <Button variant="secondary" onClick={onClose} disabled={busy}>Cancelar</Button>
          <Button onClick={submit} disabled={busy}>{busy ? "Procesando..." : "Confirmar"}</Button>
        </div>
      </div>
    </div>
  );
}
