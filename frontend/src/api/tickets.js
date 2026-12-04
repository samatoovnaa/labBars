import { fetchApi } from './client.js';

// Получение списка инцидентов
export function getIncidents(token) {
  return fetchApi('/api/incidents', {
    headers: { 'Authorization': `Bearer ${token}` }
  });
}

// Создание нового инцидента
export function createIncident(token, incidentData) {
  return fetchApi('/api/incidents', {
    method: 'POST',
    headers: { 'Authorization': `Bearer ${token}` },
    body: JSON.stringify(incidentData)
  });
}

// Назначение исполнителя
export function assignTicket(token, id, assigneeUserId) {
  return fetchApi(`/api/incidents/${id}/assignee`, {
    method: 'PATCH',
    headers: { 'Authorization': `Bearer ${token}` },
    body: JSON.stringify({ assigneeUserId: Number(assigneeUserId) })
  });
}

// Смена статуса 
export function changeStatus(token, id, status) {
  return fetchApi(`/api/incidents/${id}/status`, {
    method: 'PATCH',
    headers: { 'Authorization': `Bearer ${token}` },
    body: JSON.stringify({ status })

  });
}
export function getEmployees(token) {
  return fetchApi('/api/employees', {
    headers: { 'Authorization': `Bearer ${token}` }
  });
}