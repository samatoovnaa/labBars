<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()
const title = ref('')
const description = ref('')
const categoryId = ref(1)

const createIncident = async () => {
  try {
    // 1. Берем токен из хранилища 
    const token = localStorage.getItem('token')
    
    if (!token) {
      router.push('/login')
      return
    }

    // 2. Отправляем данные на сервер с реальным токеном
    const res = await fetch('http://localhost:5000/api/incidents', {
      method: 'POST',
      headers: { 
        'Content-Type': 'application/json', 
        'Authorization': `Bearer ${token}` 
      },
      body: JSON.stringify({ 
        title: title.value, 
        description: description.value, 
        categoryId: Number(categoryId.value) 
      })
    })
    
  
    if (res.status === 401) {
      localStorage.removeItem('token')
      router.push('/login')
      return
    }

    if (res.ok) {
      alert('Инцидент успешно создан!')
      router.push('/') 
    } else {
      
      const errorData = await res.json().catch(() => null)
      const errorMsg = errorData?.detail || 'Ошибка при создании'
      alert(`Ошибка ${res.status}: ${errorMsg}`)
    }
  } catch (err) {
    alert('Сервер не отвечает')
  }
}
</script>

<template>
  <div>
    <h2>Создать инцидент</h2>
    <form @submit.prevent="createIncident">
      <div>
        <label>Тема:</label>
        <input v-model="title" required placeholder="Например: Сбой сервера" />
      </div>
      <div>
        <label>Описание:</label>
        <textarea v-model="description" required placeholder="Подробности..."></textarea>
      </div>
      <div>
        <label>ID категории (число):</label>
        <input type="number" v-model="categoryId" required />
      </div>
      <button type="submit">Создать</button>
    </form>
    <br>
    <router-link to="/">← Вернуться к списку</router-link>
  </div>
</template>