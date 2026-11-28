<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router' // Добавлено для редиректа
import IncidentTable from '../components/IncidentTable.vue'

const items = ref([])
const router = useRouter() // Инициализация роутера

const loadIncidents = async () => {
  try {
    
    const token = localStorage.getItem('token')
    
   
    if (!token) {
      router.push('/login')
      return
    }

    
    const res = await fetch('http://localhost:5000/api/incidents', {
      headers: { 'Authorization': `Bearer ${token}` }
    })

    
    if (res.status === 401) {
      localStorage.removeItem('token')
      router.push('/login')
      return
    }

    items.value = await res.json()
  } catch (err) {
    console.error("Ошибка при загрузке инцидентов:", err)
  }
}

onMounted(() => loadIncidents())
</script>

<template>
  <div>
    <h2>Список инцидентов</h2>
    <router-link to="/new">➕ Создать новый инцидент</router-link>
    <br><br>
    <IncidentTable :items="items" />
  </div>
</template>