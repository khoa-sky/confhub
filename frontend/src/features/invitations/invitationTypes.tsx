import { normalizeApiError } from "../../shared/api/httpClient";

export interface Reviewer { id: string; displayName: string; email: string; affiliation: string; roles: string[]; }
export interface ReviewAssignment {
  id: string; paperId: string; paperTitle: string; reviewerId: string; reviewerName: string;
  reviewerEmail: string; reviewerAffiliation: string; status: string; isInvitationUsed: boolean;
  invitationExpiresAtUtc: string; assignedAtUtc: string; oneTimeInvitationToken?: string; oneTimeInvitationUrl?: string;
}
export function InvitationError({ error, invitationResponse = false }: { error: unknown; invitationResponse?: boolean }) {
  const problem = normalizeApiError(error);
  return <div role="alert" className="space-y-1 rounded-lg border border-red-600 bg-red-50 p-4 text-red-900">
    <p className="font-semibold">{invitationResponse && problem.status === 409 ? "One-time invitation link has already been used (409 Conflict)" : `${problem.status || "Error"} ${problem.title}`}</p>
    <p>{problem.detail}</p>{problem.traceId && <p className="text-sm">Trace ID: {problem.traceId}</p>}
  </div>;
}
