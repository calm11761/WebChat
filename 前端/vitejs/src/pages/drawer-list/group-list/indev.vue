<template>
  <div>
    <el-card class="card" v-for="item in groupList" :key="item.id">
      <div class="card-content">
        <div class="box">
          <div>房间号: {{ item.roomId }}</div>
          <div>房间名称：{{ item.name }}</div>
          <div>加入时间：{{ item.joinedAt?.slice(0, 10) }}</div>
        </div>
        <div class="right">
          <el-button @click="openGroupChat(item)">进入群聊</el-button>
          <el-button type="primary" :icon="Delete" @click="DeleteGroup(item)" />
        </div>
      </div>
    </el-card>

    <!-- 群聊对话框 -->
    <el-dialog v-model="chatVisible" title="群聊" width="70%">
      <div class="chat-container">
        <div class="chat-header">
          <h3>{{ currentGroup?.name }} ({{ currentGroup?.roomId }})</h3>
        </div>

        <div class="chat-messages" ref="messagesBox">
          <div
            v-for="(msg, index) in messages"
            :key="index"
            :class="['message', msg.id === userstor.userId ? 'sent' : 'received']"
          >
            <div class="message-content">
              <div class="message-sender" v-if="msg.id !== userstor.userId">
               id: {{ getMemberName(msg.id) }}
              </div>
              <div class="message-text">{{ msg.trueName }}</div>
              <div class="message-text">{{ msg.content }}</div>
              <div class="message-time">{{ formatTime(msg.createdAt) }}</div>
            </div>
          </div>
        </div>

        <div class="chat-input">
          <el-input
            v-model="newMessage"
            type="textarea"
            :rows="3"
            placeholder="输入消息..."
            @keyup.enter="sendGroupMessage"
          />
          <el-button type="primary" @click="sendGroupMessage">发送</el-button>
        </div>
      </div>
    </el-dialog>
  </div>
</template>
  
<script setup scoped>
import { useUserStore } from '../../../stores';
import {
  Joinedgroupchat,
  releaseRoom,
  ReceiverGroup,
  SendMessage,
} from '../../../api';
import { ref, onMounted, nextTick } from 'vue';
import { Delete } from '@element-plus/icons-vue';
import { ElMessage } from 'element-plus';

const userstor = useUserStore();
const groupList = ref([]);
const chatVisible = ref(false);
const currentGroup = ref(null);
const messages = ref([]);
const newMessage = ref('');
const messagesBox = ref(null);

onMounted(() => {
  showChat();
});

const showChat = async () => {
  try {
    if (!userstor.userId) {
      console.log('请登入后再查看');
      return;
    }
    const res = await Joinedgroupchat(userstor.userId);
    console.log('群聊列表：', res);
    if (res.status === true) {
      groupList.value = res.data;
    } else {
      console.warn('api返回失败', res.data?.message);
    }
  } catch (err) {
    ElMessage.error(err.message);
  }
};

const DeleteGroup = async (item) => {
  try {
    const res = await releaseRoom(userstor.userId, item.roomId);
    if (res.status === true) {
      ElMessage.success(res.message);
      groupList.value = groupList.value.filter(
        (group) => group.roomId !== item.roomId
      );
    } else {
      ElMessage.warning(res.message);
    }
  } catch (err) {
    ElMessage.error(err.message);
  }
};

const openGroupChat = async (group) => {
  currentGroup.value = group;
  chatVisible.value = true;
  await loadGroupMessages();
};

const loadGroupMessages = async () => {
  try {
    const res = await ReceiverGroup(currentGroup.value.roomId);
    if (res.status) {
      messages.value = res.data;
      scrollToBottom();
    } else {
      ElMessage.warning(res.message || '加载消息接口返回失败');
    }
  } catch (err) {
    ElMessage.error('加载消息失败');
  }
};

const sendGroupMessage = async () => {
  if (!newMessage.value.trim()) return;
  const messageToSend = newMessage.value;
  try {
    await SendMessage(userstor.userId, currentGroup.value.roomId, messageToSend);
    newMessage.value = '';
    messages.value.push({
      id: userstor.userId, // 与 msg.id 判断一致
      trueName: userstor.username,
      content: messageToSend,
      createdAt: new Date().toISOString(),
    });
    scrollToBottom();
  } catch (err) {
    ElMessage.error(err.message);
  }
};

const formatTime = (timeStr) => {
  return new Date(timeStr).toLocaleString();
};

const getMemberName = (id) => {
  return id;
};

const scrollToBottom = () => {
  nextTick(() => {
    const el = messagesBox.value;
    if (el && el.scrollHeight !== undefined) {
      el.scrollTop = el.scrollHeight;
    }
  });
};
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
  }
  //对话框样式
  .chat-container {
  display: flex;
  flex-direction: column;
  height: 60vh;
}

.chat-messages {
  flex: 1;
  overflow-y: auto;
  padding: 10px;
  border: 1px solid #eee;
  margin-bottom: 10px;
}

.message {
  margin-bottom: 15px;
  display: flex;
}

.message.sent {
  justify-content: flex-end;
}

.message.received {
  justify-content: flex-start;
}

.message-content {
  max-width: 70%;
  padding: 8px 12px;
  border-radius: 4px;
}

.sent .message-content {
  background-color: #e1f3fb;
}

.received .message-content {
  background-color: #f1f0f0;
}

.message-sender {
  font-size: 12px;
  color: #666;
  margin-bottom: 4px;
}

.message-time {
  font-size: 10px;
  color: #999;
  text-align: right;
  margin-top: 4px;
}

.chat-input {
  display: flex;
  gap: 10px;
}
  </style>