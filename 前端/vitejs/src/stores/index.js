//这个是仓库pinia位置
import { defineStore } from 'pinia';

export const useUserStore = defineStore('user', {
  state: () => ({
    token: '',//默认状态为空
    userName: '',
    userId:'',
  }),
  actions: {
    // 设置接收用户信息
    setUserInfo(token, userName,userId) {
      //this是当前的store
      this.token = token;//等于号右边是接收的值
      this.userName = userName;
      this.userId =userId;
    },

  },
    // ✅ 开启持久化  这个的作用：会被保存到 localStorage
//页面刷新后仍然保留这些信息，不会丢失
  persist: {
    enabled: true,
    strategies: [
      {
        storage: localStorage, // 也可以换成 sessionStorage
        paths: ['token', 'userName', 'userId'] // 指定要保存的字段
      }
    ]
  }
});
