import type { ApiError } from "../api/httpClient";
export function ErrorAlert({ error }: { error: ApiError | null }) {
  if (!error) return null;
  return <div role="alert" className="error-alert"><strong>{error.title}{error.status ? ` (${error.status})` : ""}</strong><p>{error.detail}</p>{error.traceId && <small>Reference: {error.traceId}</small>}</div>;
}
