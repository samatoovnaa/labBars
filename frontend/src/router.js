import { createRouter, createWebHistory } from 'vue-router'
import IncidentList from './pages/IncidentList.vue'
import IncidentNew from './pages/IncidentNew.vue'
import Login from './pages/Login.vue'

const routes = [
  { path: '/', component: IncidentList, meta: { requiresAuth: true } },
  { path: '/new', component: IncidentNew, meta: { requiresAuth: true } },
  { path: '/login', component: Login },
]

export const router = createRouter({
  history: createWebHistory(),
  routes,
})

// ГЛОБАЛЬНЫЙ ЗАЩИТНИК МАРШРУТОВ
router.beforeEach((to, from, next) => {
  const token = localStorage.getItem('token')
  
  // Если страница требует авторизации, а токена нет — кидаем на логин
  if (to.meta.requiresAuth && !token) {
    next('/login')
  } 
  // Если пользователь уже вошел (есть токен), но пытается открыть /login — кидаем на главную
  else if (to.path === '/login' && token) {
    next('/')
  } 

  else {
    next()
  }
})