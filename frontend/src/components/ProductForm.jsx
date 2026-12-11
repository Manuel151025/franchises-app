import { useState } from 'react';
import ErrorMessage from './ErrorMessage.jsx';

const NAME_MAX_LENGTH = 100; // same limit as the backend

export default function ProductForm({ onSubmit }) {
  const [name, setName] = useState('');
  const [stock, setStock] = useState('0');
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState('');

  const validate = () => {
    if (!name.trim()) return 'Name is required.';
    if (stock === '' || !Number.isInteger(Number(stock)) || Number(stock) < 0) {
      return 'Stock must be a whole number equal to or greater than 0.';
    }
    return '';
  };

  const handleSubmit = async (event) => {
    event.preventDefault();

    const validationError = validate();
    if (validationError) {
      setError(validationError);
      return;
    }

    setSubmitting(true);
    setError('');

    try {
      await onSubmit({ name: name.trim(), stock: Number(stock) });
      setName('');
      setStock('0');
    } catch (err) {
      setError(err.message);
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <form className="card form" onSubmit={handleSubmit} noValidate>
      <label className="field">
        <span>New product</span>
        <input
          type="text"
          value={name}
          placeholder="e.g. Cheeseburger"
          maxLength={NAME_MAX_LENGTH}
          onChange={(event) => setName(event.target.value)}
          disabled={submitting}
        />
      </label>
      <label className="field field-small">
        <span>Initial stock</span>
        <input
          type="number"
          min="0"
          step="1"
          value={stock}
          onChange={(event) => setStock(event.target.value)}
          disabled={submitting}
        />
      </label>
      <button type="submit" className="btn btn-primary" disabled={submitting}>
        {submitting ? 'Saving…' : 'Create product'}
      </button>
      <ErrorMessage message={error} />
    </form>
  );
}
