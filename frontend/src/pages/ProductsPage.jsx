import { useCallback } from 'react';
import { useParams } from 'react-router-dom';
import { getBranch } from '../api/branches.js';
import { getFranchise } from '../api/franchises.js';
import { createProduct, getProducts } from '../api/products.js';
import { useApiData } from '../hooks/useApiData.js';
import Breadcrumbs from '../components/Breadcrumbs.jsx';
import ErrorMessage from '../components/ErrorMessage.jsx';
import Loading from '../components/Loading.jsx';
import ProductForm from '../components/ProductForm.jsx';
import ProductRow from '../components/ProductRow.jsx';

export default function ProductsPage() {
  const { branchId } = useParams();

  const loadPage = useCallback(async () => {
    // The branch tells us its franchise, which we need for the breadcrumb.
    const branch = await getBranch(branchId);
    const [franchise, products] = await Promise.all([
      getFranchise(branch.franchiseId),
      getProducts(branchId),
    ]);
    return { branch, franchise, products };
  }, [branchId]);

  const { data, setData, loading, error, reload } = useApiData(loadPage);

  const handleCreate = async (product) => {
    await createProduct(branchId, product);
    reload();
  };

  // Updates only the edited row in memory, so the page does not reload completely.
  const handleStockUpdated = (updatedProduct) => {
    setData((current) => ({
      ...current,
      products: current.products.map((product) =>
        product.id === updatedProduct.id ? updatedProduct : product,
      ),
    }));
  };

  if (loading) return <Loading text="Loading products…" />;
  if (error) return <ErrorMessage message={error} onRetry={reload} />;

  const { branch, franchise, products } = data;

  return (
    <section>
      <Breadcrumbs
        items={[
          { label: 'Franchises', to: '/franchises' },
          { label: franchise.name, to: `/franchises/${franchise.id}/branches` },
          { label: branch.name },
        ]}
      />

      <header className="page-header">
        <h1>{branch.name}</h1>
        <p className="muted">Products and stock of this branch.</p>
      </header>

      <ProductForm onSubmit={handleCreate} />

      {products.length === 0 ? (
        <p className="empty">This branch has no products yet.</p>
      ) : (
        <table className="table card">
          <thead>
            <tr>
              <th>Product</th>
              <th className="numeric">Current stock</th>
              <th>Update stock</th>
            </tr>
          </thead>
          <tbody>
            {products.map((product) => (
              <ProductRow key={product.id} product={product} onUpdated={handleStockUpdated} />
            ))}
          </tbody>
        </table>
      )}
    </section>
  );
}
