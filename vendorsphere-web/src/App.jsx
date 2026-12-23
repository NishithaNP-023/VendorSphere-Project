import { Navigate, Route, Routes } from 'react-router-dom';
import { Typography } from '@mui/material';
import { useAuth } from './hooks/useAuth';
import Login from './Login';
import Layout from './Layout';
import ProtectedRoute from './ProtectedRoute';
import DashboardPage from './features/dashboard/DashboardPage';
import VendorsPage from './features/vendors/VendorsPage';
import ProductsPage from './features/products/ProductsPage';
import OrdersPage from './features/orders/OrdersPage';
import OrderCreatePage from './features/orders/OrderCreatePage';
import OrderDetailPage from './features/orders/OrderDetailPage';
import EvaluationPage from './features/evaluation/EvaluationPage';
import RecommendPage from './features/recommendation/RecommendPage';
import UsersPage from './features/users/UsersPage';
import SettingsPage from './features/settings/SettingsPage';
import OrganizationsPage from './features/organizations/OrganizationsPage';

const ADMIN = ['OrgAdmin'];
const STAFF = ['OrgAdmin', 'Officer'];

// The Super Admin has no business data, so they start on the organizations page
function Home() {
    const { user } = useAuth();
    return user.role === 'SuperAdmin' ? <Navigate to="/organizations" replace /> : <DashboardPage />;
}

export default function App() {
    const { user } = useAuth();
    return (
        <Routes>
            <Route path="/login" element={user ? <Navigate to="/" replace /> : <Login />} />
            <Route element={<ProtectedRoute><Layout /></ProtectedRoute>}>
                <Route index element={<Home />} />
                <Route path="vendors" element={<ProtectedRoute roles={STAFF}><VendorsPage /></ProtectedRoute>} />
                <Route path="products" element={<ProtectedRoute roles={STAFF}><ProductsPage /></ProtectedRoute>} />
                <Route path="orders" element={<ProtectedRoute roles={STAFF}><OrdersPage /></ProtectedRoute>} />
                <Route path="orders/new" element={<ProtectedRoute roles={['Officer']}><OrderCreatePage /></ProtectedRoute>} />
                <Route path="orders/:id" element={<ProtectedRoute roles={STAFF}><OrderDetailPage /></ProtectedRoute>} />
                <Route path="evaluation" element={<ProtectedRoute roles={STAFF}><EvaluationPage /></ProtectedRoute>} />
                <Route path="recommend" element={<ProtectedRoute roles={STAFF}><RecommendPage /></ProtectedRoute>} />
                <Route path="users" element={<ProtectedRoute roles={ADMIN}><UsersPage /></ProtectedRoute>} />
                <Route path="settings" element={<ProtectedRoute roles={ADMIN}><SettingsPage /></ProtectedRoute>} />
                <Route path="organizations" element={<ProtectedRoute roles={['SuperAdmin']}><OrganizationsPage /></ProtectedRoute>} />
                <Route path="*" element={<Typography variant="h6">Page not found.</Typography>} />
            </Route>
        </Routes>
    );
}