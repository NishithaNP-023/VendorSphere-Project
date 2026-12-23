import { useState } from 'react';
import api from './api';
import { AuthContext } from './AuthContextValue';
export function AuthProvider({ children }) {
    const [user, setUser] = useState(() => {
        try {
            return JSON.parse(localStorage.getItem('user'));
        } catch {
            return null;
        }
    });

    const login = async (username, password) => {
        const { data } = await api.post('/auth/login', {
            username,
            password
        });

        localStorage.setItem('token', data.token);

        const u = {
            username: data.username,
            role: data.role,
            organizationId: data.organizationId
        };

        localStorage.setItem('user', JSON.stringify(u));
        setUser(u);
    };

    const logout = () => {
        localStorage.removeItem('token');
        localStorage.removeItem('user');
        setUser(null);
    };

    return (
        <AuthContext.Provider value={{ user, login, logout }}>
            {children}
        </AuthContext.Provider>
    );
}
