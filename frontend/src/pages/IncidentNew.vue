<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { createIncident } from '../api/tickets.js'
import { fetchApi } from '../api/client.js'

const router = useRouter()
const title = ref('')
const description = ref('')
const categoryId = ref(null)
const categories = ref([])
const isSubmitting = ref(false)
const errorMsg = ref('')

onMounted(async () => {
  try {
    const token = localStorage.getItem('token')
    if (!token) return router.push('/login')
    
    categories.value = await fetchApi('/api/categories', {
      headers: { 'Authorization': `Bearer ${token}` }
    })
    if (categories.value.length > 0) {
      categoryId.value = categories.value[0].id
    }
  } catch (err) {
    errorMsg.value = "Ошибка загрузки категорий"
  }
})

const submitIncident = async () => {
  isSubmitting.value = true
  errorMsg.value = ''
  try {
    const token = localStorage.getItem('token')
    if (!token) return router.push('/login')

    const payload = { 
      title: title.value, 
      description: description.value, 
      categoryId: Number(categoryId.value) 
    }

    await createIncident(token, payload)
    alert('Инцидент успешно создан!')
    router.push('/') 
  } catch (err) {
    if (err.status === 401) {
      localStorage.removeItem('token')
      router.push('/login')
      return
    }
    errorMsg.value = err.message
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <div>
    <h2>Создать инцидент</h2>
    <div v-if="errorMsg" style="color: red; margin-bottom: 10px;">{{ errorMsg }}</div>
    
    <form @submit.prevent="submitIncident">
      <div class="form-group">
        <label>Тема:</label>
        <input v-model="title" required placeholder="Например: Сбой сервера" />
      </div>
      <div class="form-group">
        <label>Описание (от 10 до 500 символов):</label>
        <textarea 
          v-model="description" 
          required 
          minlength="10" 
          maxlength="500" 
          placeholder="Подробности..."
        ></textarea>
      </div>
      <div class="form-group">
        <label>Категория:</label>
        <select v-model="categoryId" required>
          <option v-for="c in categories" :key="c.id" :value="c.id">
            {{ c.name }}
          </option>
        </select>
      </div>
      <button type="submit" :disabled="isSubmitting">
        {{ isSubmitting ? 'Создание...' : 'Создать' }}
      </button>
    </form>
    <br>
    <router-link to="/">← Вернуться к списку</router-link>
  </div>
</template>

<style scoped>
form { max-width: 480px; display: flex; flex-direction: column; gap: 1rem; }
.form-group { display: flex; flex-direction: column; }
label { font-weight: 600; margin-bottom: 0.35rem; }
input, textarea, select {
  width: 100%; padding: 0.5rem 0.7rem;
  border: 1px solid #ccc; border-radius: 4px; box-sizing: border-box;
}
button {
  align-self: flex-start; padding: 0.55rem 1.5rem;
  background: #007a3d; color: #fff; border: none;
  border-radius: 4px; cursor: pointer;
}
button:disabled { background: #999; cursor: not-allowed; }
</style>