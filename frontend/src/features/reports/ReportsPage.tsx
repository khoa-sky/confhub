import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { httpClient, normalizeApiError } from '../../shared/api/httpClient';
interface ReportRow { paperId: string; title: string; conferenceAcronym: string; authorAffiliation: string; status: string; assignedReviewers: number; completedReviews: number; averageScore: number | null }
export function ReportsPage() {
  const [minimum, setMinimum] = useState(0);
  const [downloadError, setDownloadError] = useState<unknown>(null);
  const [downloading, setDownloading] = useState(false);
  const query = useQuery({ queryKey: ['paper-reports', minimum], queryFn: async () => (await httpClient.get<ReportRow[]>('/reports/papers', { params: { minCompletedReviews: minimum } })).data });
  async function download(format: 'CSV' | 'JSON') {
    setDownloading(true); setDownloadError(null);
    try {
      const response = await httpClient.get<Blob>('/reports/papers/export', { params: { format, minCompletedReviews: minimum }, responseType: 'blob', validateStatus: () => true });
      if (response.status >= 400) {
        let problem: { title?: string; detail?: string; traceId?: string } = {};
        try { problem = JSON.parse(await response.data.text()); } catch { /* Use fallback for non-JSON errors. */ }
        throw { status: response.status, title: problem.title || 'Export failed', detail: problem.detail || 'Unable to export the report.', traceId: problem.traceId };
      }
      const url = URL.createObjectURL(response.data);
      const anchor = document.createElement('a'); anchor.href = url; anchor.download = `confhub-paper-reports.${format.toLowerCase()}`;
      document.body.append(anchor); anchor.click(); anchor.remove(); setTimeout(() => URL.revokeObjectURL(url), 1000);
    } catch (error) {
      setDownloadError(error);
    } finally { setDownloading(false); }
  }
  const error = query.error || downloadError;
  return <section><h1>Paper reports</h1><label>Minimum completed reviews<select value={minimum} onChange={e => setMinimum(Number(e.target.value))}>{[0,1,2].map(n => <option key={n} value={n}>{n}</option>)}</select></label><div><button disabled={downloading} onClick={() => void download('CSV')}>Download CSV</button><button disabled={downloading} onClick={() => void download('JSON')}>Download JSON</button></div>{error ? <p role="alert">{normalizeApiError(error).detail}</p> : null}
    {query.isPending ? <p role="status">Loading reports…</p> : query.isError ? <button onClick={() => void query.refetch()}>Retry</button> : query.data.length === 0 ? <p>No papers match this filter.</p> : <div className="table-scroll"><table><caption>Conference paper review summary</caption><thead><tr>{['Paper','Conference','Affiliation','Status','Assigned','Completed','Average score'].map(title => <th key={title}>{title}</th>)}</tr></thead><tbody>{query.data.map(row => <tr key={row.paperId}><td>{row.title}</td><td>{row.conferenceAcronym}</td><td>{row.authorAffiliation}</td><td>{row.status}</td><td>{row.assignedReviewers}</td><td>{row.completedReviews}</td><td>{row.averageScore == null ? '—' : row.averageScore.toFixed(2)}</td></tr>)}</tbody></table></div>}
  </section>;
}
