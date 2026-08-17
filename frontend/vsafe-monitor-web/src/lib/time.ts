export function formatDuration(fromIso: string, toIso?: string | null): string {
  const from = new Date(fromIso).getTime();
  const to = toIso ? new Date(toIso).getTime() : Date.now();
  const totalMinutes = Math.max(0, Math.round((to - from) / 60000));

  if (totalMinutes < 60) return `${totalMinutes} min`;
  const hours = Math.floor(totalMinutes / 60);
  const minutes = totalMinutes % 60;
  if (hours < 24) return `${hours}h ${minutes}m`;
  const days = Math.floor(hours / 24);
  return `${days}d ${hours % 24}h`;
}

export interface SlaRemaining {
  label: string;
  breached: boolean;
}

export function formatSlaRemaining(dueAtIso: string): SlaRemaining {
  const dueAt = new Date(dueAtIso).getTime();
  const now = Date.now();
  const diffMinutes = Math.round((dueAt - now) / 60000);

  if (diffMinutes < 0) {
    return { label: `Vencido hace ${formatMinutes(-diffMinutes)}`, breached: true };
  }
  return { label: `${formatMinutes(diffMinutes)} restantes`, breached: false };
}

function formatMinutes(totalMinutes: number): string {
  if (totalMinutes < 60) return `${totalMinutes} min`;
  const hours = Math.floor(totalMinutes / 60);
  const minutes = totalMinutes % 60;
  if (hours < 24) return `${hours}h ${minutes}m`;
  const days = Math.floor(hours / 24);
  return `${days}d ${hours % 24}h`;
}
