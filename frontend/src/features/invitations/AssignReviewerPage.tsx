import { useState, type FormEvent } from "react";
import { Link, useParams } from "react-router";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { httpClient } from "../../shared/api/httpClient";
import { InvitationError, type ReviewAssignment, type Reviewer } from "./invitationTypes";

export function AssignReviewerPage() {
  const { id: paperId } = useParams();
  const queryClient = useQueryClient();
  const [reviewerId, setReviewerId] = useState("");
  const [notificationChannel, setNotificationChannel] = useState(1);
  const [copyStatus, setCopyStatus] = useState("");
  const reviewers = useQuery({ queryKey: ["reviewers"], queryFn: async () =>
    (await httpClient.get<Reviewer[]>("/users", { params: { role: "Reviewer" } })).data });
  const assignments = useQuery({ queryKey: ["assignments", paperId], enabled: !!paperId, queryFn: async () =>
    (await httpClient.get<ReviewAssignment[]>(`/invitations/paper/${paperId}`)).data });
  const assign = useMutation({ mutationFn: async () =>
    (await httpClient.post<ReviewAssignment>("/invitations/assign", { paperId, reviewerId, notificationChannel })).data,
    onSuccess: () => { setCopyStatus(""); void queryClient.invalidateQueries({ queryKey: ["assignments", paperId] }); } });
  if (!paperId) return <p role="alert">A paper ID is required to assign reviewers.</p>;
  const invitationUrl = assign.data?.oneTimeInvitationUrl;
  const safeUrl = invitationUrl && /^https?:\/\//i.test(invitationUrl) ? invitationUrl : undefined;
  async function copyLink() {
    if (!invitationUrl) return;
    try { await navigator.clipboard.writeText(invitationUrl); setCopyStatus("Invitation link copied."); }
    catch { setCopyStatus("Could not copy. Select and copy the invitation link manually."); }
  }
  function submit(event: FormEvent<HTMLFormElement>) { event.preventDefault(); setCopyStatus(""); assign.mutate(); }
  return <section className="space-y-6">
    <Link to="/papers" className="underline">Back to papers</Link>
    <header><h1 className="text-2xl font-bold">Assign reviewers</h1><p>Select up to two active reviewers from different institutions than the author.</p></header>
    {reviewers.isPending ? <p role="status">Loading reviewers…</p> : reviewers.isError ?
      <div><InvitationError error={reviewers.error} /><button onClick={() => void reviewers.refetch()}>Retry reviewers</button></div> :
      !reviewers.data?.length ? <p>No reviewers are available.</p> :
      <form onSubmit={submit} className="space-y-4 rounded-xl border p-5">
        <label className="block">Reviewer<select required value={reviewerId} onChange={event => setReviewerId(event.target.value)} className="block w-full rounded border p-2">
          <option value="">Select a reviewer</option>
          {reviewers.data.map(reviewer => <option key={reviewer.id} value={reviewer.id}>{reviewer.displayName} — {reviewer.email} — {reviewer.affiliation}</option>)}
        </select></label>
        <label className="block">Notification channel<select value={notificationChannel} onChange={event => setNotificationChannel(Number(event.target.value))} className="block rounded border p-2">
          <option value={0}>Email</option><option value={1}>Console</option><option value={2}>Slack</option>
        </select></label>
        <button type="submit" disabled={!reviewerId || assign.isPending} className="rounded bg-blue-700 px-4 py-2 text-white disabled:opacity-50">{assign.isPending ? "Assigning…" : "Assign reviewer"}</button>
      </form>}
    {assign.isError && <InvitationError error={assign.error} />}
    {assign.isSuccess && <div className="space-y-3 rounded-xl border border-green-600 p-5" role="status">
      <h2 className="font-semibold">Reviewer assigned</h2><p>The invitation can be used once. Share it only with the assigned reviewer.</p>
      {invitationUrl ? <><label className="block">One-time invitation URL<input readOnly value={invitationUrl} className="block w-full rounded border p-2" onFocus={event => event.target.select()} /></label>
        <button type="button" onClick={() => void copyLink()} className="rounded border px-3 py-2">Copy link</button>
        {safeUrl && <a href={safeUrl} target="_blank" rel="noopener noreferrer" className="ml-4 underline">Open invitation</a>}</> : <p>No invitation URL was returned.</p>}
    </div>}
    {copyStatus && <p role="status">{copyStatus}</p>}
    <section><h2 className="text-xl font-semibold">Current assignments</h2>
      {assignments.isPending ? <p role="status">Loading assignments…</p> : assignments.isError ?
        <div><InvitationError error={assignments.error} /><button onClick={() => void assignments.refetch()}>Retry assignments</button></div> :
        !assignments.data?.length ? <p>No reviewers assigned yet.</p> : <ul className="divide-y">{assignments.data.map(assignment =>
          <li key={assignment.id} className="py-3"><strong>{assignment.reviewerName}</strong><p>{assignment.reviewerEmail} · {assignment.reviewerAffiliation}</p><p>{assignment.status} · Invitation {assignment.isInvitationUsed ? "used" : "unused"}</p></li>)}</ul>}
    </section>
  </section>;
}
