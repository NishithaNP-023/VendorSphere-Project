import { Link, Outlet } from 'react-router-dom';
import { AppBar, Box, Button, Container, Toolbar, Typography } from '@mui/material';
import { useAuth } from './hooks/useAuth';
import { useConfirm } from './ConfirmContext';


const menus = {
    SuperAdmin: [{ label: 'Organizations', path: '/organizations' }],
    OrgAdmin: [
        { label: 'Dashboard', path: '/' },
        { label: 'Vendors', path: '/vendors' },
        { label: 'Products', path: '/products' },
        { label: 'Orders', path: '/orders' },
        { label: 'Scores', path: '/evaluation' },
        { label: 'Recommend', path: '/recommend' },
        { label: 'Users', path: '/users' },
        { label: 'Settings', path: '/settings' },
    ],
    Officer: [
        { label: 'Dashboard', path: '/' },
        { label: 'Vendors', path: '/vendors' },
        { label: 'Products', path: '/products' },
        { label: 'Orders', path: '/orders' },
        { label: 'Scores', path: '/evaluation' },
        { label: 'Recommend', path: '/recommend' },
    ],
};

export default function Layout() {
    const { user, logout } = useAuth();
    const items = menus[user.role] ?? [];
    const confirm = useConfirm();

    const handleLogout = async () => {
        const ok = await confirm({
            title: 'Log out?',
            message: 'You will need to sign in again to continue.',
            confirmText: 'Log out',
        });
        if (ok) logout();
    };
    return (
        <>
            <AppBar position="static">
                <Toolbar>
                    <Typography variant="h6" sx={{ mr: 3 }}>VendorSphere</Typography>
                    {items.map((i) => (
                        <Button key={i.path} color="inherit" component={Link} to={i.path}>{i.label}</Button>
                    ))}
                    <Box sx={{ flexGrow: 1 }} />
                    <Typography variant="body2" sx={{ mr: 2 }}>{user.username} ({user.role})</Typography>
                    <Button color="inherit" onClick={handleLogout}>Logout</Button>
                </Toolbar>
            </AppBar>
            <Container sx={{ mt: 3 }}>
                <Outlet />
            </Container>
        </>
    );
}