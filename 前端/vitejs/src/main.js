import { createApp } from 'vue'
//导入自己的默认样式
import '../../vitejs/src/style/reset.scss'

import App from './App.vue'
//引入路由
import router from './router'
//引入 ElementPlus 及国际化
import ElementPlus from 'element-plus'
import 'element-plus/dist/index.css'
import zhCn from 'element-plus/es/locale/lang/zh-cn'

// 引用 Pinia
import { createPinia } from 'pinia'
// Pinia 持久化插件
import piniaPluginPersistedstate from 'pinia-plugin-persistedstate'

// 导入全局组件
import BottomNavigation from './components/public/BottomNavigation.vue'
import TopNavigation from './components/public/TopNavigation.vue'

const app = createApp(App)

// 注册全局组件
app.component('BottomNavigation', BottomNavigation)
app.component('TopNavigation', TopNavigation)

// 正确创建并注册 pinia 实例
const pinia = createPinia()
pinia.use(piniaPluginPersistedstate) // 注册持久化插件
app.use(pinia)

// 使用路由
app.use(router)

// 使用 ElementPlus + 国际化
app.use(ElementPlus, {
  locale: zhCn
})

// 挂载应用
app.mount('#app')
