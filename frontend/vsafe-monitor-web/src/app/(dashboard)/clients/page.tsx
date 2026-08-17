"use client";

import { useEffect, useState } from "react";
import { Building2 } from "lucide-react";
import { api, ApiError } from "@/lib/api";
import type { BranchDto, ClientDto } from "@/types";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/Card";
import { Skeleton } from "@/components/ui/Skeleton";
import { EmptyState } from "@/components/ui/EmptyState";

export default function ClientsPage() {
  const [clients, setClients] = useState<ClientDto[]>([]);
  const [branches, setBranches] = useState<BranchDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    Promise.all([api.get<ClientDto[]>("/api/clients"), api.get<BranchDto[]>("/api/branches")])
      .then(([c, b]) => {
        setClients(c);
        setBranches(b);
      })
      .catch((err) => setError(err instanceof ApiError ? err.message : "Error al cargar clientes"))
      .finally(() => setLoading(false));
  }, []);

  return (
    <div className="space-y-4">
      <div>
        <h1 className="text-lg font-semibold text-foreground">Clientes y sucursales</h1>
        <p className="text-sm text-muted">Catalogo de clientes VSAFE y sus sucursales monitoreadas</p>
      </div>

      {error && <p className="rounded-lg bg-status-critical/10 px-3 py-2 text-sm text-status-critical">{error}</p>}

      {loading ? (
        <div className="grid grid-cols-1 gap-4 md:grid-cols-3">
          {Array.from({ length: 3 }).map((_, i) => <Skeleton key={i} className="h-48" />)}
        </div>
      ) : clients.length === 0 ? (
        <EmptyState icon={Building2} title="Sin clientes" />
      ) : (
        <div className="grid grid-cols-1 gap-4 md:grid-cols-3">
          {clients.map((c) => (
            <Card key={c.id}>
              <CardHeader>
                <CardTitle>{c.name}</CardTitle>
                <p className="mt-1 text-xs text-muted">{c.contactName} &middot; {c.contactEmail}</p>
              </CardHeader>
              <CardContent>
                <div className="mb-3 flex gap-4 text-sm">
                  <div><span className="font-semibold text-foreground">{c.branchCount}</span> <span className="text-muted">sucursales</span></div>
                  <div><span className="font-semibold text-foreground">{c.deviceCount}</span> <span className="text-muted">equipos</span></div>
                </div>
                <div className="space-y-1.5">
                  {branches.filter((b) => b.clientId === c.id).map((b) => (
                    <div key={b.id} className="flex items-center justify-between rounded-lg bg-surface-muted px-3 py-1.5 text-xs">
                      <span className="text-foreground">{b.name}</span>
                      <span className="text-muted">{b.deviceCount} equipos</span>
                    </div>
                  ))}
                </div>
              </CardContent>
            </Card>
          ))}
        </div>
      )}
    </div>
  );
}
