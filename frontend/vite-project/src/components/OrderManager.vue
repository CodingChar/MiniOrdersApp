<script setup lang="ts">
import { onMounted, reactive, ref } from "vue";
import type { Order } from "../models/Order";
import type { OrderRequest } from "../models/OrderRequest";
import Swal from "sweetalert2";

import { useRouter } from "vue-router"; // ✅ Agregar esto

const router = useRouter(); // ✅ Inicializar el router

const ordersList = ref<Order[]>([]);
const formData = reactive<OrderRequest>({
  client: "",
  total: 0,
});

const loading = ref<boolean>(false);

const error = ref<string>("");

const fetchOrders = async () => {
  try {
    loading.value = true;
    const response = await fetch("http://localhost:5001/api/orders");

    if (!response.ok) {
      throw new Error(
        `An Error Has Ocurred: ${response.status} - ${response.statusText}`
      );
    }

    const data = await response.json();
    ordersList.value = data;
    console.log(ordersList.value); //Data loaded.
  } catch (err) {
    error.value = err instanceof Error ? err.message : "Unknown error occurred";
    console.log(err);
  } finally {
    loading.value = false;
  }
};

const createOrder = async () => {
  //Validations

  if (formData.client.trim().length == 0 || formData.total < 0) {
    console.log("invalid input");
    Swal.fire({
      title: "Invalid Input",
      icon: "error",
    });
    return;
  }

  const response = await fetch("http://localhost:5001/api/orders/create", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(formData),
  });

  console.log("Response status:", response.status);

  if (!response.ok) {
    let errorText = `Error ${response.status}`;
    try {
      const errorData = await response.json();
      errorText = errorData.message || errorData.title || errorText;
    } catch {
      errorText = `${response.status} - ${response.statusText}`;
    }
    throw new Error(errorText);
  }

  const newOrder: Order = await response.json();

  console.log(`Orden Creada:`, newOrder);
  Swal.fire({
    title: "Order Created Succesfully",
    text: `Order Data: ${newOrder.client} - $${newOrder.total} - ${newOrder.date}`,
    icon: "success",
  });

  ordersList.value?.push(newOrder);
};

const deleteOrder = async (orderId: string) => {
  if (!confirm('Do you want to delete this order?')) {
    return;
  }


  try {
    const response = await fetch(`http://localhost:5001/api/orders/delete/${orderId}`, {
      method: 'DELETE'
    });

    if (!response.ok) {
      throw new Error(`Error ${response.status}`);
    }

    ordersList.value = ordersList.value.filter(order => order.id !== orderId);
    
  } catch (error) {
    console.error("Couldn't delete the order:", error);
    alert("Couldn't delete the order");
  }
};
const viewOrderDetails = (orderId: string) => {
  router.push(`/order/${orderId}`);
};
onMounted(async () => {
  await fetchOrders();
});
</script>

<template>
  <div>
    <form @submit.prevent="createOrder">
      <input
        type="text"
        v-model="formData.client"
        placeholder="Client Name:"
        id="orderClient"
      />
      <input
        type="number"
        placeholder="Total($) of the order"
        id="orderTotal"
        min="0"
        max="1000000"
        step="0.5"
        v-model="formData.total"
      />
      <input type="submit" value="Add Order" />
    </form>
  </div>

  <div v-if="loading">Loading Orders...</div>

  <div v-else-if="error">
    {{ error }}
  </div>

  <div v-else>
    <div>
        <span>Orders Listed: {{ ordersList.length }}</span>
    </div>
    <div v-if="ordersList.length > 0">
      <ul v-for="order in ordersList">
        <li :key="order.id">{{ order.client  }} - ${{ order.total }} - {{ order.date }}
            <button @click="deleteOrder(order.id)">Delete</button>
            <button @click="viewOrderDetails(order.id)">View</button>
        </li>
      </ul>
    </div>
    <div v-else>
        No Orders Found!
    </div>
  </div>
</template>

<style scoped></style>
