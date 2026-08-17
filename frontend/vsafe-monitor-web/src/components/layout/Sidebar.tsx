"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import clsx from "clsx";
import {
  LayoutDashboard, Server, BellRing, FileWarning, Ticket, ScrollText, Building2, ShieldCheck, Cpu,
} from "lucide-react";

const NAV_ITEMS = [
  { href: "/", label: "Dashboard", icon: LayoutDashboard },
  { href: "/devices", label: "Equipos", icon: Server },
  { href: "/alarms", label: "Alarmas", icon: BellRing },
  { href: "/incidents", label: "Incidentes", icon: FileWarning },
  { href: "/tickets", label: "Tickets", icon: Ticket },
  { href: "/simulator", label: "Simulador", icon: Cpu },
  { href: "/clients", label: "Clientes", icon: Building2 },
  { href: "/audit", label: "Auditoria", icon: ScrollText },
];

export function Sidebar() {
  const pathname = usePathname();

  return (
    <aside className="hidden w-64 shrink-0 flex-col border-r border-border bg-surface md:flex">
      <div className="flex items-center gap-2 border-b border-border px-5 py-4">
        <div className="flex h-8 w-8 items-center justify-center rounded-lg bg-primary text-primary-foreground">
          <ShieldCheck className="h-4.5 w-4.5" />
        </div>
        <div>
          <p className="text-sm font-semibold leading-tight text-foreground">VSAFE Monitor</p>
          <p className="text-xs text-muted leading-tight">Cloud &middot; Demo</p>
        </div>
      </div>

      <nav className="flex-1 space-y-0.5 px-3 py-4">
        {NAV_ITEMS.map((item) => {
          const active = item.href === "/" ? pathname === "/" : pathname.startsWith(item.href);
          const Icon = item.icon;
          return (
            <Link
              key={item.href}
              href={item.href}
              className={clsx(
                "flex items-center gap-2.5 rounded-lg px-3 py-2 text-sm font-medium transition",
                active
                  ? "bg-primary/10 text-primary"
                  : "text-muted hover:bg-surface-muted hover:text-foreground"
              )}
            >
              <Icon className="h-4 w-4" />
              {item.label}
            </Link>
          );
        })}
      </nav>

      <div className="border-t border-border px-5 py-3 text-xs text-muted">
        VENTEKS / VSAFE &copy; {new Date().getFullYear()}
      </div>
    </aside>
  );
}
