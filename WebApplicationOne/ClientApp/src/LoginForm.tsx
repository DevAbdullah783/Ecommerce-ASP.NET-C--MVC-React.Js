import React, { useState } from 'react';

interface LoginFormProps {
  antiForgeryToken: string;
  accountCreatedMsg?: string;
  loginErrorMsg?: string;
}

export function LoginForm({ antiForgeryToken, accountCreatedMsg, loginErrorMsg }: LoginFormProps) {
  const [username, setUsername] = useState<string>('');
  const [password, setPassword] = useState<string>('');
  const [showPassword, setShowPassword] = useState<boolean>(false);
  const [isSubmitting, setIsSubmitting] = useState<boolean>(false);

  // Button stays disabled until both fields have non-space characters
  const isFormValid = username.trim().length > 0 && password.trim().length > 0;

  return (
    <form
      action="/Home/LoginAttempt"
      method="post"
      className="mx-auto text-start"
      style={{ maxWidth: '400px' }}
      onSubmit={() => setIsSubmitting(true)}
    >
      <input type="hidden" name="__RequestVerificationToken" value={antiForgeryToken} />

      {accountCreatedMsg && (
        <div
          className="alert alert-success py-2 px-3 small mb-3 border-0 shadow-sm"
          style={{ borderRadius: '10px', backgroundColor: '#ecfdf5', color: '#065f46' }}
          role="alert"
        >
          ✓ {accountCreatedMsg}
        </div>
      )}

      {loginErrorMsg && (
        <div
          className="alert alert-danger py-2 px-3 small mb-3 border-0 shadow-sm"
          style={{ borderRadius: '10px', backgroundColor: '#fef2f2', color: '#991b1b' }}
          role="alert"
        >
          {loginErrorMsg}
        </div>
      )}

      <div className="mb-3">
        <label htmlFor="Username" className="form-label fw-semibold small text-secondary mb-1">
          Username
        </label>
        <input
          type="text"
          id="Username"
          name="Username"
          placeholder="Enter your username"
          className="form-control py-2 px-3"
          style={{
            borderRadius: '10px',
            border: '1.5px solid #dee2e6',
            boxShadow: '0 2px 5px rgba(0, 0, 0, 0.03)',
          }}
          value={username}
          onChange={(e: React.ChangeEvent<HTMLInputElement>) => setUsername(e.target.value)}
          required
        />
      </div>

      <div className="mb-4">
        <label htmlFor="Password" className="form-label fw-semibold small text-secondary mb-1">
          Password
        </label>
        <div className="input-group">
          <input
            type={showPassword ? 'text' : 'password'}
            id="Password"
            name="Password"
            placeholder="Enter your password"
            className="form-control py-2 px-3"
            style={{
              borderTopLeftRadius: '10px',
              borderBottomLeftRadius: '10px',
              border: '1.5px solid #dee2e6',
              borderRight: 'none',
              boxShadow: '0 2px 5px rgba(0, 0, 0, 0.03)',
            }}
            value={password}
            onChange={(e: React.ChangeEvent<HTMLInputElement>) => setPassword(e.target.value)}
            required
          />
          <button
            type="button"
            className="btn btn-outline-secondary px-3 fw-medium"
            style={{
              borderTopRightRadius: '10px',
              borderBottomRightRadius: '10px',
              border: '1.5px solid #dee2e6',
              borderLeft: 'none',
              backgroundColor: '#f8fafc',
              color: '#475569',
            }}
            onClick={() => setShowPassword(!showPassword)}
          >
            {showPassword ? 'Hide' : 'Show'}
          </button>
        </div>
      </div>

      <button
        type="submit"
        className="btn btn-primary w-100 py-2 fw-semibold"
        style={{
          borderRadius: '12px',
          background: isFormValid && !isSubmitting
            ? 'linear-gradient(135deg, #0d6efd 0%, #0a58ca 100%)'
            : undefined,
          boxShadow: isFormValid && !isSubmitting
            ? '0 8px 18px rgba(13, 110, 253, 0.25)'
            : 'none',
          transition: 'all 0.2s ease',
        }}
        disabled={!isFormValid || isSubmitting}
      >
        {isSubmitting ? 'Signing in...' : 'Sign In'}
      </button>
    </form>
  );
}
