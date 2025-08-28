<template>
  
  <div class="conten">
    <el-carousel :interval="4000" type="card" height="200px">
    <el-carousel-item v-for="item in images" :key="item">
      <!-- <h3 text="2xl" justify="center">{{ item }}</h3> -->
       <img :src="item" alt="轮播图" class="carousel-image">
    </el-carousel-item>
  </el-carousel>
  <div class="box">
    <div class="left">希望大家好友发言，禁止传播不良消息</div>
    <div class="right">  
      <el-card v-for="(item) in roomList" :key="item.id" style="width:230px; height: 200px; cursor: pointer; margin:10px ;"  
      @click="showDialog(item)">
  <template #header>{{ item.name }}</template>
  <div>房间号：{{ item.roomId}}</div>
  <div>房间名：{{ item.name }}</div>
  <div>创建人：{{ item.trueName }}</div>
  <div>创建时间：{{ item.createdAt.slice(0, 10) }}</div> <!-- 只显示日期 -->
</el-card>

  <el-dialog
    v-model="dialogVisible"
    :title="`加入 ${selectedRoom?.name || ''}`"
    width="500"
    :before-close="handleClose"
  >
    <span>你是否要加入该群？</span>
    <template #footer>
      <div class="dialog-footer">
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="joinRoom">
          确认
        </el-button>
      </div>
    </template>
  </el-dialog>


</div>
  </div>
     
  </div>
  
</template>

<script setup>
import {ref, onMounted } from 'vue';
import { GetAllGrop, JoinRoom } from '../../api';
import { useUserStore } from '../../stores';
import { ElMessage } from 'element-plus'
const userStore=useUserStore();

  const images=[
    '../src/assets/image/huawei.jpg',
    '../src/assets/image/wucat.jpg',
    '../src/assets/image/油画.jpg'
  ]
const selectedRoom = ref(null) // 存储当前选中的房间

//这里就将当前循环的 item（房间对象）作为参数传入
const showDialog = (room) => {
  selectedRoom.value = room//保存了当前房间数据
  dialogVisible.value = true//控制对话框显示
  // joinRoom();
}

const joinRoom = async() => {
  if (!selectedRoom.value) return
  console.log('加入房间:', selectedRoom.value)
  // 这里调用加入房间的API
   try{
    const userid=userStore.userId //登入用户的id
    const roomId = selectedRoom.value.roomId // 房间id字段
     if(!userid){
       ElMessage({
    showClose: true,
    message: '请先登入',
    type: 'warning',
    })
    dialogVisible.value = false//控制对话框隐藏
      return
     }
      const res=await JoinRoom(userid,roomId)
      console.log("加入房间：",res)
      if (res.status==true) { // 根据你的API返回结构调整
      // 可以添加成功提示
      ElMessage.success(res.message)
    } else {
      ElMessage.error(res.message || '加入失败')
    }
     
   }
   catch (err) {
    console.error('加入房间失败:', err)
    //ElMessage.error('加入房间失败:', err)
     ElMessage({
    showClose: true,
    message: '加入房间失败',
    type: 'warning',
  })
  }
  dialogVisible.value = false//控制对话框隐藏
}
const dialogVisible = ref(false)



onMounted(() => {
    fetchRooms()
});

//存储全部房间信息
  const roomList = ref([])


  //调用展示全部房间api
const fetchRooms = async () => {
  try {
    const res = await GetAllGrop()
    console.log(res)
    if (res.data) {
      roomList.value = res.data // 根据你的 WebResponseContent 结构调整字段
    }
  } catch (err) {
    console.error('获取房间失败:', err)
  }
}
</script>

<style lang="scss" scoped>
  .conten{
    width: 1300px;
     height: 1200px;
    margin-top:60px ;
    // background-color: lawngreen;
  }
  .carousel-image {
  width: 100%;
  height: 100%;
  object-fit: cover; /* 或 contain */
  border-radius: 8px;
}
   .el-carousel__item h3 {
  color: #475669;
  opacity: 0.75;
  line-height: 200px;
  margin: 0;
  text-align: center;
}

 .el-carousel__item:nth-child(2n) {
  background-color: #99a9bf;
}

 .el-carousel__item:nth-child(2n + 1) {
  background-color: #d3dce6;
}
  .box{
  margin-top: 30px;
  display: flex;
  justify-content: space-between;
  }
  .left{
  margin-top: 10px;
  padding: 5px;
  align-items: center;
  background-color: #475669;
  width: 120px;
  height: 90px;
  } 
  .right{
  // margin-top: 10px;
  width: 1200px;
  height: 300px;
  display: flex;
  flex-wrap:wrap ;//运行换行
  justify-content: space-around;
  // background-color: lightcoral;
  padding: 5px;
  }
</style>