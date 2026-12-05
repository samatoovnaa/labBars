export const baseUrl = import.meta.env.VITE_API_BASE_URL;

if (!baseUrl) {
  console.warn(
    '[API] VITE_API_BASE_URL не задан. Запросы будут идти на текущий origin. ' +
    'Добавьте VITE_API_BASE_URL в .env и перезапустите dev-сервер.'
  );
}

export async function fetchApi(endpoint, options = {}) {
  const response = await fetch(`${baseUrl ?? ''}${endpoint}`, {
    ...options, 
    headers: {
      'Content-Type': 'application/json',
      ...options.headers,
    },
  });

  if (!response.ok) {
    let errorMsg = `Ошибка сервера (HTTP ${response.status})`;
    let errorData = null;

    try {
      errorData = await response.json();
      errorMsg = errorData?.detail || errorData?.title || errorMsg;
    } catch (e) {
      // Если ответ не JSON 
    }
    
    const error = new Error(errorMsg);
    error.status = response.status;
    error.data = errorData;
    throw error;
  }

  // Обработка пустого ответа
  if (response.status === 204) {
    return null;
  }

  // Безопасный парсинг JSON
  const text = await response.text();
  if (!text) return null;
  
  try {
    return JSON.parse(text);
  } catch (e) {
    throw new Error('Сервер вернул некорректный JSON');
  }
}