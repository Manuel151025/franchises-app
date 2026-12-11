import { Link } from 'react-router-dom';
import { createFranchise, getFranchises } from '../api/franchises.js';
import { useApiData } from '../hooks/useApiData.js';
import ErrorMessage from '../components/ErrorMessage.jsx';
import Loading from '../components/Loading.jsx';
import NameForm from '../components/NameForm.jsx';

export default function FranchisesPage() {
  // getFranchises is defined outside the component, so its reference never changes.
  const { data: franchises, loading, error, reload } = useApiData(getFranchises);

  const handleCreate = async (name) => {
    await createFranchise(name);
    reload();
  };

  return (
    <section>
      <header className="page-header">
        <h1>Franchises</h1>
        <p className="muted">Create a franchise and open it to manage its branches.</p>
      </header>

      <NameForm
        label="New franchise"
        placeholder="e.g. Burger House"
        submitText="Create franchise"
        onSubmit={handleCreate}
      />

      {loading && <Loading text="Loading franchises…" />}
      {!loading && <ErrorMessage message={error} onRetry={reload} />}

      {!loading && !error && franchises?.length === 0 && (
        <p className="empty">No franchises yet. Create the first one above.</p>
      )}

      {!loading && !error && franchises?.length > 0 && (
        <ul className="list">
          {franchises.map((franchise) => (
            <li key={franchise.id} className="list-item">
              <span className="item-name">{franchise.name}</span>
              <Link to={`/franchises/${franchise.id}/branches`} className="btn btn-secondary">
                View branches
              </Link>
            </li>
          ))}
        </ul>
      )}
    </section>
  );
}
