import React from 'react';
import ReactDOM from 'react-dom/client';
import { LoginForm } from './LoginForm';

const rootEl = document.getElementById('react-login-root');

if (rootEl) {
  ReactDOM.createRoot(rootEl).render(
    <React.StrictMode>
      <LoginForm
        antiForgeryToken={rootEl.dataset.token ?? ''}
        accountCreatedMsg={rootEl.dataset.created || undefined}
        loginErrorMsg={rootEl.dataset.error || undefined}
      />
    </React.StrictMode>
  );
}
