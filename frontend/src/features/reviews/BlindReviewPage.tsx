import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { Link, useParams } from 'react-router';
import { httpClient, normalizeApiError } from '../../shared/api/httpClient';

interface BlindPaper { id: string; title: string; abstract: string; keywords: string; manuscriptUrl: string; status: string }
interface Assignment { id: string; paperId: string; paperTitle: string; status: string }
function ErrorNotice({ error }: { error: unknown }) {
  const problem = normalizeApiError(error);
  return <p role="alert">{problem.status}: {problem.detail} {problem.traceId && `Trace: ${problem.traceId}`}</p>;
}
export function ReviewerAssignmentsPage() {
  const query = useQuery({ queryKey: ['my-assignments'], queryFn: async () => (await httpClient.get<Assignment[]>('/invitations/my-assignments')).data });
  return <section><h1>My review assignments</h1>{query.isPending ? <p role="status">Loading assignments…</p> : query.isError ? <ErrorNotice error={query.error} /> : query.data.length === 0 ? <p>No review assignments yet.</p> : <ul>{query.data.map(a => <li key={a.id}><strong>{a.paperTitle}</strong> — {a.status} {a.status === 'Accepted' && <Link to={`/papers/${a.paperId}/blind`}>Review manuscript</Link>}{a.status === 'Pending' && <span>Respond using your invitation link first.</span>}</li>)}</ul>}</section>;
}
export function BlindReviewPage() {
  const { id } = useParams();
  const client = useQueryClient();
  const [score, setScore] = useState(3);
  const [comments, setComments] = useState('');
  const [confidential, setConfidential] = useState('');
  const query = useQuery({ queryKey: ['blind-paper', id], enabled: !!id, queryFn: async () => (await httpClient.get<BlindPaper>(`/papers/${id}/blind-view`)).data });
  const submit = useMutation({ mutationFn: async () => httpClient.post(`/papers/${id}/reviews`, { score, commentsForAuthor: comments.trim(), confidentialCommentsForChair: confidential.trim() || null }), onSuccess: () => { void client.invalidateQueries({ queryKey: ['my-assignments'] }); } });
  if (!id) return <ReviewerAssignmentsPage />;
  if (query.isPending) return <p role="status">Loading anonymous manuscript…</p>;
  if (query.isError) return <ErrorNotice error={query.error} />;
  const paper = query.data;
  return <section><Link to="/reviewer/assignments">Back to assignments</Link><p className="badge">Double-Blind Peer Review Mode — Author Identity Hidden</p><h1>{paper.title}</h1><p>{paper.abstract}</p><p>Keywords: {paper.keywords}</p><p>Status: {paper.status}</p>{/^https?:\/\//i.test(paper.manuscriptUrl) ? <a href={paper.manuscriptUrl} target="_blank" rel="noopener noreferrer">Open anonymous manuscript</a> : <p>Manuscript link is unavailable.</p>}
    {submit.isSuccess ? <p role="status">Review submitted successfully.</p> : <form onSubmit={e => { e.preventDefault(); submit.mutate(); }}><h2>Submit your review</h2><label>Score<select value={score} onChange={e => setScore(Number(e.target.value))}>{[1,2,3,4,5].map(n => <option key={n} value={n}>{n}</option>)}</select></label><label>Comments for author<textarea required value={comments} onChange={e => setComments(e.target.value)} /></label><label>Confidential comments for chair<textarea value={confidential} onChange={e => setConfidential(e.target.value)} /></label>{submit.isError && <ErrorNotice error={submit.error} />}<button disabled={submit.isPending || !comments.trim()}>{submit.isPending ? 'Submitting…' : 'Submit review'}</button></form>}
  </section>;
}
