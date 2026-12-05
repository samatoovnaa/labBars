<script setup>
import { ref, watch } from 'vue'
import { useRouter } from 'vue-router'
import { fetchApi } from '../api/client.js'

const router = useRouter()
const login = ref({ username: '', password: '' })
const errorMsg = ref('')
const isLoading = ref(false)

// Сбрасываем ошибку, как только пользователь начал править поля
watch(login, () => { errorMsg.value = '' }, { deep: true })

const submitLogin = async () => {
  errorMsg.value = ''
  isLoading.value = true

  try {
    const data = await fetchApi('/api/auth/login', {
      method: 'POST',
      body: JSON.stringify({
        username: login.value.username,
        password: login.value.password
      })
    })

    if (!data?.token) {
      throw new Error('Сервер не вернул токен')
    }

    localStorage.setItem('token', data.token)
    router.push('/')
  } catch (err) {
    if (err.status === 401) {
      errorMsg.value = 'Неверный логин или пароль'
    } else {
      errorMsg.value = err.message || 'Ошибка сервера. Проверьте, запущен ли бэкенд.'
    }
  } finally {
    isLoading.value = false
  }
}
</script>

<template>
  <main>
    <h2>Вход в систему</h2>
    <p>Доступ только для сотрудников Департамента ИБ ПАО «СИБУР Холдинг».</p>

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
  form p { margin-bottom: 0.8rem; }
  label { font-weight: 600; }
  input { padding: 0.3rem; min-width: 260px; }
  button {
    padding: 0.5rem 1rem;
    background: #007a3d;
    color: white;
    border: none;
    cursor: pointer;
  }
  button:disabled { background: #999; cursor: not-allowed; }
</style>