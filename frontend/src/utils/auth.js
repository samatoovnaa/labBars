export function getCurrentUser() {
  const token = localStorage.getItem('token');
  if (!token) return null;

  try {
    const payload = JSON.parse(atob(token.split('.')[1]));
    const role = payload.role || payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];
    
        const userId = payload.sub || payload.nameid || payload.userId;

    return { role, userId };
  } catch (error) {
    console.error("Не удалось прочитать токен:", error);
    return null;
  }
}