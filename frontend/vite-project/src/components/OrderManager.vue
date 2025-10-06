<script setup lang="ts">
import { onMounted, ref } from "vue";
import type { Order } from "../models/Order";

const ordersList = ref<Order[]>();

const loading = ref<boolean>(false);

const error = ref<string>("");


const fetchOrders = async () => {
  try {
    loading.value = true 
    const response = await fetch("http://localhost:5001/api/orders");

    if (!response.ok) {
        throw new Error(
        `An Error Has Ocurred: ${response.status} - ${response.statusText}`
      );
    }

    const data = await response.json();
    ordersList.value = data;
    console.log(ordersList.value); //Data loaded.
  } catch (err){
    error.value = err instanceof Error ? err.message : 'Unknown error occurred';
    console.log(err);
  }finally{
    loading.value = false;
  }
};

onMounted(async () => {
    await fetchOrders();
});
</script>

<template>
  <div>
    <form action="">
      <input type="text" placeholder="Client Name:" id="orderClient" />
      <input
        type="number"
        placeholder="Total($) of the order"
        id="orderTotal"
      />
      <input type="submit" value="Add Order" />
    </form>
  </div>

  <div v-if="loading">
    Loading Orders...
  </div>

  <div v-else-if="error">
    {{ error }}
  </div>


  <div v-else>
    <ul v-for="order in ordersList">
        <li key="order.id">
        
            
        
        </li>
    </ul>
  </div>
</template>

<style scoped></style>
