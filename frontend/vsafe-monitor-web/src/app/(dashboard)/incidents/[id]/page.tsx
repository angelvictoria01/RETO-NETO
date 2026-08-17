"use client";

import { useEffect, useState, useCallback } from "react";
import { useParams, useRouter } from "next/navigation";
import { ArrowLeft, UserPlus, CheckCircle2, XCircle, Ticket as TicketIcon, Pause, Play, MessageSquare, Paperclip } from "lucide-react";
import { format } from "date-fns";
import { api, ApiError } from "@/lib/api";
import type { IncidentDto, TimelineEntry, TicketDto, UserDto } from "@/types";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/Card";
import { Skeleton } from "@/components/ui/Skeleton";
import { StatusBadge } from "@/components/ui/StatusBadge";
import { severityVisual, incidentStatusLabel, ticketStatusLabel, priorityLabel } from "@/lib/status";
import { Button } from "@/components/ui/Button";
import { ConfirmDialog } from "@/components/ui/ConfirmDialog";
import { useAuthStore } from "@/store/authStore";

const SLA_PAUSE_REASONS = [
  { value: "CUSTOMER_WAIT", label: "Espera del cliente" },
  { value: "NO_ACCESS", label: "Falta de acceso" },
  { value: "WAITING_FOR_PART", label: "Espera de refaccion" },
  { value: "SCHEDULED_MAINTENANCE", label: "Mantenimiento programado" },
];

export default function IncidentDetailPage() {
  const params = useParams<{ id: string }>();
  const router = useRouter();
  const userId = useAuthStore((s) => s.userId);

  const [incident, setIncident] = useState<IncidentDto | null>(null);
  const [timeline, setTimeline] = useState<TimelineEntry[]>([]);
  const [tickets, setTickets] = useState<TicketDto[]>([]);
  const [users, setUsers] = useState<UserDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const [assignOpen, setAssignOpen] = useState(false);
  const [selectedAssignee, setSelectedAssignee] = useState("");
  const [confirmAction, setConfirmAction] = useState<"resolve" | "close" | null>(null);
  const [ticketSubject, setTicketSubject] = useState("");
  const [busy, setBusy] = useState(false);

  const [diagnosis, setDiagnosis] = useState("");
  const [rootCause, setRootCause] = useState("");
  const [solution, setSolution] = useState("");
  const [newComment, setNewComment] = useState("");
  const [evidenceDesc, setEvidenceDesc] = useState("");
  const [evidenceUrl, setEvidenceUrl] = useState("");
  const [pauseReason, setPauseReason] = useState(SLA_PAUSE_REASONS[0].value);

  const load = useCallback(async () => {
    try {
      const [i, t, tk, u] = await Promise.all([
        api.get<IncidentDto>(`/api/incidents/${params.id}`),
        api.get<TimelineEntry[]>(`/api/incidents/${params.id}/timeline`),
        api.get<TicketDto[]>(`/api/tickets?incidentId=${params.id}`),
        api.get<UserDto[]>("/api/users"),
      ]);
      setIncident(i);
      setTimeline(t);
      setTickets(tk);
      setUsers(u);
      setDiagnosis(i.diagnosis ?? "");
      setRootCause(i.rootCause ?? "");
      setSolution(i.solution ?? "");
      setError(null);
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "No se pudo cargar el incidente");
    } finally {
      setLoading(false);
    }
  }, [params.id]);

  useEffect(() => {
    load();
  }, [load]);

  async function handleAssign() {
    if (!incident || !selectedAssignee || !userId) return;
    setBusy(true);
    try {
      await api.post(`/api/incidents/${incident.id}/assign?performedByUserId=${userId}`, { assignedToUserId: selectedAssignee });
      await load();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "No se pudo asignar el incidente");
    } finally {
      setBusy(false);
      setAssignOpen(false);
    }
  }

  async function handleResolveOrClose() {
    if (!incident || !userId || !confirmAction) return;
    setBusy(true);
    try {
      if (confirmAction === "resolve") {
        await api.post(`/api/incidents/${incident.id}/resolve?performedByUserId=${userId}`);
      } else {
        await api.post(`/api/incidents/${incident.id}/close?performedByUserId=${userId}`, { resolutionNotes: solution || "Cerrado desde el dashboard" });
      }
      await load();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "No se pudo actualizar el incidente");
    } finally {
      setBusy(false);
      setConfirmAction(null);
    }
  }

  async function handleCreateTicket() {
    if (!incident || !userId || !ticketSubject.trim()) return;
    setBusy(true);
    try {
      await api.post("/api/tickets", {
        incidentId: incident.id,
        subject: ticketSubject,
        priority: incident.severity === "CRITICAL" ? "CRITICAL" : incident.severity === "DEGRADED" ? "HIGH" : "MEDIUM",
        serviceType: "REMOTE",
        createdByUserId: userId,
      });
      setTicketSubject("");
      await load();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "No se pudo crear el ticket");
    } finally {
      setBusy(false);
    }
  }

  async function handleSaveDetails() {
    if (!incident || !userId) return;
    setBusy(true);
    try {
      await api.patch(`/api/incidents/${incident.id}/details?performedByUserId=${userId}`, { diagnosis, rootCause, solution, supportGroup: null, priority: null });
      await load();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "No se pudo guardar el diagnostico");
    } finally {
      setBusy(false);
    }
  }

  async function handleAddComment() {
    if (!incident || !userId || !newComment.trim()) return;
    setBusy(true);
    try {
      await api.post(`/api/incidents/${incident.id}/comments`, { userId, comment: newComment });
      setNewComment("");
      await load();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "No se pudo agregar el comentario");
    } finally {
      setBusy(false);
    }
  }

  async function handleAddEvidence() {
    if (!incident || !userId || !evidenceDesc.trim()) return;
    setBusy(true);
    try {
      await api.post(`/api/incidents/${incident.id}/evidence`, { userId, description: evidenceDesc, url: evidenceUrl || null });
      setEvidenceDesc("");
      setEvidenceUrl("");
      await load();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "No se pudo agregar la evidencia");
    } finally {
      setBusy(false);
    }
  }

  const activePause = incident?.slaPauses.find((p) => !p.endedAt) ?? null;

  async function handleTogglePause() {
    if (!incident || !userId) return;
    setBusy(true);
    try {
      if (activePause) {
        await api.post(`/api/incidents/${incident.id}/sla-pause/${activePause.id}/end?userId=${userId}`);
      } else {
        await api.post(`/api/incidents/${incident.id}/sla-pause`, { reason: pauseReason, comment: null, userId });
      }
      await load();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "No se pudo actualizar la pausa de SLA");
    } finally {
      setBusy(false);
    }
  }

  if (loading) {
    return (
      <div className="space-y-4">
        <Skeleton className="h-8 w-64" />
        <Skeleton className="h-40" />
      </div>
    );
  }

  if (error || !incident) {
    return <p className="rounded-lg bg-status-critical/10 px-3 py-2 text-sm text-status-critical">{error ?? "Incidente no encontrado"}</p>;
  }

  return (
    <div className="space-y-5">
      <button onClick={() => router.push("/incidents")} className="flex items-center gap-1.5 text-sm text-muted hover:text-foreground">
        <ArrowLeft className="h-4 w-4" /> Volver a incidentes
      </button>

      <div className="flex flex-wrap items-start justify-between gap-3">
        <div>
          <div className="flex items-center gap-2">
            <span className="text-xs font-mono text-muted">{incident.folioNumber}</span>
            <h1 className="text-lg font-semibold text-foreground">{incident.title}</h1>
            <StatusBadge visual={severityVisual(incident.severity)} />
          </div>
          <p className="text-sm text-muted">
            {incident.clientName} &middot; {incident.branchName} &middot; Estado: {incidentStatusLabel(incident.status)} &middot; Prioridad: {priorityLabel(incident.priority)}
            {incident.supportGroup && <> &middot; {incident.supportGroup}</>}
          </p>
          {incident.description && <p className="mt-1 text-sm text-foreground">{incident.description}</p>}
        </div>

        <div className="flex flex-wrap gap-2">
          {incident.status !== "CLOSED" && (
            <Button variant="secondary" onClick={() => setAssignOpen(true)}>
              <UserPlus className="h-3.5 w-3.5" /> Asignar
            </Button>
          )}
          {incident.status !== "CLOSED" && (
            <Button variant="secondary" onClick={handleTogglePause} disabled={busy}>
              {activePause ? <><Play className="h-3.5 w-3.5" /> Reanudar SLA</> : <><Pause className="h-3.5 w-3.5" /> Pausar SLA</>}
            </Button>
          )}
          {(incident.status === "OPEN" || incident.status === "IN_PROGRESS") && (
            <Button variant="secondary" onClick={() => setConfirmAction("resolve")}>
              <CheckCircle2 className="h-3.5 w-3.5" /> Resolver
            </Button>
          )}
          {incident.status !== "CLOSED" && (
            <Button variant="danger" onClick={() => setConfirmAction("close")}>
              <XCircle className="h-3.5 w-3.5" /> Cerrar
            </Button>
          )}
        </div>
      </div>

      {activePause && (
        <p className="rounded-lg bg-status-maintenance/10 px-3 py-2 text-sm text-status-maintenance">
          SLA pausado desde {format(new Date(activePause.startedAt), "dd/MM HH:mm")} por {activePause.startedByUserName} ({SLA_PAUSE_REASONS.find((r) => r.value === activePause.reason)?.label ?? activePause.reason})
        </p>
      )}
      {!activePause && (
        <div className="flex items-center gap-2">
          <select value={pauseReason} onChange={(e) => setPauseReason(e.target.value)} className="rounded-lg border border-border bg-surface px-2 py-1 text-xs text-foreground">
            {SLA_PAUSE_REASONS.map((r) => <option key={r.value} value={r.value}>{r.label}</option>)}
          </select>
        </div>
      )}

      <div className="grid grid-cols-2 gap-4 md:grid-cols-4">
        <Card><CardContent><p className="text-xs text-muted">Responsable</p><p className="mt-1 text-sm font-semibold text-foreground">{incident.assignedToUserName ?? "Sin asignar"}</p></CardContent></Card>
        <Card><CardContent><p className="text-xs text-muted">SLA objetivo</p><p className="mt-1 text-sm font-semibold text-foreground">{incident.slaTargetMinutes} min</p></CardContent></Card>
        <Card><CardContent><p className="text-xs text-muted">Tiempo de atencion</p><p className="mt-1 text-sm font-semibold text-foreground">{incident.resolutionMinutes ? `${Math.round(incident.resolutionMinutes)} min` : "En curso"}</p>{incident.pausedMinutesTotal > 0 && <p className="text-xs text-muted">{Math.round(incident.pausedMinutesTotal)} min pausados</p>}</CardContent></Card>
        <Card><CardContent><p className="text-xs text-muted">Cumplimiento SLA</p><p className={`mt-1 text-sm font-semibold ${incident.slaBreached ? "text-status-critical" : "text-status-normal"}`}>{incident.slaBreached ? "Incumplido" : "En tiempo"}</p></CardContent></Card>
      </div>

      <Card>
        <CardHeader><CardTitle>Diagnostico y resolucion</CardTitle></CardHeader>
        <CardContent className="space-y-3">
          <div>
            <label className="mb-1 block text-xs font-medium text-muted">Diagnostico</label>
            <textarea value={diagnosis} onChange={(e) => setDiagnosis(e.target.value)} rows={2} className="w-full resize-none rounded-lg border border-border bg-background px-3 py-2 text-sm text-foreground outline-none focus:border-primary" />
          </div>
          <div>
            <label className="mb-1 block text-xs font-medium text-muted">Causa raiz</label>
            <textarea value={rootCause} onChange={(e) => setRootCause(e.target.value)} rows={2} className="w-full resize-none rounded-lg border border-border bg-background px-3 py-2 text-sm text-foreground outline-none focus:border-primary" />
          </div>
          <div>
            <label className="mb-1 block text-xs font-medium text-muted">Solucion</label>
            <textarea value={solution} onChange={(e) => setSolution(e.target.value)} rows={2} className="w-full resize-none rounded-lg border border-border bg-background px-3 py-2 text-sm text-foreground outline-none focus:border-primary" />
          </div>
          <Button variant="secondary" onClick={handleSaveDetails} disabled={busy}>Guardar diagnostico</Button>
        </CardContent>
      </Card>

      <div className="grid grid-cols-1 gap-4 lg:grid-cols-2">
        <Card>
          <CardHeader><CardTitle className="flex items-center gap-1.5"><MessageSquare className="h-4 w-4" />Comentarios</CardTitle></CardHeader>
          <CardContent className="space-y-3">
            <div className="flex gap-2">
              <input value={newComment} onChange={(e) => setNewComment(e.target.value)} placeholder="Agregar comentario" className="flex-1 rounded-lg border border-border bg-background px-3 py-2 text-sm text-foreground outline-none focus:border-primary" />
              <Button onClick={handleAddComment} disabled={busy || !newComment.trim()}>Enviar</Button>
            </div>
            {incident.comments.length === 0 ? (
              <p className="text-sm text-muted">Sin comentarios</p>
            ) : (
              incident.comments.map((c) => (
                <div key={c.id} className="rounded-lg bg-surface-muted px-3 py-2 text-sm">
                  <div className="flex items-center justify-between">
                    <span className="font-medium text-foreground">{c.userName}</span>
                    <span className="text-xs text-muted">{format(new Date(c.createdAt), "dd/MM HH:mm")}</span>
                  </div>
                  <p className="text-xs text-muted">{c.comment}</p>
                </div>
              ))
            )}
          </CardContent>
        </Card>

        <Card>
          <CardHeader><CardTitle className="flex items-center gap-1.5"><Paperclip className="h-4 w-4" />Evidencia</CardTitle></CardHeader>
          <CardContent className="space-y-3">
            <div className="space-y-2">
              <input value={evidenceDesc} onChange={(e) => setEvidenceDesc(e.target.value)} placeholder="Descripcion" className="w-full rounded-lg border border-border bg-background px-3 py-2 text-sm text-foreground outline-none focus:border-primary" />
              <div className="flex gap-2">
                <input value={evidenceUrl} onChange={(e) => setEvidenceUrl(e.target.value)} placeholder="URL (opcional)" className="flex-1 rounded-lg border border-border bg-background px-3 py-2 text-sm text-foreground outline-none focus:border-primary" />
                <Button onClick={handleAddEvidence} disabled={busy || !evidenceDesc.trim()}>Agregar</Button>
              </div>
            </div>
            {incident.evidence.length === 0 ? (
              <p className="text-sm text-muted">Sin evidencia registrada</p>
            ) : (
              incident.evidence.map((e) => (
                <div key={e.id} className="rounded-lg bg-surface-muted px-3 py-2 text-sm">
                  <div className="flex items-center justify-between">
                    <span className="font-medium text-foreground">{e.userName}</span>
                    <span className="text-xs text-muted">{format(new Date(e.createdAt), "dd/MM HH:mm")}</span>
                  </div>
                  <p className="text-xs text-muted">{e.description}</p>
                  {e.url && <a href={e.url} target="_blank" rel="noreferrer" className="text-xs text-primary hover:underline">{e.url}</a>}
                </div>
              ))
            )}
          </CardContent>
        </Card>
      </div>

      <div className="grid grid-cols-1 gap-4 lg:grid-cols-2">
        <Card>
          <CardHeader><CardTitle className="flex items-center gap-1.5"><TicketIcon className="h-4 w-4" />Tickets</CardTitle></CardHeader>
          <CardContent className="space-y-3">
            <div className="flex gap-2">
              <input
                value={ticketSubject}
                onChange={(e) => setTicketSubject(e.target.value)}
                placeholder="Asunto del ticket"
                className="flex-1 rounded-lg border border-border bg-background px-3 py-2 text-sm text-foreground outline-none focus:border-primary"
              />
              <Button onClick={handleCreateTicket} disabled={busy || !ticketSubject.trim()}>Crear</Button>
            </div>
            {tickets.length === 0 ? (
              <p className="text-sm text-muted">Sin tickets registrados</p>
            ) : (
              tickets.map((t) => (
                <div key={t.id} className="rounded-lg bg-surface-muted px-3 py-2 text-sm">
                  <div className="flex items-center justify-between">
                    <span className="font-medium text-foreground">{t.ticketNumber}</span>
                    <span className="text-xs text-muted">{ticketStatusLabel(t.status)}</span>
                  </div>
                  <p className="text-xs text-muted">{t.subject}</p>
                </div>
              ))
            )}
          </CardContent>
        </Card>

        <Card>
          <CardHeader><CardTitle>Linea de tiempo</CardTitle></CardHeader>
          <CardContent>
            {timeline.length === 0 ? (
              <p className="text-sm text-muted">Sin actividad registrada</p>
            ) : (
              <ol className="relative max-h-96 space-y-4 overflow-y-auto border-l border-border pl-4">
                {timeline.map((e, idx) => (
                  <li key={idx} className="relative">
                    <span className="absolute -left-[21px] top-1 h-2.5 w-2.5 rounded-full bg-primary" />
                    <p className="text-xs text-muted">{format(new Date(e.timestamp), "dd/MM/yyyy HH:mm:ss")}</p>
                    <p className="text-sm font-medium text-foreground">{e.entityType} &middot; {e.action}</p>
                    {e.performedByUserName && <p className="text-xs text-muted">por {e.performedByUserName}</p>}
                  </li>
                ))}
              </ol>
            )}
          </CardContent>
        </Card>
      </div>

      {assignOpen && (
        <div className="fixed inset-0 z-[60] flex items-center justify-center bg-black/40 p-4" onClick={() => setAssignOpen(false)}>
          <div className="w-full max-w-sm rounded-xl border border-border bg-surface p-5 shadow-xl" onClick={(e) => e.stopPropagation()}>
            <h3 className="mb-3 text-sm font-semibold text-foreground">Asignar responsable</h3>
            <select
              value={selectedAssignee}
              onChange={(e) => setSelectedAssignee(e.target.value)}
              className="w-full rounded-lg border border-border bg-background px-3 py-2 text-sm text-foreground outline-none focus:border-primary"
            >
              <option value="">Selecciona un usuario</option>
              {users.filter((u) => u.role === "MONITORISTA" || u.role === "SOPORTE" || u.role === "SUPERVISOR").map((u) => (
                <option key={u.id} value={u.id}>{u.fullName} ({u.role})</option>
              ))}
            </select>
            <div className="mt-4 flex justify-end gap-2">
              <Button variant="secondary" onClick={() => setAssignOpen(false)}>Cancelar</Button>
              <Button onClick={handleAssign} disabled={!selectedAssignee || busy}>{busy ? "Asignando..." : "Asignar"}</Button>
            </div>
          </div>
        </div>
      )}

      <ConfirmDialog
        open={confirmAction !== null}
        title={confirmAction === "resolve" ? "Resolver incidente" : "Cerrar incidente"}
        description={
          confirmAction === "resolve"
            ? "Marca el incidente como resuelto. Podras cerrarlo despues de confirmar la resolucion."
            : "Esta accion cierra el incidente y calcula el tiempo total de atencion. No se puede deshacer."
        }
        danger={confirmAction === "close"}
        confirmLabel={confirmAction === "resolve" ? "Resolver" : "Cerrar incidente"}
        loading={busy}
        onCancel={() => setConfirmAction(null)}
        onConfirm={handleResolveOrClose}
      />
    </div>
  );
}
