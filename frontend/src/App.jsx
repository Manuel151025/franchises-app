import { Link, Navigate, Route, Routes } from 'react-router-dom';
import FranchisesPage from './pages/FranchisesPage.jsx';
import BranchesPage from './pages/BranchesPage.jsx';
import ProductsPage from './pages/ProductsPage.jsx';
import NotFoundPage from './pages/NotFoundPage.jsx';

export default function App() {
  return (
    <div className="app">
      <header className="topbar">
        <Link to="/franchises" className="brand">
          Franchise Manager
        </Link>
      </header>

      <main className="container">
        <Routes>
          <Route path="/" element={<Navigate to="/franchises" replace />} />
          <Route path="/franchises" element={<FranchisesPage />} />
          <Route path="/franchises/:franchiseId/branches" element={<BranchesPage />} />
          <Route path="/branches/:branchId/products" element={<ProductsPage />} />
          <Route path="*" element={<NotFoundPage />} />
        </Routes>
      </main>
    </div>
  );
}
