import { useCallback } from 'react';
import { Link, useParams } from 'react-router-dom';
import { getFranchise, getTopStockProducts } from '../api/franchises.js';
import { createBranch, getBranches } from '../api/branches.js';
import { useApiData } from '../hooks/useApiData.js';
import Breadcrumbs from '../components/Breadcrumbs.jsx';
import ErrorMessage from '../components/ErrorMessage.jsx';
import Loading from '../components/Loading.jsx';
import NameForm from '../components/NameForm.jsx';

export default function BranchesPage() {
  const { franchiseId } = useParams();

  const loadPage = useCallback(async () => {
    const [franchise, branches] = await Promise.all([
      getFranchise(franchiseId),
      getBranches(franchiseId),
    ]);
    return { franchise, branches };
  }, [franchiseId]);

  const loadReport = useCallback(() => getTopStockProducts(franchiseId), [franchiseId]);

  const { data, loading, error, reload } = useApiData(loadPage);
  const report = useApiData(loadReport);

  const handleCreate = async (name) => {
    await createBranch(franchiseId, name);
    reload();
  };

  if (loading) return <Loading text="Loading branches…" />;
  if (error) return <ErrorMessage message={error} onRetry={reload} />;

  const { franchise, branches } = data;

  return (
    <section>
      <Breadcrumbs items={[{ label: 'Franchises', to: '/franchises' }, { label: franchise.name }]} />

      <header className="page-header">
        <h1>{franchise.name}</h1>
        <p className="muted">Branches of this franchise.</p>
      </header>

      <NameForm
        label="New branch"
        placeholder="e.g. Downtown"
        submitText="Create branch"
        onSubmit={handleCreate}
      />

      {branches.length === 0 ? (
        <p className="empty">This franchise has no branches yet.</p>
      ) : (
        <ul className="list">
          {branches.map((branch) => (
            <li key={branch.id} className="list-item">
              <span className="item-name">{branch.name}</span>
              <Link to={`/branches/${branch.id}/products`} className="btn btn-secondary">
                View products
              </Link>
            </li>
          ))}
        </ul>
      )}

      <section className="card report">
        <h2>Top stock product per branch</h2>
        {report.loading && <Loading text="Loading report…" />}
        {!report.loading && <ErrorMessage message={report.error} onRetry={report.reload} />}
        {!report.loading && !report.error && report.data.length === 0 && (
          <p className="empty">No products registered in this franchise yet.</p>
        )}
        {!report.loading && !report.error && report.data.length > 0 && (
          <table className="table">
            <thead>
              <tr>
                <th>Branch</th>
                <th>Product</th>
                <th className="numeric">Stock</th>
              </tr>
            </thead>
            <tbody>
              {report.data.map((row) => (
                <tr key={row.branchId}>
                  <td>{row.branchName}</td>
                  <td>{row.productName}</td>
                  <td className="numeric">{row.stock}</td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </section>
    </section>
  );
}
