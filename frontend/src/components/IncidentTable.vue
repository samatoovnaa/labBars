<script setup>
import { getCurrentUser } from '../utils/auth.js'

defineProps({
  items: { type: Array, required: true },
})

const emit = defineEmits(['assign', 'changeStatus'])
const user = getCurrentUser()
</script>

<template>
  <table border="1" cellpadding="6">
    <thead>
      <tr>
        <th>ID</th>
        <th>Номер</th>
        <th>Тема</th>
        <th>Описание</th>
        <th>Статус</th>
        <th>Категория</th>
        <th>Исполнитель</th>
        <th>Действия</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="item in items" :key="item.id">
        <td>{{ item.id }}</td>
        <td>{{ item.number }}</td>
        <td>{{ item.title }}</td>
        <td>{{ item.description }}</td>
        <td>{{ item.status }}</td>
        <td>{{ item.categoryName }}</td>
        <td>{{ item.assigneeName }}</td>
        <td>
          <template v-if="user?.role === 'Dispatcher'">
            <button 
              v-if="item.status !== 'Closed' && item.status !== 'Cancelled'" 
              @click="emit('assign', item.id)"
            >
              Назначить
            </button>
            <button 
              v-if="item.status !== 'Closed' && item.status !== 'Cancelled'" 
              @click="emit('changeStatus', item.id, 'Cancelled')"
            >
              Отменить
            </button>
          </template>

          <template v-if="user?.role === 'Engineer'">
             <button 
              v-if="item.status === 'New' || item.status === 'Open'" 
              @click="emit('changeStatus', item.id, 'InProgress')"
            >
              Взять в работу
            </button>
            <button 
              v-if="item.status === 'InProgress' && item.assigneeUserId == user.userId" 
              @click="emit('changeStatus', item.id, 'Closed')"
            >
              Закрыть
            </button>
          </template>
        </td>
      </tr>
    </tbody>
  </table>
</template>

<style scoped>
  table { border-collapse: collapse; background: white; width: 100%; }
  th { background: #007a3d; color: white; }
  th, td { padding: 0.4rem 0.8rem; border: 1px solid #ccc; text-align: left;}
  button { margin-right: 5px; padding: 4px 8px; cursor: pointer; }
</style>