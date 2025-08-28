<template>
     <div class="container" >
      <!-- 顶部全局组件 -->
       <TopNavigation v-if="show" transition="fade"></TopNavigation>

       <!-- 展示路由组件 -->
       <router-view></router-view>  

       <!-- 底部全局组件 -->
       <BottomNavigation v-if="show" transition="fade"></BottomNavigation>
</div>  
</template>

<script setup>
   import { computed } from 'vue';
import { useRoute }  from 'vue-router';
   const route=useRoute();
   const show=computed(()=>{
      // 只有登入页不展示导航其他的都显示
      return route.path!=="/" 
   })
</script>

<style lang="scss" scoped>
.container{
      display: flex;
      flex-direction: column;
      align-items: center;
      
   }
</style>
