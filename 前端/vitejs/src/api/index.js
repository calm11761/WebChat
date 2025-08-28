import request from "../utils/request";
import axios from 'axios';

// 把 enum 改为普通对象（适合大型项目）
const API = {
  //登入接口
  Login_URL: '/User/Login',
  //接收信息接口
  RecevieMessage_URL:"/Messges/ReceiveInformation",
  //展示全部群聊
  GetAllGrop_URL:"/ChatRoomMembers/GetAllRooms",
  //展示用户添加的好友
  FriendsList_URL: "/Friendship/FriendsList",
  //展示用户加入的群聊
  Joinedgroupchat:"/ChatRoomMembers/Joinedgroupchat",
  //发送消息(不管是用户还是群聊都是使用这一个)
  SendMessage_URL:"/Messges/SaveMessage",
  //加入群聊
  JoinRoom:"/ChatRoomMembers/joinRoom",
  //接收用户信息
  ReceiveInformation_URL:"/Messges/ReceiveInformation",
  //退出群聊
  releaseRoom_URL:"/ChatRoomMembers/releaseRoom",
  //删除好友
  DeleteFriends_URL:"/Friendship/DeleteFriends",
  //接收群聊消息
  ReceiverGroup_URL:"/Messges/ReceiverGroup",
  //创建群聊
  CreateRoom_URL:"/ChatRoomMembers/CreateRoom",
  //添加好友
  DatingFriends_URL:"/Friendship/DatingFriends"
};


// 不能加类型注解了
export const Login = (passWord, userName, inputCaptcha) => {
  return request.post(API.Login_URL, {
    request: {
      userName,
      passWord
    },
    inputCaptcha
  });
};

export const GetAllGrop=()=>request.post(`${API.GetAllGrop_URL}`);

export const FriendsList = (userid) => request.post(`${API.FriendsList_URL}?userid=${userid}`)

export const Joinedgroupchat=(userid)=>request.post(`${API.Joinedgroupchat}?userid=${userid}`)//?后面的userid要和swaager中的参数一致

export const SendMessage = (fromUserID, toUserID, message) => {
  return request.post(API.SendMessage_URL, {
    fromUserID: fromUserID,
    toUserID: String(toUserID),//保持和后端字段以及类型一致
    message: message
  });
};

export const JoinRoom=(userid,rooid)=>request.post(`${API.JoinRoom}?userid=${userid}&rooid=${rooid}`);

export const ReceiveInformation = (userid, receiveid) => 
  request.post(`${API.ReceiveInformation_URL}?Userid=${userid}&Receiveid=${receiveid}`)

export const releaseRoom=(userid,roomid)=>request.post(`${API.releaseRoom_URL}?Userid=${userid}&roomid=${roomid}`)

export const DeleteFriends=(userid,friendid)=>request.post(`${API.DeleteFriends_URL}?userid=${userid}&friendid=${friendid}`)

export const ReceiverGroup=(roomid)=>request.post(`${API.ReceiverGroup_URL}?roomid=${roomid}`)

export const CreateRoom=(roomname,OwnerId)=>request.post(`${API.CreateRoom_URL}?roomname=${roomname}&OwnerId=${OwnerId}`)

export const DatingFriends=(userId,friendId)=>{
  return request.post(API.DatingFriends_URL,{
     userId: userId,
    friendId: friendId,
    remark: '',
    createdAt: new Date().toISOString()
  })
}

//获取用户的信息
export const GetUserData=(data)=>request.post("/User/PageData",data)

//添加用户接口
export const AddUserInfo=(data)=>request.post("/User/AddUser",data)

//删除用户接口
export const DelUserData=(id)=>request.post(`/User/DelUserData?id=${id}`)

export const UpUserData=(data)=>request.post('/User/UpUserData',data)

//批量删除用户
export const DelUserLIst=(data)=>request.post('/User/DelUserLIst',data)

//查看全部角色
export const GetRole=()=>request.post('/Role/GetRole') 

//添加角色
export const AddRole=(data)=>request.post('/Role/AddRole',data)

//更新角色
export const UpRole=(data)=>request.post(`/Role/UpRole`,data)

//删除角色
export const DelRole=(data)=>request.post(`/Role/DelRole`,data)

//下面这种写法 （小项目的写法）
export const GetPageData = (data) => request.post(`User/Login`, data)


