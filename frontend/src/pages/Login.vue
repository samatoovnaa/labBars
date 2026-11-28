<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()
const login = ref({ username: '', password: '' })
const errorMsg = ref('')
const isLoading = ref(false)

const submitLogin = async () => {
  errorMsg.value = ''
  isLoading.value = true

  try {
    // Отправляем данные на реальный эндпоинт бэкенда
    const res = await fetch('http://localhost:5000/api/auth/login', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ 
        username: login.value.username, 
        password: login.value.password 
      })
    })

    if (res.ok) {
      // Если логин и пароль верные, бэкенд возвращает токен
      const data = await res.json()
      
      localStorage.setItem('token', data.token)
      
      router.push('/')
    } else {
      errorMsg.value = 'Неверный логин или пароль'
    }
  } catch (err) {
    console.error(err)
    errorMsg.value = 'Сервер не отвечает. Проверьте, запущен ли бэкенд.'
  } finally {
    isLoading.value = false
  }
}
</script>

<template>
  <main>
    <h2>Вход в систему</h2>
    <p>Доступ только для сотрудников Департамента ИБ ПАО «СИБУР Холдинг».</p>

    <!-- Блок для вывода ошибки (красным текстом) -->
    <p v-if="errorMsg" style="color: red; font-weight: bold;">
      {{ errorMsg }}
    </p>

    <form @submit.prevent="submitLogin">
      <p>
        <label for="username">Логин (корпоративный)</label><br />
        <input
          id="username"
          v-model="login.username"
          name="username"
          type="text"
          required
          autofocus
          :disabled="isLoading"
        />
      </p>
      <p>
        <label for="password">Пароль</label><br />
        <input
          id="password"
          v-model="login.password"
          name="password"
          type="password"
          required
          :disabled="isLoading"
        />
      </p>
      <button type="submit" :disabled="isLoading">
        {{ isLoading ? 'Вход...' : 'Войти' }}
      </button>
    </form>
  </main>
</template>

<style scoped>
  form p {
    margin-bottom: 0.8rem;
  }
  label {
    font-weight: 600;
  }
  input {
    padding: 0.3rem;
    min-width: 260px;
  }
  button {
    padding: 0.5rem 1rem;
    background: #007a3d;
    color: white;
    border: none;
    cursor: pointer;
  }
  button:disabled {
    background: #999;
    cursor: not-allowed;
  }
</style>