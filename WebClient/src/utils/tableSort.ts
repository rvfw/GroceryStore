export type SortDirection = "asc" | "desc";

const collator = new Intl.Collator("ru", { numeric: true, sensitivity: "base" });

export function compareTableValues(
  left: string | number | null | undefined,
  right: string | number | null | undefined,
  direction: SortDirection,
): number {
  // Empty values stay at the end in either direction.
  if (left == null || left === "") return right == null || right === "" ? 0 : 1;
  if (right == null || right === "") return -1;
  const comparison = typeof left === "number" && typeof right === "number"
    ? left - right
    : collator.compare(String(left), String(right));
  return direction === "asc" ? comparison : -comparison;
}
