import { normalizeApiError } from "../../shared/api/httpClient";

export function PaperError({ error }: { error: unknown }) {
  const problem = normalizeApiError(error);
  return <div role="alert" className="rounded-lg border border-red-200 bg-red-50 p-4 text-red-900">
    <strong>{problem.title} {problem.status ? `(${problem.status})` : ""}</strong>
    <p>{problem.detail}</p>
    {problem.traceId && <small>Trace ID: {problem.traceId}</small>}
  </div>;
}

export function StatusBadge({ status }: { status: string }) {
  const colors: Record<string, string> = {
    Submitted: "bg-blue-100 text-blue-900", UnderReview: "bg-amber-100 text-amber-900",
    Accepted: "bg-green-100 text-green-900", Rejected: "bg-red-100 text-red-900",
  };
  return <span className={`inline-block rounded-full px-3 py-1 text-xs font-semibold ${colors[status] ?? "bg-gray-100"}`}>{status}</span>;
}
