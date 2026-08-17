"use client";

import { create } from "zustand";
import { persist } from "zustand/middleware";
import type { UserRole } from "@/types";

interface AuthState {
  token: string | null;
  userId: string | null;
  email: string | null;
  fullName: string | null;
  role: UserRole | null;
  expiresAt: string | null;
  hasHydrated: boolean;
  setSession: (session: { token: string; userId: string; email: string; fullName: string; role: UserRole; expiresAt: string }) => void;
  logout: () => void;
  setHasHydrated: (value: boolean) => void;
}

export const useAuthStore = create<AuthState>()(
  persist(
    (set) => ({
      token: null,
      userId: null,
      email: null,
      fullName: null,
      role: null,
      expiresAt: null,
      hasHydrated: false,
      setSession: (session) =>
        set({
          token: session.token,
          userId: session.userId,
          email: session.email,
          fullName: session.fullName,
          role: session.role,
          expiresAt: session.expiresAt,
        }),
      logout: () =>
        set({ token: null, userId: null, email: null, fullName: null, role: null, expiresAt: null }),
      setHasHydrated: (value) => set({ hasHydrated: value }),
    }),
    {
      name: "vsafe-auth",
      onRehydrateStorage: () => (state) => {
        state?.setHasHydrated(true);
      },
    }
  )
);
