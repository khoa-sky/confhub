import { useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { Link, useLocation, useNavigate } from "react-router";
import { useAuthStore } from "./authStore";
import { normalizeApiError, type ApiError } from "../../shared/api/httpClient";
import { ErrorAlert } from "../../shared/components/ErrorAlert";
const schema = z.object({ email: z.string().email("Enter a valid email address."), password: z.string().min(1, "Password is required.") });
type LoginInput = z.infer<typeof schema>;
export function LoginPage() {
  const [error, setError] = useState<ApiError | null>(null);
  const login = useAuthStore(state => state.login);
  const navigate = useNavigate();
  const location = useLocation();
  const { register, handleSubmit, setValue, formState: { errors, isSubmitting } } = useForm<LoginInput>({ resolver: zodResolver(schema) });
  const submit = handleSubmit(async ({ email, password }) => {
    setError(null);
    try {
      await login(email, password);
      const returnPath = location.state?.from;
      navigate(typeof returnPath === "string" && returnPath.startsWith("/") && !returnPath.startsWith("//") ? returnPath : "/conferences", { replace: true });
    } catch (failure) { setError(normalizeApiError(failure)); }
  });
  return <section className="auth-card"><span className="eyebrow">WELCOME TO CONFHUB</span><h1>Sign in</h1><p>Manage submissions and confidential peer reviews.</p><ErrorAlert error={error} />
    <form onSubmit={submit} noValidate><label>Email<input type="email" autoComplete="email" {...register("email")} /></label>{errors.email && <small role="alert">{errors.email.message}</small>}
    <label>Password<input type="password" autoComplete="current-password" {...register("password")} /></label>{errors.password && <small role="alert">{errors.password.message}</small>}
    <button disabled={isSubmitting}>{isSubmitting ? "Signing in…" : "Sign in"}</button></form>
    <div className="demo-accounts"><small>Try a demo account</small><div className="button-row">{[["Chair", "chair@confhub.local"], ["Author", "author@dthu.edu.vn"], ["Reviewer", "reviewer1@ctu.edu.vn"]].map(([role,email]) => <button key={role} type="button" className="secondary" onClick={() => { setValue("email", email); setValue("password", "Password123"); }}>{role}</button>)}</div></div>
    <p>New here? <Link to="/register">Create an account</Link></p></section>;
}
