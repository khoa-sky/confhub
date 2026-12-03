import { useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { Link, useNavigate } from "react-router";
import { useAuthStore } from "./authStore";
import { normalizeApiError, type ApiError } from "../../shared/api/httpClient";
import { ErrorAlert } from "../../shared/components/ErrorAlert";
const schema = z.object({ email: z.string().email(), password: z.string().min(8).max(100).regex(/[A-Z]/, "Include an uppercase letter.").regex(/[a-z]/, "Include a lowercase letter.").regex(/[0-9]/, "Include a number."), displayName: z.string().trim().min(1).max(150), affiliation: z.string().trim().min(1).max(200), role: z.enum(["Author", "Reviewer", "Chair"]) });
type Input = z.infer<typeof schema>;
export function RegisterPage() {
  const [error, setError] = useState<ApiError | null>(null);
  const registerAccount = useAuthStore(state => state.register);
  const navigate = useNavigate();
  const { register, handleSubmit, formState: { errors, isSubmitting } } = useForm<Input>({ resolver: zodResolver(schema), defaultValues: { role: "Author" } });
  const submit = handleSubmit(async input => {
    setError(null);
    try { await registerAccount(input); navigate("/conferences", { replace: true }); }
    catch (failure) { setError(normalizeApiError(failure)); }
  });
  return <section className="auth-card"><span className="eyebrow">JOIN THE COMMUNITY</span><h1>Create an account</h1><p>Your affiliation helps us prevent conflicts of interest.</p><ErrorAlert error={error}/>
    <form onSubmit={submit} noValidate>{([ ["displayName","Display name","text"], ["email","Email","email"], ["affiliation","Affiliation","text"], ["password","Password","password"] ] as const).map(([name,label,type]) => <label key={name}>{label}<input type={type} autoComplete={name === "password" ? "new-password" : name === "email" ? "email" : "off"} {...register(name)}/>{errors[name] && <small role="alert">{errors[name]?.message}</small>}</label>)}
    <label>Role<select {...register("role")}><option>Author</option><option>Reviewer</option><option>Chair</option></select></label>
    <button disabled={isSubmitting}>{isSubmitting ? "Creating account…" : "Create account"}</button></form><p>Already registered? <Link to="/login">Sign in</Link></p></section>;
}
