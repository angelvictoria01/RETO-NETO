"use client";

import { useEffect } from "react";
import * as signalR from "@microsoft/signalr";
import { useAuthStore } from "@/store/authStore";
import { useRealtimeStore } from "@/store/realtimeStore";
import { getHubConnection } from "@/lib/signalr";
import type { AlarmDto, DeviceListItem, IncidentDto, RemoteActionDto, TicketDto } from "@/types";

export function RealtimeProvider({ children }: { children: React.ReactNode }) {
  const token = useAuthStore((s) => s.token);
  const {
    setConnectionStatus, upsertDevice, upsertAlarm, upsertIncident, upsertTicket, upsertRemoteAction,
  } = useRealtimeStore();

  useEffect(() => {
    if (!token) return;

    const connection = getHubConnection(token);

    connection.on("DeviceUpdated", (dto: DeviceListItem) => upsertDevice(dto));
    connection.on("AlarmRaised", (dto: AlarmDto) => upsertAlarm(dto));
    connection.on("AlarmUpdated", (dto: AlarmDto) => upsertAlarm(dto));
    connection.on("IncidentUpdated", (dto: IncidentDto) => upsertIncident(dto));
    connection.on("TicketUpdated", (dto: TicketDto) => upsertTicket(dto));
    connection.on("RemoteActionUpdated", (dto: RemoteActionDto) => upsertRemoteAction(dto));

    connection.onreconnecting(() => setConnectionStatus("connecting"));
    connection.onreconnected(() => setConnectionStatus("connected"));
    connection.onclose(() => setConnectionStatus("disconnected"));

    setConnectionStatus("connecting");
    connection
      .start()
      .then(() => setConnectionStatus("connected"))
      .catch(() => setConnectionStatus("disconnected"));

    return () => {
      if (connection.state === signalR.HubConnectionState.Connected) {
        connection.stop();
      }
    };
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [token]);

  return <>{children}</>;
}
