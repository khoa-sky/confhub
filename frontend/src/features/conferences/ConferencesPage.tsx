import { useState } from "react";
import { Link } from "react-router";
import { useForm } from "react-hook-form";
import { z } from "zod";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { httpClient } from "../../shared/api/httpClient";
import { useAuthStore } from "../auth/authStore";
import { PaperError } from "../papers/PaperFeedback";
import type { Conference } from "../papers/paperTypes";

const schema = z.object({
  acronym: z.string().trim().min(1, "Acronym is required.").max(50),
  name: z.string().trim().min(1, "Name is required.").max(250),
  description: z.string().trim().max(2000),
  submissionDeadlineUtc: z.string().refine(value => new Date(value).getTime() > Date.now(), "Deadline must be in the future."),
});
type ConferenceInput = z.infer<typeof schema>;

export function ConferencesPage() {
  const user = useAuthStore(state => state.user);
  const isChair = user?.roles.includes("Chair") ?? false;
  const [showForm, setShowForm] = useState(false);
  const [created, setCreated] = useState(false);
  const queryClient = useQueryClient();
  const conferences = useQuery({ queryKey: ["conferences"], queryFn: async () => (await httpClient.get<Conference[]>("/papers/conferences")).data });
  const { register, handleSubmit, reset, formState: { errors } } = useForm<ConferenceInput>({ resolver: zodResolver(schema) });
  const create = useMutation({
    mutationFn: (input: ConferenceInput) => httpClient.post("/papers/conferences", { ...input, submissionDeadlineUtc: new Date(input.submissionDeadlineUtc).toISOString() }),
    onSuccess: async () => { reset(); setShowForm(false); setCreated(true); await queryClient.invalidateQueries({ queryKey: ["conferences"] }); },
  });

  return <section className="space-y-6">
    <header className="flex flex-wrap items-center justify-between gap-4"><div><h1 className="text-3xl font-bold">Conferences</h1><p className="text-slate-600">Find a venue for your next contribution.</p></div>
      {isChair && <button className="rounded-lg bg-blue-700 px-4 py-2 text-white" onClick={() => { setShowForm(!showForm); create.reset(); setCreated(false); }}>{showForm ? "Cancel" : "Create conference"}</button>}
    </header>
    {created && <p role="status" className="text-green-800">Conference created successfully.</p>}
    {showForm && isChair && <form onSubmit={handleSubmit(input => create.mutate(input))} className="grid gap-4 rounded-xl border bg-white p-6" aria-label="Create conference">
      <h2 className="text-xl font-semibold">New conference</h2>
      {(["acronym", "name", "description", "submissionDeadlineUtc"] as const).map(field => <label key={field} className="grid gap-1">
        {({ acronym: "Acronym", name: "Conference name", description: "Description", submissionDeadlineUtc: "Submission deadline" })[field]}
        <input {...register(field)} type={field === "submissionDeadlineUtc" ? "datetime-local" : "text"} className="rounded border p-2" aria-invalid={!!errors[field]} />
        {errors[field] && <span role="alert" className="text-red-700">{errors[field]?.message}</span>}
      </label>)}
      {create.isError && <PaperError error={create.error} />}
      <button disabled={create.isPending} className="rounded-lg bg-blue-700 px-4 py-2 text-white disabled:opacity-50">{create.isPending ? "Creating…" : "Save conference"}</button>
    </form>}
    {conferences.isPending && <p role="status">Loading conferences…</p>}
    {conferences.isError && <><PaperError error={conferences.error} /><button onClick={() => void conferences.refetch()}>Try again</button></>}
    {conferences.isSuccess && conferences.data.length === 0 && <p>No conferences yet.</p>}
    <div className="grid gap-4 md:grid-cols-2">{conferences.data?.map(conference => {
      const isOpen = new Date(conference.submissionDeadlineUtc).getTime() > Date.now();
      return <article key={conference.id} className="space-y-3 rounded-xl border bg-white p-6">
        <span className="text-sm font-semibold text-blue-700">{conference.acronym}</span><h2 className="text-xl font-semibold">{conference.name}</h2><p>{conference.description}</p>
        <p className="text-sm">Deadline: <time dateTime={conference.submissionDeadlineUtc}>{new Date(conference.submissionDeadlineUtc).toLocaleString()}</time></p>
        <p className={isOpen ? "text-green-800" : "text-slate-500"}>{isOpen ? "Open for submissions" : "Submissions closed"}</p>
        {isOpen && <Link className="font-semibold text-blue-700 underline" to={`/papers?conferenceId=${encodeURIComponent(conference.id)}`}>View papers and submit</Link>}
      </article>;
    })}</div>
  </section>;
}
