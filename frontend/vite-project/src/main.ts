import { createApp } from 'vue'
import './style.css'
import App from './App.vue'
import VueSweetalert2 from 'vue-sweetalert2';
import "sweetalert2/dist/sweetalert2.min.css"

import { createRouter, createWebHistory } from 'vue-router'
import OrderList from './components/OrderManager.vue'
import OrderDetail from './components/OrderDetail.vue'


// Crear el router
const router = createRouter({
  history: createWebHistory(),
  routes: [
    {
      path: '/',
      name: 'OrderList',
      component: OrderList
    },
    {
      path: '/order/:id',
      name: 'OrderDetails', 
      component: OrderDetail
    }
  ]
})

const app = createApp(App)
app.use(router)
app.use(VueSweetalert2);
app.mount('#app')
