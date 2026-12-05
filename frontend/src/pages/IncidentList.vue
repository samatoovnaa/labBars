<script setup>
import { ref, onMounted, computed } from 'vue'
import { useRouter } from 'vue-router'
import IncidentTable from '../components/IncidentTable.vue'
import { getIncidents, assignTicket, changeStatus, getEmployees } from '../api/tickets.js'

const items = ref([])
const router = useRouter()

const isLoading = ref(false)
const errorMsg = ref('')

const statusFilter = ref('')
const filteredItems = computed(() => {
  if (!statusFilter.value) return items.value
  return items.value.filter(item => item.status === statusFilter.value)
})

// Разделяем «данных нет вообще» и «после фильтра пусто»
const isEmpty = computed(() => items.value.length === 0)
const isFilterEmpty = computed(
  () => items.value.length > 0 && filteredItems.value.length === 0
)

const employees = ref([])
const showModal = ref(false)
const currentIncidentId = ref(null)
const selectedEmployeeId = ref('')
const modalError = ref('')

const loadIncidents = async () => {
  isLoading.value = true
  errorMsg.value = ''
  try {
    const token = localStorage.getItem('token')
    if (!token) {
      router.push('/login')
      return
    }
    items.value = await getIncidents(token)
  } catch (err) {
    if (err.status === 401) {
      localStorage.removeItem('token')
      router.push('/login')
      return
    }
    errorMsg.value = err.message || 'Не удалось загрузить инциденты'
  } finally {
    isLoading.value = false
  }
}

const openAssignModal = async (id) => {
  currentIncidentId.value = id
  selectedEmployeeId.value = ''
  modalError.value = ''

  if (employees.value.length === 0) {
    try {
      const token = localStorage.getItem('token')
      employees.value = await getEmployees(token)
    } catch (err) {
      if (err.status === 401) {
        localStorage.removeItem('token')
        router.push('/login')
        return
      }
      modalError.value = err.message || 'Не удалось загрузить список сотрудников'
      showModal.value = true
      return
    }
  }

  showModal.value = true
}

const confirmAssign = async () => {
  if (!selectedEmployeeId.value) {
    modalError.value = 'Выберите сотрудника из списка'
    return
  }

  modalError.value = ''
  try {
    const token = localStorage.getItem('token')
    await assignTicket(token, currentIncidentId.value, selectedEmployeeId.value)
    showModal.value = false
    await loadIncidents()
  } catch (err) {
    if (err.status === 401) {
      localStorage.removeItem('token')
      router.push('/login')
      return
    }
    modalError.value = `Не удалось назначить: ${err.message}`
  }
}

const handleStatusChange = async (id, newStatus) => {
  try {
    const token = localStorage.getItem('token')
    await changeStatus(token, id, newStatus)
    await loadIncidents()
  } catch (err) {
    if (err.status === 401) {
      localStorage.removeItem('token')
      router.push('/login')
      return
    }
    errorMsg.value = `Не удалось сменить статус: ${err.message}`
  }
}

onMounted(() => loadIncidents())
</script>

<template>
  <div>
    <h2>Список инцидентов</h2>
    <router-link to="/new">➕ Создать новый инцидент</router-link>
    <br><br>

    <div style="margin-bottom: 1rem;">
      <label>Фильтр по статусу: </label>
      <select v-model="statusFilter">
        <option value="">Все статусы</option>
        <option value="New">New</option>
        <option value="InProgress">InProgress</option>
        <option value="Closed">Closed</option>
        <option value="Cancelled">Cancelled</option>
      </select>
    </div>

    <!-- 1. loading -->
    <div v-if="isLoading" style="color: blue; font-weight: bold; margin: 1rem 0;">
      ⏳ Загрузка данных...
    </div>

    <!-- 2. error + retry -->
    <div v-else-if="errorMsg" style="color: red; font-weight: bold; margin: 1rem 0;">
      ❌ {{ errorMsg }}
      <button @click="loadIncidents" style="margin-left: 10px; padding: 4px 8px; cursor: pointer;">
        🔄 Повторить
      </button>
    </div>

    <!-- 3a. empty: данных нет вообще -->
    <div v-else-if="isEmpty" style="color: gray; margin: 1rem 0;">
      Список пуст. Создайте первый инцидент!
    </div>

    <!-- 3b. пусто после фильтра -->
    <div v-else-if="isFilterEmpty" style="color: gray; margin: 1rem 0;">
      По выбранному статусу инцидентов нет.
      <a href="#" @click.prevent="statusFilter = ''">Сбросить фильтр</a>
    </div>

    <!-- 4. data -->
    <IncidentTable
      v-else
      :items="filteredItems"
      @assign="openAssignModal"
      @changeStatus="handleStatusChange"
    />

    <!-- Модальное окно назначения -->
    <div v-if="showModal" class="modal-overlay">
      <div class="modal-content">
        <h3>Назначить исполнителя</h3>
        <p>Выберите сотрудника для инцидента #{{ currentIncidentId }}:</p>

        <p v-if="modalError" style="color: red; font-weight: bold;">
          {{ modalError }}
        </p>

        <select v-model="selectedEmployeeId" class="modal-select">
          <option disabled value="">-- Выберите сотрудника --</option>
          <option v-for="emp in employees" :key="emp.id" :value="emp.id">
            {{ emp.name }} (ID: {{ emp.id }})
          </option>
        </select>

        <div class="modal-actions">
          <button @click="confirmAssign" class="btn-save">Назначить</button>
          <button @click="showModal = false" class="btn-cancel">Отмена</button>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.modal-overlay {
  position: fixed;
  top: 0; left: 0; right: 0; bottom: 0;
  background: rgba(0, 0, 0, 0.5);
  display: flex;
  justify-content: center;
  align-items: center;
  z-index: 1000;
}
.modal-content {
  background: white;
  padding: 2rem;
  border-radius: 8px;
  min-width: 350px;
  box-shadow: 0 4px 6px rgba(0,0,0,0.1);
}
.modal-content h3 { margin-top: 0; color: #007a3d; }
.modal-select {
  width: 100%;
  padding: 0.5rem;
  margin: 1rem 0;
  border: 1px solid #ccc;
  border-radius: 4px;
  font-size: 16px;
}
.modal-actions {
  display: flex;
  gap: 10px;
  justify-content: flex-end;
}
.btn-save {
  background: #007a3d;
  color: white;
  border: none;
  padding: 0.5rem 1rem;
  border-radius: 4px;
  cursor: pointer;
}
.btn-cancel {
  background: #eee;
  color: #333;
  border: none;
  padding: 0.5rem 1rem;
  border-radius: 4px;
  cursor: pointer;
}
</style>