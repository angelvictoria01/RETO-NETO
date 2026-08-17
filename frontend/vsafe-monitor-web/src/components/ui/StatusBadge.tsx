import type { StatusVisual } from "@/lib/status";
import clsx from "clsx";

export function StatusBadge({ visual, className }: { visual: StatusVisual; className?: string }) {
  const Icon = visual.icon;
  return (
    <span
      className={clsx(
        "inline-flex items-center gap-1.5 rounded-full px-2.5 py-1 text-xs font-medium",
        visual.bgClass,
        visual.colorClass,
        className
      )}
    >
      <Icon className="h-3.5 w-3.5" />
      {visual.label}
    </span>
  );
}

export function StatusDot({ visual }: { visual: StatusVisual }) {
  return <span className={clsx("inline-block h-2.5 w-2.5 rounded-full", visual.dotClass)} title={visual.label} />;
}
