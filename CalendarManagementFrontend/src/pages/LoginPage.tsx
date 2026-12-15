import { useState, type SubmitEvent } from "react";
import { Navigate, useLocation, useNavigate } from "react-router-dom";
import { useAuth } from "../features/auth/authContext";
import "../styles/form.css";
import "./HomePage.css";
import "./LoginPage.css";

function LoginPage() {
  const { user, login } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState<string | null>(null);
  const [isLoggingIn, setIsLoggingIn] = useState(false);
  const [showPassword, setShowPassword] = useState(false);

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
  <div className="uv-login-page">
    <form
      className="uv-login-card"
      onSubmit={handleSubmit}
      noValidate
    >
      {/* Plats för framtida PNG-logga */}
      <div className="uv-login-logo">
        <h1>UNITED VISION</h1>
        <span>PRODUCTION</span>
      </div>

      <div className="uv-login-field">
        <label htmlFor="login-email">E-postadress</label>
        <input
          id="login-email"
          type="email"
          autoComplete="username"
          placeholder="namn@exempel.se"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          autoFocus
          disabled={isLoggingIn}
        />
      </div>

      <div className="uv-login-field">
        <label htmlFor="login-password">Lösenord</label>

        <div className="uv-login-password">
          <input
            id="login-password"
            type={showPassword ? "text" : "password"}
            autoComplete="current-password"
            placeholder="Ange ditt lösenord"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            disabled={isLoggingIn}
          />

          <button
            type="button"
            className="uv-login-eye"
            onClick={() => setShowPassword(!showPassword)}
            aria-label={
              showPassword ? "Dölj lösenord" : "Visa lösenord"
            }
            aria-pressed={showPassword}
          >
            <svg
              width="20"
              height="20"
              viewBox="0 0 24 24"
              fill="none"
              stroke="currentColor"
              strokeWidth="1.8"
              strokeLinecap="round"
              strokeLinejoin="round"
              aria-hidden="true"
            >
              <path d="M2 12s3.5-6 10-6 10 6 10 6-3.5 6-10 6S2 12 2 12Z" />
              <circle cx="12" cy="12" r="3" />
              {!showPassword && (
                <path d="M3 3l18 18" />
              )}
            </svg>
          </button>
        </div>
      </div>

      {error && (
        <p className="uv-login-error" role="alert">
          {error}
        </p>
      )}

      <button
        type="submit"
        className="uv-login-submit"
        disabled={isLoggingIn}
      >
        {isLoggingIn ? "Loggar in..." : "Logga in"}
      </button>
    </form>
  </div>
);
}

export default LoginPage;