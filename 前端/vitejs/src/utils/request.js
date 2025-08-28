import axios from "axios";
import { ElMessage } from "element-plus";
import { useUserStore } from "@/stores/index.js"; // ✅ 引入 Pinia 用户仓库
import router from "../router";

// 创建 axios 实例
const request = axios.create({
 baseURL: '/api',  // 统一的基础路径，所有请求都会加上这个前缀
  timeout: 5000,  // 请求超时设置
  withCredentials: true // 让浏览器请求时自动携带 Cookie（包括 .NET Core 的 ASP.NET_SessionId），让 Session 成功绑定。
});

// 请求拦截器
request.interceptors.request.use((config) => {
  const userStore = useUserStore();
    // ✅ 如果 pinia 里有 token，则加到请求头
  if (userStore.token) {
    config.headers['Authorization'] = `Bearer ${userStore.token}`;
  }
  // 请求头中添加公共参数
  config.headers['Cache-Control'] = 'no-cache';  // 禁止缓存
  config.headers['Pragma'] = 'no-cache';  // HTTP/1.0 兼容
  return config;
}, (error) => {
  return Promise.reject(error);
});

// 响应拦截器
request.interceptors.response.use(
  (response) => {
    return response.data;  // 简化返回数据，直接返回数据内容
  },
  (error) => {
    let status = error.response?.status;
    switch (status) {
      case 404:
        ElMessage({ type: 'error', message: '请求失败路径出现问题' });
        break;
      case 500:
      case 501:
      case 502:
      case 503:
      case 504:
        ElMessage({ type: 'error', message: '服务器挂了' });
        break;
      case 401:
        ElMessage({ type: 'error', message: '登录已过期，请重新登录' });
         // ✅ 清空 Pinia 里的 token 和用户信息
        const userStore = useUserStore();
        userStore.$reset();
           // ✅ 跳转到登录页
        router.push('/');
        break;
      default:
        ElMessage({ type: 'error', message: '请求失败' });
    }
    return Promise.reject(new Error(error.message));
  }
);

export default request;
