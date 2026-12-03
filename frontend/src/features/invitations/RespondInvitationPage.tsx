import { useSearchParams } from "react-router";
import { useMutation } from "@tanstack/react-query";
import { httpClient } from "../../shared/api/httpClient";
import { InvitationError, type ReviewAssignment } from "./invitationTypes";

export function RespondInvitationPage() {
  const [params] = useSearchParams();
  const token = params.get("token")?.trim();
  const response = useMutation({ mutationFn: async (accept: boolean) =>
    (await httpClient.post<ReviewAssignment>("/invitations/respond", { invitationToken: token, accept })).data });
  return <section className="mx-auto max-w-xl space-y-5 rounded-xl border p-6">
    <h1 className="text-2xl font-bold">Review invitation</h1>
    <p>This invitation is valid for one response. Accept to review the paper, or decline if you are unavailable.</p>
    {!token ? <p role="alert">The invitation token is missing. Open the complete link provided by the conference chair.</p> : <>
      {response.isError && <InvitationError error={response.error} invitationResponse />}
      {response.isSuccess && <div role="status" className="rounded border border-green-600 p-4"><h2 className="font-semibold">Invitation {response.data.status}</h2><p>{response.data.paperTitle}</p><p>Your response has been recorded. This link has now been used.</p></div>}
      <div className="flex gap-3"><button disabled={response.isPending} onClick={() => response.mutate(true)} className="rounded bg-blue-700 px-4 py-2 text-white disabled:opacity-50">Accept</button>
        <button disabled={response.isPending} onClick={() => response.mutate(false)} className="rounded border px-4 py-2 disabled:opacity-50">Decline</button></div>
      {response.isPending && <p role="status">Saving your response…</p>}
    </>}
  </section>;
}
