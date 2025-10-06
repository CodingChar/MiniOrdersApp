<template>
  <div>
    <button @click="$router.back()">Volver a la lista</button>
    
    <div v-if="loading">Loading Order Details</div>
    
    <div v-else-if="error">
      Error: {{ error }}
    </div>
    
    <div v-else-if="order">
      <h1>Order Details</h1>
      
      <div>
        <h2>Información General</h2>
        <p><strong>ID:</strong> {{ order.id }}</p>
        <p><strong>Cliente:</strong> {{ order.client }}</p>
        <p><strong>Total:</strong> ${{ order.total }}</p>
        <p><strong>Fecha:</strong> {{ order.date }}</p>
      </div>
    </div>
    
    <div v-else>
      <p>Order not found</p>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue';
import { useRoute} from 'vue-router';
import type { Order } from '../models/Order';

const route = useRoute();

const order = ref<Order | null>(null);
const loading = ref(true);
const error = ref('');

const fetchOrderDetails = async () => {
  try {
    const orderId = route.params.id as string;
    const response = await fetch(`http://localhost:5001/api/orders/${orderId}`);
    
    if (!response.ok) {
      throw new Error(`Error ${response.status}`);
    }
    
    order.value = await response.json();
    
  } catch (err) {
    error.value = err instanceof Error ? err.message : 'Error';
  } finally {
    loading.value = false;
  }
};



onMounted(() => {
  fetchOrderDetails();
});
</script>