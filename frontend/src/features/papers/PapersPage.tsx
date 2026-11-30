import { useState } from "react";
import { Link, useSearchParams } from "react-router";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useForm } from "react-hook-form";
import { z } from "zod";
import { zodResolver } from "@hookform/resolvers/zod";
import { httpClient } from "../../shared/api/httpClient";
import { useAuthStore } from "../auth/authStore";
import { PaperError, StatusBadge } from "./PaperFeedback";
import type { AnonymousReview, Conference, Paper, PaperPage } from "./paperTypes";

const paperSchema = z.object({
  conferenceId: z.string().min(1, "Select a conference."),
  title: z.string().trim().min(1, "Title is required.").max(300),
  abstract: z.string().trim().min(1, "Abstract is required.").max(4000),
  keywords: z.string().trim().min(1, "Keywords are required.").max(500),
  manuscriptUrl: z.string().max(500).url("Enter a valid manuscript URL.").refine(value => /^https?:\/\//i.test(value), "Use an HTTP or HTTPS URL."),
});
type PaperInput = z.infer<typeof paperSchema>;

function PaperEditor({ conferences, initial, conferenceId, onSaved, onCancel }: {
  conferences: Conference[]; initial?: Paper; conferenceId: string; onSaved: () => void; onCancel: () => void;
}) {
  const queryClient = useQueryClient();
  const { register, handleSubmit, formState: { errors } } = useForm<PaperInput>({
    resolver: zodResolver(paperSchema),
    defaultValues: initial ?? { conferenceId, title: "", abstract: "", keywords: "", manuscriptUrl: "" },
  });
  const save = useMutation({
    mutationFn: async ({ conferenceId: selectedConferenceId, ...manuscript }: PaperInput): Promise<void> => {
      if (initial) await httpClient.put(`/papers/${initial.id}`, manuscript);
      else await httpClient.post("/papers", { conferenceId: selectedConferenceId, ...manuscript });
    },
    onSuccess: async () => { await queryClient.invalidateQueries({ queryKey: ["papers"] }); onSaved(); },
  });
  return <form aria-label={initial ? "Edit paper" : "Submit paper"} className="grid gap-4 rounded-xl border bg-white p-6" onSubmit={handleSubmit(input => save.mutate(input))}>
    <h2 className="text-xl font-semibold">{initial ? "Edit manuscript" : "Submit a paper"}</h2>
    <label className="grid gap-1">Conference<select {...register("conferenceId")} disabled={!!initial} className="rounded border p-2"><option value="">Select a conference</option>
      {conferences.filter(c => initial || new Date(c.submissionDeadlineUtc).getTime() > Date.now()).map(c => <option key={c.id} value={c.id}>{c.acronym} — {c.name}</option>)}
    </select></label>
    {errors.conferenceId && <p role="alert">{errors.conferenceId.message}</p>}
    {(["title", "abstract", "keywords", "manuscriptUrl"] as const).map(field => <label key={field} className="grid gap-1">
      {({ title: "Title", abstract: "Abstract", keywords: "Keywords", manuscriptUrl: "Manuscript URL" })[field]}
      {field === "abstract" ? <textarea rows={5} className="rounded border p-2" {...register(field)} aria-invalid={!!errors[field]} />
        : <input className="rounded border p-2" {...register(field)} aria-invalid={!!errors[field]} />}
      {errors[field] && <span role="alert" className="text-red-700">{errors[field]?.message}</span>}
    </label>)}
    <p className="text-sm text-slate-600">Provide an anonymous manuscript URL. Remove author names and affiliations from the manuscript.</p>
    {save.isError && <PaperError error={save.error} />}
    <div className="flex gap-3"><button className="rounded-lg bg-blue-700 px-4 py-2 text-white disabled:opacity-50" disabled={save.isPending}>{save.isPending ? "Saving…" : initial ? "Save changes" : "Submit paper"}</button>
      <button type="button" onClick={onCancel} disabled={save.isPending} className="rounded-lg border px-4 py-2">Cancel</button></div>
  </form>;
}

function Reviews({ paperId }: { paperId: string }) {
  const reviews = useQuery({ queryKey: ["paper-reviews", paperId], queryFn: async () => (await httpClient.get<AnonymousReview[]>(`/papers/${paperId}/reviews`)).data });
  return <section aria-label="Anonymous reviews" className="space-y-3 border-t pt-4">
    <h3 className="font-semibold">Anonymous reviews</h3>
    {reviews.isPending && <p role="status">Loading reviews…</p>}
    {reviews.isError && <PaperError error={reviews.error} />}
    {reviews.isSuccess && reviews.data.length === 0 && <p>No reviews available yet.</p>}
    {reviews.data?.map(review => <article key={review.id} className="rounded-lg bg-slate-50 p-4"><h4 className="font-semibold">Reviewer #{review.reviewerIndex}</h4><p>Score: {review.score}/5 · {review.recommendation}</p><p className="whitespace-pre-wrap">{review.commentsForAuthor}</p></article>)}
  </section>;
}

export function PapersPage() {
  const user = useAuthStore(state => state.user);
  const isChair = user?.roles.includes("Chair") ?? false;
  const canSubmit = isChair || (user?.roles.includes("Author") ?? false);
  const [params, setParams] = useSearchParams();
  const conferenceId = params.get("conferenceId") ?? "";
  const [status, setStatus] = useState("");
  const [search, setSearch] = useState("");
  const [page, setPage] = useState(1);
  const [editing, setEditing] = useState<Paper | "new" | null>(null);
  const [reviewPaperId, setReviewPaperId] = useState<string | null>(null);
  const [deletePaper, setDeletePaper] = useState<Paper | null>(null);
  const [notice, setNotice] = useState("");
  const queryClient = useQueryClient();
  const conferences = useQuery({ queryKey: ["conferences"], queryFn: async () => (await httpClient.get<Conference[]>("/papers/conferences")).data });
  const papers = useQuery({ queryKey: ["papers", user?.id, conferenceId, status, search, page], enabled: !!user,
    queryFn: async () => (await httpClient.get<PaperPage>("/papers", { params: { conferenceId: conferenceId || undefined, status: status || undefined, search: search || undefined, page, pageSize: 10 } })).data });
  const remove = useMutation({ mutationFn: (id: string) => httpClient.delete(`/papers/${id}`), onSuccess: async () => {
    setDeletePaper(null); setNotice("Paper deleted successfully."); await queryClient.invalidateQueries({ queryKey: ["papers"] });
  } });
  if (!user) return <p>Please <Link to="/login" className="underline">sign in</Link> to view your papers.</p>;
  return <section className="space-y-6">
    <header className="flex flex-wrap items-center justify-between gap-4"><div><h1 className="text-3xl font-bold">{isChair ? "All papers" : "My papers"}</h1><p className="text-slate-600">Manage submissions and follow review decisions.</p></div>
      {canSubmit && <button onClick={() => { setEditing("new"); setNotice(""); }} className="rounded-lg bg-blue-700 px-4 py-2 text-white">New submission</button>}
    </header>
    {notice && <p role="status" className="text-green-800">{notice}</p>}
    {conferences.isPending && <p role="status">Loading conferences…</p>}
    {conferences.isError && <PaperError error={conferences.error} />}
    {editing && conferences.data && <PaperEditor key={editing === "new" ? "new" : editing.id} initial={editing === "new" ? undefined : editing} conferences={conferences.data} conferenceId={conferenceId} onCancel={() => setEditing(null)} onSaved={() => { setEditing(null); setNotice("Paper saved successfully."); }} />}
    <div className="flex flex-wrap gap-3 rounded-xl border bg-white p-4">
      <label className="grid gap-1">Conference filter<select value={conferenceId} onChange={event => { const next = new URLSearchParams(params); if (event.target.value) { next.set("conferenceId", event.target.value); } else { next.delete("conferenceId"); } setParams(next); setPage(1); }} className="rounded border p-2"><option value="">All conferences</option>{conferences.data?.map(c => <option key={c.id} value={c.id}>{c.acronym}</option>)}</select></label>
      <label className="grid gap-1">Status<select value={status} onChange={event => { setStatus(event.target.value); setPage(1); }} className="rounded border p-2"><option value="">All statuses</option>{["Submitted", "UnderReview", "Accepted", "Rejected"].map(value => <option key={value}>{value}</option>)}</select></label>
      <label className="grid flex-1 gap-1">Search papers<input value={search} onChange={event => { setSearch(event.target.value); setPage(1); }} className="rounded border p-2" placeholder="Title or keywords" /></label>
    </div>
    {papers.isPending && <p role="status">Loading papers…</p>}
    {papers.isError && <><PaperError error={papers.error} /><button onClick={() => void papers.refetch()}>Try again</button></>}
    {papers.isSuccess && papers.data.items.length === 0 && <p>No papers match these filters.</p>}
    {papers.data?.items.map(paper => {
      const canManage = isChair || paper.authorId === user.id;
      return <article key={paper.id} className="space-y-4 rounded-xl border bg-white p-6">
        <div className="flex flex-wrap items-center justify-between gap-2"><h2 className="text-xl font-semibold">{paper.title}</h2><StatusBadge status={paper.status} /></div>
        {isChair && <p className="text-sm text-slate-600">Author: {paper.authorName}</p>}
        <p className="whitespace-pre-wrap">{paper.abstract}</p><p className="text-sm">Keywords: {paper.keywords}</p>
        <a href={/^https?:\/\//i.test(paper.manuscriptUrl) ? paper.manuscriptUrl : undefined} target="_blank" rel="noopener noreferrer" className="text-blue-700 underline">Open manuscript</a>
        <div className="flex flex-wrap gap-3">
          {canManage && paper.status === "Submitted" && <><button onClick={() => { setEditing(paper); setNotice(""); }} className="rounded border px-3 py-2">Edit paper</button><button onClick={() => { setDeletePaper(paper); remove.reset(); }} className="rounded border px-3 py-2 text-red-700">Delete paper</button></>}
          {canManage && <button onClick={() => setReviewPaperId(reviewPaperId === paper.id ? null : paper.id)} className="rounded border px-3 py-2">{reviewPaperId === paper.id ? "Hide reviews" : "View reviews"}</button>}
          {isChair && paper.status !== "Accepted" && paper.status !== "Rejected" && <Link to={`/papers/${paper.id}/assign`} className="rounded border px-3 py-2 text-blue-700">Assign reviewers</Link>}
        </div>
        {reviewPaperId === paper.id && <Reviews paperId={paper.id} />}
      </article>;
    })}
    {deletePaper && <section role="dialog" aria-modal="true" aria-label="Confirm paper deletion" className="space-y-3 rounded-xl border border-red-200 bg-red-50 p-6">
      <h2 className="font-semibold">Delete “{deletePaper.title}”?</h2><p>This removes the submission permanently.</p>
      {remove.isError && <PaperError error={remove.error} />}
      <button className="mr-3 rounded bg-red-700 px-4 py-2 text-white" disabled={remove.isPending} onClick={() => remove.mutate(deletePaper.id)}>{remove.isPending ? "Deleting…" : "Confirm delete"}</button>
      <button disabled={remove.isPending} onClick={() => setDeletePaper(null)}>Cancel deletion</button>
    </section>}
    {papers.data && <nav aria-label="Paper pagination" className="flex items-center gap-4"><button className="rounded border px-3 py-2" disabled={page <= 1} onClick={() => setPage(page - 1)}>Previous</button><span>Page {page} of {Math.max(1, papers.data.totalPages)} · {papers.data.totalCount} papers</span><button className="rounded border px-3 py-2" disabled={page >= papers.data.totalPages} onClick={() => setPage(page + 1)}>Next</button></nav>}
  </section>;
}
