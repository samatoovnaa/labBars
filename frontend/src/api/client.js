export const baseUrl = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5000';

export async function fetchApi(endpoint, options = {}) {
  const response = await fetch(`${baseUrl}${endpoint}`, {
    ...options, 
    headers: {
      'Content-Type': 'application/json',
      ...options.headers,
    },
  });

  if (!response.ok) {
    let errorMsg = 'Ошибка при запросе к серверу';
    try {
      const errorData = await response.json();
      errorMsg = errorData?.detail || errorData?.title || errorMsg;
    } catch (e) {
      
    }
    
    const error = new Error(errorMsg);
    error.status = response.status;
    throw error;
  }

  
  if (response.status === 204) {
    return null;
  }

  
  const text = await response.text();
  return text ? JSON.parse(text) : null;
}