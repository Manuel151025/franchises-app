import { useState } from 'react';
import ErrorMessage from './ErrorMessage.jsx';

const NAME_MAX_LENGTH = 100; // same limit as the backend

/**
 * Small form with a single "name" field. Used to create franchises and branches.
 * `onSubmit` receives the trimmed name and must return a promise.
 */
export default function NameForm({ label, placeholder, submitText, onSubmit }) {
  const [name, setName] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState('');

  const handleSubmit = async (event) => {
    event.preventDefault();

    const trimmedName = name.trim();
    if (!trimmedName) {
      setError('Name is required.');
      return;
    }

    setSubmitting(true);
    setError('');

    try {
      await onSubmit(trimmedName);
      setName('');
    } catch (err) {
      setError(err.message);
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <form className="card form" onSubmit={handleSubmit} noValidate>
      <label className="field">
        <span>{label}</span>
        <input
          type="text"
          value={name}
          placeholder={placeholder}
          maxLength={NAME_MAX_LENGTH}
          onChange={(event) => setName(event.target.value)}
          disabled={submitting}
        />
      </label>
      <button type="submit" className="btn btn-primary" disabled={submitting}>
        {submitting ? 'Saving…' : submitText}
      </button>
      <ErrorMessage message={error} />
    </form>
  );
}
