"use client";

import { LogOut, Wifi, WifiOff, Loader2 } from "lucide-react";
import { useRouter } from "next/navigation";
import { useAuthStore } from "@/store/authStore";
import { useRealtimeStore } from "@/store/realtimeStore";
import { ThemeToggle } from "./ThemeToggle";
import clsx from "clsx";

export function Header() {
  const router = useRouter();
  const { fullName, role, logout } = useAuthStore();
  const connectionStatus = useRealtimeStore((s) => s.connectionStatus);

  function handleLogout() {
    logout();
    router.push("/login");
  }

  return (
    <header className="flex h-14 shrink-0 items-center justify-between border-b border-border bg-surface px-5">
      <div className="flex items-center gap-2 text-xs">
        {connectionStatus === "connected" && (
          <span className="flex items-center gap-1.5 rounded-full bg-status-normal/10 px-2.5 py-1 text-status-normal">
            <Wifi className="h-3.5 w-3.5" /> Tiempo real conectado
          </span>
        )}
        {connectionStatus === "connecting" && (
          <span className="flex items-center gap-1.5 rounded-full bg-status-warning/10 px-2.5 py-1 text-status-warning">
            <Loader2 className="h-3.5 w-3.5 animate-spin" /> Conectando...
          </span>
        )}
        {connectionStatus === "disconnected" && (
          <span className="flex items-center gap-1.5 rounded-full bg-status-offline/10 px-2.5 py-1 text-status-offline">
            <WifiOff className="h-3.5 w-3.5" /> Sin conexion en tiempo real
          </span>
        )}
      </div>

      <div className="flex items-center gap-3">
        <ThemeToggle />
        <div className="text-right leading-tight">
          <p className="text-sm font-medium text-foreground">{fullName}</p>
          <p className="text-xs text-muted">{role}</p>
        </div>
        <button
          onClick={handleLogout}
          className={clsx(
            "flex h-9 w-9 items-center justify-center rounded-lg border border-border text-muted",
            "hover:bg-surface-muted hover:text-status-critical"
          )}
          title="Cerrar sesion"
        >
          <LogOut className="h-4 w-4" />
        </button>
      </div>
    </header>
  );
}
