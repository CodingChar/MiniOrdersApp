<script setup lang="ts">
    import {onMounted, ref} from "vue"
    import type {Order} from "../models/Order"
   
   
    const OrdersList = ref<Order[]>();


    const loading = ref(false);
    
    
    console.log(OrdersList);

    const fetchOrders = async () => {
        
    }

    onMounted(async () => {
        

    
    })
</script>

<template>
    <div>
        <form action="">

            <input type="text" placeholder="Client Name:" id="orderClient"/>
            <input type="number" placeholder="Total($) of the order" id="orderTotal">

            <input type="submit" value="Add Order">
        </form>
    </div>
</template>

<style scoped>

</style>
