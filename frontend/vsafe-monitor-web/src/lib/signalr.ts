import * as signalR from "@microsoft/signalr";
import { HUB_URL } from "./config";

let connection: signalR.HubConnection | null = null;

export function getHubConnection(token: string): signalR.HubConnection {
  if (connection) return connection;

  connection = new signalR.HubConnectionBuilder()
    .withUrl(`${HUB_URL}?access_token=${encodeURIComponent(token)}`)
    .withAutomaticReconnect([0, 2000, 5000, 10000, 15000])
    .configureLogging(signalR.LogLevel.Warning)
    .build();

  return connection;
}

export function resetHubConnection() {
  connection?.stop();
  connection = null;
}
