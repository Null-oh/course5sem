const API_URLS = {
    user: 'http://127.0.0.1:5001/api/user',
    call: 'http://127.0.0.1:5004/api/call',
    tariff: 'http://127.0.0.1:5003/api/tariff'
};

let authToken = localStorage.getItem('authToken') || '';

async function apiRequest(endpoint, method = 'GET', data = null) {
    const url = endpoint.startsWith('http') ? endpoint : 
                endpoint.startsWith('/user') ? API_URLS.user + endpoint.substring(5) :
                endpoint.startsWith('/call') ? API_URLS.call + endpoint.substring(5) :
                endpoint.startsWith('/tariff') ? API_URLS.tariff + endpoint.substring(7) :
                endpoint;

    const headers = {
        'Content-Type': 'application/json'
    };

    if (authToken) {
        headers['Authorization'] = `Bearer ${authToken}`;
    }

    const fetchOptions = {
        method: method,
        headers: headers,
        mode: 'cors',
        credentials: 'omit'
    };

    if (data && (method === 'POST' || method === 'PUT')) {
        fetchOptions.body = JSON.stringify(data);
    }

    try {
        const response = await fetch(url, fetchOptions);
        console.log('Ответ статус:', response.status);
        console.log('Ответ заголовки:', response.headers);

        if (response.status == 401) {
            if (url.includes('/login')) {
                const result = await response.json();
                return { ok: false, status: 401, data: result };
            }

            authToken = '';
            localStorage.removeItem('authToken');
            alert('Сессия истекла. Пожалуйста, войдите снова.');
            return null;
        }
        
        const result = await response.json();
        return { ok: response.ok, status: response.status, data: result };
    } catch (error) {
        console.error('API Error:', error);
        return { ok: false, error: error.message };
    }
}

function setAuthToken(token) {
    authToken = token;
    localStorage.setItem('authToken', token);
}

function getAuthToken() {
    return authToken;
}

function isAuthenticated() {
    return !!authToken;
}

function formatJson(data) {
    return JSON.stringify(data, null, 2);
}