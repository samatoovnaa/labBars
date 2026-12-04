<script setup>
import { ref, onMounted, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'

const appTitle = 'СИБУР · Управление рисками и инцидентами ИБ'
const router = useRouter()
const route = useRoute()

// Состояние авторизации
const isLoggedIn = ref(false)

// Функция проверки наличия токена
const checkAuth = () => {
  const token = localStorage.getItem('token')
  isLoggedIn.value = !!token
}

// Проверяем при загрузке страницы
onMounted(() => {
  checkAuth()
})

// Проверяем при каждой смене страницы (например, после успешного логина)
watch(() => route.path, () => {
  checkAuth()
})

// Функция выхода
const logout = () => {
  localStorage.removeItem('token')
  isLoggedIn.value = false
  router.push('/login')
}
</script>

<template>
  <header>
    <h1>{{ appTitle }}</h1>
    <nav>
      <router-link to="/">Список инцидентов</router-link>
      <router-link to="/new">Создать инцидент</router-link>
      
      <!-- Если НЕ авторизован, показываем Вход -->
      <router-link v-if="!isLoggedIn" to="/login">Вход</router-link>
      
      <!-- Если авторизован, показываем кнопку Выйти -->
      <button v-if="isLoggedIn" @click="logout">Выйти</button>
    </nav>
  </header>
</template>

<style scoped>
  header {
    margin-bottom: 1rem;
    padding-bottom: 0.5rem;
    border-bottom: 2px solid #007a3d;
  }
  h1 {
    font-size: 1.2rem;
    color: #007a3d;
    margin: 0 0 0.5rem 0;
  }
  nav {
    display: flex;
    gap: 0.5rem;
  }
  /* Применяем одинаковые стили и к ссылкам (a), и к кнопке (button) */
  nav a, nav button {
    padding: 0.4rem 1rem;
    border: 1px solid #007a3d;
    background: transparent;
    color: #007a3d;
    text-decoration: none;
    border-radius: 3px;
    cursor: pointer;
    font-family: inherit;
    font-size: 16px;
  }
  nav a:hover, nav button:hover {
    background: #e6f5ec;
  }
  /* router-link-active — класс, который Vue добавляет активной ссылке */
  nav a.router-link-active {
    background: #007a3d;
    color: white;
  }
</style>