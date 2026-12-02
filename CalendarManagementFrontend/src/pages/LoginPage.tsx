import { useState, type SubmitEvent } from "react";
import { Navigate, useLocation, useNavigate } from "react-router-dom";
import { useAuth } from "../features/auth/authContext";
import "../styles/form.css";
import "./HomePage.css";

function LoginPage() {
  const { user, login } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState<string | null>(null);
  const [isLoggingIn, setIsLoggingIn] = useState(false);

  const from = (location.state as { from?: string } | null)?.from ?? "/calendar";

  if (user) {
    return <Navigate to={from} replace />;
  }

  async function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();

    if (!email.trim() || !password) {
      setError("Fyll i e-post och lösenord.");
      return;
    }

    setIsLoggingIn(true);
    setError(null);

    try {
      await login(email.trim(), password);
      navigate(from, { replace: true });
    } catch (err) {
      setError(err instanceof Error ? err.message : "Kunde inte logga in.");
      setPassword(""); // töm lösenordet efter ett misslyckat försök
    } finally {
      setIsLoggingIn(false);
    }
  }

  return (
    <div className="login-page">
      <form className="form login-form" onSubmit={handleSubmit} noValidate>
        <h2>Logga in</h2>

        <div className="form-field">
          <label htmlFor="login-email">E-post</label>
          <input
            id="login-email"
            type="email"
            autoComplete="username"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            autoFocus
          />
        </div>

        <div className="form-field">
          <label htmlFor="login-password">Lösenord</label>
          <input
            id="login-password"
            type="password"
            autoComplete="current-password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />
        </div>

        {error && (
          <p className="form-error" role="alert">
            {error}
          </p>
        )}

        <div className="form-actions">
          <button type="submit" className="form-submit" disabled={isLoggingIn}>
            {isLoggingIn ? "Loggar in..." : "Logga in"}
          </button>
        </div>
      </form>
    </div>
  );
}

export default LoginPage;