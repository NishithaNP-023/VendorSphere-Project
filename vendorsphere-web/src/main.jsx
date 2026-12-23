import React from 'react';
import ReactDOM from 'react-dom/client';
import { BrowserRouter } from 'react-router-dom';
import CssBaseline from '@mui/material/CssBaseline';
import App from './App';
import { AuthProvider } from './AuthContext';
import { ConfirmProvider } from './ConfirmContext';

ReactDOM.createRoot(document.getElementById('root')).render(
    <React.StrictMode>
        <BrowserRouter>
            <AuthProvider>
                <CssBaseline />
                <ConfirmProvider>
                    <App />
                </ConfirmProvider>
            </AuthProvider>
        </BrowserRouter>
    </React.StrictMode>
);