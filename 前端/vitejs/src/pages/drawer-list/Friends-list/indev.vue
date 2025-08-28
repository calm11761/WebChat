<template>
  <div>
    <el-card class="card" v-for="item in friendlist" :key="item.id">
      <div class="card-content">
        <div class="toxiang">
          <el-avatar src="https://cube.elemecdn.com/0/88/03b0d39583f48206768a7534e55bcpng.png"/>
        </div>
        <div class="box">
          <div>姓名: {{ item.trueName }}</div>
          <div>账号：{{ item.account }}</div>
          <div>添加时间：{{ item.createdAt.slice(0, 10) }}</div>
        </div>
        <div class="xinxi">
          <el-button plain @click="openChat(item)">发送消息</el-button>
          <el-button type="primary" :icon="Delete" @click="DeleteFriend(item)"/>
        </div>
      </div>
    </el-card>
    
    <div class="Fbottom">
      <el-input v-model="addfriend" type="text" placeholder="请输入你要添加用户的id" style="width: 320px;margin-left: 20px;"> 

      </el-input>
      <el-button type="primary" style="margin-left: 5px;" @click="Dating()">添加</el-button>
    </div>

    <!-- 消息对话框 -->
    <el-dialog v-model="dialogFormVisible" title="发送消息框" width="600">
      <div class="chat-container">
        <div class="chat-messages" ref="chatBox">
          <div
            v-for="(msg, index) in messages"
            :key="index"
            :class="['chat-message', msg.from === 'me' ? 'me' : 'other']"
          >
            <div class="bubble">{{ msg.text }}</div>
          </div>
        </div>

        <div class="chat-input">
          <el-input
            v-model="inputText"
            type="textarea"
            placeholder="请输入消息"
            :rows="3"
          />
          <el-button type="primary" @click="sendMessage">发送</el-button>
        </div>
      </div>
    </el-dialog>
  </div>
</template>

  <script setup>
  import { onMounted, ref,nextTick } from 'vue'
  import { useUserStore } from '../../../stores' //导入pina
  import { FriendsList, SendMessage, ReceiveInformation, DeleteFriends,DatingFriends } from '../../../api'
  import { ElMessage } from 'element-plus'
  import {Delete} from '@element-plus/icons-vue'
const userstor=useUserStore()
const dialogFormVisible = ref(false)
const friendlist = ref([])
const currentFriend = ref(null)        // 当前聊天好友
const messages = ref([])               // 聊天消息
const inputText = ref('')              // 输入框内容
const chatBox = ref(null)              // 聊天容器滚动
const addfriend=ref('')               //接收好友id

  //显示添加好友接口
  const Friends=async()=>{
    try{
       // 确保 userId 存在
    if (!userstor.userId) {
       ElMessage.error(res.message || '请先登入')
      return
    }
      const res =await FriendsList(userstor.userId)
      console.log("好友列表",res)
      if(res.status==true) {
      friendlist.value=res.data
      }
      else {
      console.warn("API返回未成功:", res.data?.message)
      ElMessage.error(res.message || 'API返回未成功')
    }
    }
    catch(err){
      console.log("获取好友列表失败",err)
      ElMessage.error(res.message || '获取好友列表失败')
    }
  }

  //开始的时候就调用该接口
  onMounted(()=>{
    Friends();
  })

// 打开聊天窗口并获取历史消息
const openChat = async (friend) => {
  currentFriend.value = friend
  console.log("当前好友",friend.id)
  dialogFormVisible.value = true
  try {
    const res = await ReceiveInformation(userstor.userId, friend.id)
    console.log("收到信息接口",res.data)
    if (res.status) {
      messages.value = res.data.map(msg => ({
        from: msg.senderId === userstor.userId ? 'me' : 'other',
        text: msg.content
      }))
    } else {
      messages.value = []
      console.warn("未成功获取消息:", res.data?.message)
    }

    await nextTick(() => {
      if (chatBox.value) {
        chatBox.value.scrollTop = chatBox.value.scrollHeight
      }
    })
  } catch (err) {
    console.error("获取消息失败", err)
      ElMessage.error(res.message || '获取消息失败')
    messages.value = []
  }
}

// 发送消息
const sendMessage = async () => {
  const text = inputText.value.trim()
  if (!text || !currentFriend.value) return

  messages.value.push({ from: 'me', text })

  try {
    await SendMessage(userstor.userId, currentFriend.value.id, text)
    console.log("消息发送成功")
  } catch (err) {
    console.error("消息发送失败", err)
  }

  inputText.value = ''
  await nextTick(() => {
    if (chatBox.value) {
      chatBox.value.scrollTop = chatBox.value.scrollHeight
    }
  })
}
//删除好友
const  DeleteFriend=async(item)=>{
  try{
   const res= await DeleteFriends(userstor.userId,item.id)
    if(res.status==true){
      ElMessage.success(res.message)
      friendlist.value=friendlist.value.filter(x=>x.id!==item.id)
    }
    else{
      ElMessage.error(res.message)
    }
  }
  catch(err){
  ElMessage.error(err.message || '删除失败')
  }
}

//添加好友
const Dating = async () => {
  try {
    const res = await DatingFriends(userstor.userId, Number(addfriend.value));
    console.log("添加好友", res);
    if (res.status === true) {
      ElMessage.success(res.message);
    } else {
      ElMessage.error(res.message);
    }
  } catch (err) {
    console.error("添加好友异常", err);
    ElMessage.error(err.response?.data?.message || err.message || "添加失败");
  }
}


</script>

  <style lang="scss" scoped>
  .card {
    width: 400px;
    height: 100px;
    margin: 10px;
    cursor: pointer;
  
    /* 关键：穿透 el-card 的内层样式 */
    :deep(.el-card__body) {
      padding: 0; /* 可选：移除默认内边距 */
      height: 100%;
      display: flex; /* 启用 flex 布局 */
    }
  
    .card-content {
      display: flex; /* 确保内部容器是 flex */
      align-items: center; /* 垂直居中 */
      width: 100%;
      padding: 10px; /* 可选：添加内边距 */
    }
  
    .toxiang {
      //background: firebrick;
      margin-right: 10px; /* 头像和盒子之间的间距 */
    }
  
    .box {
      //background: forestgreen;
      height: 60px;
      flex: 1; /* 自动填充剩余空间 */
    
    }
    .xinxi{
        margin-top: 40px;
        span{
            padding-right: 5px;
        }
    }
  }
  //弹出框样式
.dialog-footer{
  display: flex;
  justify-content:center;
}
.chat-container {
  display: flex;
  flex-direction: column;
  height: 400px;
}

.chat-messages {
  flex: 1;
  overflow-y: auto;
  padding: 10px;
  background-color: #f5f5f5;
  margin-bottom: 10px;
}

.chat-message {
  display: flex;
  margin-bottom: 10px;
}

.chat-message.me {
  justify-content: flex-end;
}

.chat-message.other {
  justify-content: flex-start;
}

.bubble {
  max-width: 60%;
  padding: 10px;
  border-radius: 10px;
  background-color: #409eff;
  color: white;
  word-break: break-word;
}

.chat-message.other .bubble {
  background-color: #e5e5ea;
  color: black;
}

.chat-input {
  display: flex;
  gap: 10px;
}
.Fbottom {
  position: fixed;
  bottom: 0;
  background-color: #fff; /* 可选：避免透明 */
  padding: 10px 0;        /* 可选：增加内边距 */
  z-index: 10;            /* z-index 设高一些以避免被遮挡 */
  box-shadow: 0 -2px 8px rgba(0, 0, 0, 0.1); /* 可选：提升视觉层次 */
}

  </style>