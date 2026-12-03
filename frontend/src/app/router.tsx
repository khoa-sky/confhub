import { useEffect, useState } from "react";
import { Link, NavLink, Navigate, Outlet, useLocation, createBrowserRouter } from "react-router";
import { LoginPage } from "../features/auth/LoginPage";
import { RegisterPage } from "../features/auth/RegisterPage";
import { useAuthStore } from "../features/auth/authStore";
import { ConferencesPage } from "../features/conferences/ConferencesPage";
import { PapersPage } from "../features/papers/PapersPage";
import { AssignReviewerPage } from "../features/invitations/AssignReviewerPage";
import { RespondInvitationPage } from "../features/invitations/RespondInvitationPage";
import { BlindReviewPage } from "../features/reviews/BlindReviewPage";
import { ReportsPage } from "../features/reports/ReportsPage";
import { normalizeApiError } from "../shared/api/httpClient";

export function AuthGuard() {
  const user = useAuthStore(state => state.user);
  const location = useLocation();
  return user ? <Outlet/> : <Navigate to="/login" replace state={{ from: location.pathname + location.search }}/>;
}
export function RoleGuard({ roles }: { roles: string[] }) {
  const user = useAuthStore(state => state.user);
  return user?.roles.some(role => roles.includes(role)) ? <Outlet/> : <section className="card"><h1>Access restricted</h1><p>Your current role cannot access this page.</p><Link to="/conferences">Browse conferences</Link></section>;
}
function Layout() {
  const { user, logout, restoreSession } = useAuthStore();
  const [ready, setReady] = useState(false);
  const [logoutError, setLogoutError] = useState("");
  const [menuOpen, setMenuOpen] = useState(false);
  useEffect(() => { void restoreSession().finally(() => setReady(true)); }, [restoreSession]);
  const chair = user?.roles.includes("Chair");
  const reviewer = user?.roles.includes("Reviewer");
  return <><header className="site-header"><Link className="brand" to="/conferences">ConfHub<span>RESEARCH, REVIEWED.</span></Link><button className="menu-toggle secondary" aria-label="Toggle navigation" aria-expanded={menuOpen} onClick={() => setMenuOpen(!menuOpen)}>Menu</button>
    <nav aria-label="Main navigation" className={menuOpen ? "open" : ""} onClick={() => setMenuOpen(false)}><NavLink to="/conferences">Conferences</NavLink>{user && (chair || user.roles.includes("Author")) && <NavLink to="/papers">Papers</NavLink>}{(reviewer || chair) && <NavLink to="/reviewer/assignments">My assignments</NavLink>}{chair && <NavLink to="/reports">Reports</NavLink>}
    {user ? <><span className="user-label">{user.displayName} · {user.roles.join(", ")}</span><button className="secondary" onClick={() => { void logout().catch(error => setLogoutError(normalizeApiError(error).detail)); }}>Sign out</button></> : <NavLink to="/login">Sign in</NavLink>}</nav></header>
    <main className="page-container">{logoutError && <p role="alert">{logoutError}</p>}{ready ? <Outlet/> : <p role="status">Restoring your session…</p>}</main><footer>ConfHub · A space for thoughtful research and fair peer review.</footer></>;
}
export const router = createBrowserRouter([{ element: <Layout/>, children: [
  { index: true, element: <Navigate to="/conferences" replace/> },
  { path: "login", element: <LoginPage/> }, { path: "register", element: <RegisterPage/> },
  { path: "conferences", element: <ConferencesPage/> },
  { path: "invitations/respond", element: <RespondInvitationPage/> },
  { element: <AuthGuard/>, children: [
    { element: <RoleGuard roles={["Author", "Chair"]}/>, children: [{ path: "papers", element: <PapersPage/> }] },
    { element: <RoleGuard roles={["Chair"]}/>, children: [{ path: "papers/:id/assign", element: <AssignReviewerPage/> }, { path: "reports", element: <ReportsPage/> }] },
    { element: <RoleGuard roles={["Reviewer", "Chair"]}/>, children: [{ path: "reviewer/assignments", element: <BlindReviewPage/> }, { path: "papers/:id/blind", element: <BlindReviewPage/> }] },
  ] },
  { path: "*", element: <section><h1>Page not found</h1><Link to="/conferences">Browse conferences</Link></section> },
] }]);
