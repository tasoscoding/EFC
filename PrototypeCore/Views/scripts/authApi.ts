type AuthResponse = {
    success: boolean;
    token: string;
}

export async function authenticate(password: string) {
    const response = await fetch(
        'api/auth',
        { method: 'POST', body: JSON.stringify({ password }) }
    );
    const auth = await response.json() as AuthResponse;

    if (!auth.success)
        throw new Error('Invalid credentials');

    localStorage.setItem('apiAuthToken', auth.token);
}
