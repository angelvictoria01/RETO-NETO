"use client";

import { create } from "zustand";
import type { AlarmDto, DeviceListItem, IncidentDto, RemoteActionDto, TicketDto } from "@/types";

interface RealtimeState {
  connectionStatus: "disconnected" | "connecting" | "connected";
  devices: Record<string, DeviceListItem>;
  alarms: Record<string, AlarmDto>;
  incidents: Record<string, IncidentDto>;
  tickets: Record<string, TicketDto>;
  remoteActions: Record<string, RemoteActionDto>;
  setConnectionStatus: (status: RealtimeState["connectionStatus"]) => void;
  setDevices: (devices: DeviceListItem[]) => void;
  upsertDevice: (device: DeviceListItem) => void;
  setAlarms: (alarms: AlarmDto[]) => void;
  upsertAlarm: (alarm: AlarmDto) => void;
  setIncidents: (incidents: IncidentDto[]) => void;
  upsertIncident: (incident: IncidentDto) => void;
  setTickets: (tickets: TicketDto[]) => void;
  upsertTicket: (ticket: TicketDto) => void;
  setRemoteActions: (actions: RemoteActionDto[]) => void;
  upsertRemoteAction: (action: RemoteActionDto) => void;
}

function toRecord<T extends { id: string }>(items: T[]): Record<string, T> {
  return Object.fromEntries(items.map((i) => [i.id, i]));
}

export const useRealtimeStore = create<RealtimeState>((set) => ({
  connectionStatus: "disconnected",
  devices: {},
  alarms: {},
  incidents: {},
  tickets: {},
  remoteActions: {},
  setConnectionStatus: (status) => set({ connectionStatus: status }),
  setDevices: (devices) => set({ devices: toRecord(devices) }),
  upsertDevice: (device) => set((s) => ({ devices: { ...s.devices, [device.id]: device } })),
  setAlarms: (alarms) => set({ alarms: toRecord(alarms) }),
  upsertAlarm: (alarm) => set((s) => ({ alarms: { ...s.alarms, [alarm.id]: alarm } })),
  setIncidents: (incidents) => set({ incidents: toRecord(incidents) }),
  upsertIncident: (incident) => set((s) => ({ incidents: { ...s.incidents, [incident.id]: incident } })),
  setTickets: (tickets) => set({ tickets: toRecord(tickets) }),
  upsertTicket: (ticket) => set((s) => ({ tickets: { ...s.tickets, [ticket.id]: ticket } })),
  setRemoteActions: (actions) => set({ remoteActions: toRecord(actions) }),
  upsertRemoteAction: (action) => set((s) => ({ remoteActions: { ...s.remoteActions, [action.id]: action } })),
}));
