<template>
<div class="conten"> 
    <div class="left">
        <div class="opseletc" v-if="userStore.userName">
        欢迎您：{{ userStore.userName }}    
        </div>
        <div class="opseletc" v-else>
            你现在还没有登入
        </div>
        <div class="opseletc" style="margin-left: 16px;color:aquamarine;" @click="toUser" >
          用户管理
        </div>
    </div>
    <div class="right">
        <el-button type="primary" style="margin-left: 16px" @click="drawer = true">
            好友
        </el-button>
        <el-drawer v-model="drawer" title="I am the title" :with-header="false">
        <span>你的好友好友列表</span>
        
        <firendlist></firendlist>
        </el-drawer>

        <el-button type="primary" style="margin-left: 16px" @click="drawers = true">
            群聊
        </el-button>
        <el-drawer v-model="drawers" title="群聊" :with-header="false">
        <span>加入的群聊列表</span>
        <Grouplist></Grouplist>
        </el-drawer>

        <el-button type="primary" style="margin-left: 16px" @click="text = true">
            创建群聊
        </el-button>
        <el-Dialog v-model="text" title="创建群聊" :with-header="false">
    <el-form :model="createForm">
          <el-form-item label="群聊名称">
            <el-input v-model="createForm.roomname" placeholder="请输入群聊名称" />
          </el-form-item>
        </el-form>
        <template #footer>
          <span class="dialog-footer">
            <el-button @click="text = false">取消</el-button>
            <el-button type="primary" @click="handleCreateRoom">确认</el-button>
          </span>
          </template>
        </el-Dialog>
        </div>
        
         <div class="opseletc" @click="logout">退出</div>
    </div>
</template>

<script  setup>
import { ref } from 'vue'
import { useUserStore } from '../../stores'
import router from '../../router'
import { ElMessage } from 'element-plus'
import firendlist from '../../pages/drawer-list/Friends-list/indev.vue'
import Grouplist from '../../pages/drawer-list/group-list/indev.vue'
import { CreateRoom } from '../../api'
const drawer = ref(false)
const drawers = ref(false)
const text = ref(false)
const userStore=useUserStore()

const logout=()=>{
    router.push("/")
}
const toUser=()=>{
  router.push("/User");
}

const show=()=>{
    if(!userStore.userName){

    }
}

// 创建群聊表单数据
const createForm = ref({
  roomname: ''
})

// 创建群聊函数
const handleCreateRoom = async () => {
  if (!createForm.value.roomname.trim()) {
    ElMessage.warning('群聊名称不能为空')
    return
  }
  try {
    const res = await CreateRoom(createForm.value.roomname, userStore.userId)
    if (res.status === true) {
      ElMessage.success('群聊创建成功')
      text.value = false
      createForm.value.roomname = '' // 清空输入
    } else {
      ElMessage.warning(res.message || '创建失败')
    }
  } catch (err) {
    ElMessage.error('创建群聊接口请求失败')
  }
}


</script>

<style lang=scss scoped> 
    .conten{
       position: fixed; 
       z-index: 999;
       height: 60px;
       display: flex;
       background-color:#ebedf0;
       justify-content: space-between;
      
      
       .left{
        display: flex;
        align-items: center; // 垂直居中
        margin-left: 80px;
        //background-color: blue;
        width: 900px;
       }
       .right{
        display: flex;
        width: 600px;
        justify-content: space-around; // 修复这里
        align-items: center; // 垂直居中
        //background-color: red;
       }
    }
    .opseletc{
        cursor: pointer; /* 鼠标悬停时变成点击手型 */
    }
    
    
</style>