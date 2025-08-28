// utils/chat-signalr.js
import * as signalR from "@microsoft/signalr";
import { useUserStore } from "../stores";

let connection = null;

/**
 * 初始化 SignalR 连接
 * @param {Function} onMessageReceived - 接收到消息的回调函数
 */
export function initChatConnection(onMessageReceived) {
  const store = useUserStore();
  const userId = store.userId;

  if (!userId) {
    console.warn("⚠️ 用户未登录或 userId 未设置，无法初始化 SignalR");
    return;
  }

  connection = new signalR.HubConnectionBuilder()
    .withUrl(`https://localhost:7094/chatHub?userId=${userId}`, {
      accessTokenFactory: () => store.token,
      withCredentials: true,
    })
    .withAutomaticReconnect()
    .build();

  // 监听服务器发送的消息
  connection.on("ReceiveMessage", (fromUserId, message) => {
    console.log("📩 SignalR 收到消息:", fromUserId, message);
    if (typeof onMessageReceived === "function") {
      onMessageReceived(fromUserId, message);
    }
  });

  // 启动连接
  connection
    .start()
    .then(() => {
      console.log("✅ SignalR 连接成功");
    })
    .catch((err) => {
      console.error("❌ SignalR 连接失败:", err.toString());
    });
}

/**
 * 发送消息到指定用户
 * @param {string} toUserId - 接收方用户 ID
 * @param {string} message - 消息内容
 */
export function sendMessage(toUserId, message) {
  if (!connection) {
    console.warn("SignalR 尚未连接，无法发送消息");
    return;
  }

  connection
    .invoke("SendMessageToUser", toUserId, message)
    .then(() => {
      console.log("📤 消息已发送:", toUserId, message);
    })
    .catch((err) => {
      console.error("❌ 发送消息失败:", err.toString());
    });
}
