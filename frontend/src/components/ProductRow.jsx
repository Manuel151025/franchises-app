import { useState } from 'react';
import { updateProductStock } from '../api/products.js';

/** One table row. Each row keeps its own "saving" and "error" state. */
export default function ProductRow({ product, onUpdated }) {
  const [stock, setStock] = useState(String(product.stock));
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');

  const parsedStock = Number(stock);
  const isValid = stock !== '' && Number.isInteger(parsedStock) && parsedStock >= 0;
  const hasChanges = isValid && parsedStock !== product.stock;

  const handleSave = async () => {
    setSaving(true);
    setError('');

    try {
      const updated = await updateProductStock(product.id, parsedStock);
      onUpdated(updated);
    } catch (err) {
      setError(err.message);
    } finally {
      setSaving(false);
    }
  };

  return (
    <tr>
      <td>{product.name}</td>
      <td className="numeric">{product.stock}</td>
      <td>
        <div className="stock-editor">
          <input
            type="number"
            min="0"
            step="1"
            value={stock}
            aria-label={`New stock for ${product.name}`}
            onChange={(event) => setStock(event.target.value)}
            disabled={saving}
          />
          <button
            type="button"
            className="btn btn-primary btn-small"
            onClick={handleSave}
            disabled={!hasChanges || saving}
          >
            {saving ? 'Saving…' : 'Save'}
          </button>
        </div>
        {!isValid && <small className="field-error">Enter a whole number ≥ 0.</small>}
        {error && <small className="field-error">{error}</small>}
      </td>
    </tr>
  );
}
