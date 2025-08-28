<template>
  <div class="p-4">
       <div style="margin-top: 80px; margin-bottom: 10px;">
      <el-button type="primary"   :plain="activeTab!==1" @click="activeTab = 1">用户信息</el-button>
      <el-button type="primary"  :plain="activeTab!==2" @click="activeTab = 2">角色信息</el-button>
   </div >
    <!-- 搜索栏 -->
    <el-form :inline="true" :model="searchForm" class="mb-4" label-width="80px">
      <el-form-item label="关键词">
        <el-input v-model="searchForm.searchKeyword" placeholder="请输入关键词" clearable />
      </el-form-item>
      <el-form-item label="状态">
        <el-select v-model="searchForm.status" placeholder="请选择" clearable>
          <el-option label="全部" :value="null" />
          <el-option label="启用" :value="1" />
          <el-option label="禁用" :value="0" />
        </el-select>
      </el-form-item>
      <el-form-item label="时间范围">
        <el-date-picker
          v-model="searchForm.dateRange"
          type="daterange"
          range-separator="至"
          start-placeholder="开始日期"
          end-placeholder="结束日期"
          format="YYYY-MM-DD"
          value-format="YYYY-MM-DD"
        />
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="loadData">查询</el-button>
        <el-button @click="resetSearch">重置</el-button>
        <el-button type="primary" @click="openAddDialog">添加</el-button>
        <el-button type="danger" @click="Dellist">批量删除</el-button>
        <el-button type="success" @click="exportExcel">导出</el-button>
      </el-form-item>
    </el-form>

      <!-- 用户信息内容 -->
       <!-- 如果activeTab==1就显示该页面 -->
    <div v-if="activeTab === 1"> 
           <!-- 表格 -->
     <!--selection-change el-table 的选中事件，当用户勾选/取消勾选行时触发 -->
     <!-- sort-change :排序事件 -->
    <el-table
      ref="multipleTableRef"  
      :data="tableData"
      v-loading="loading"
      height="500px"
      border
      @sort-change="handleSortChange"
      @selection-change="handleSelectionChange"  
      style="width: 100%"
    >
      <!-- 多选框 -->
      <el-table-column type="selection" width="55" align="center"/>
      <el-table-column prop="account" label="账号" sortable="custom" align="center" />
      <el-table-column prop="password" label="密码" align="center" />
      <el-table-column prop="name" label="用户类型"  align="center"/>
      <el-table-column prop="roleid" label="角色" align="center">
  <template #default="scope">
    {{ getRoleName(scope.row.roleid) }}
  </template>
</el-table-column>
      <el-table-column label="是否启用" align="center">
        <template #default="scope">
          <el-switch v-model="scope.row.isEnabled" @change="onSwitchChange(scope.row)"/>
        </template>
      </el-table-column>
      <el-table-column prop="trueName" label="真实姓名" sortable="custom" align="center"/>
      <el-table-column label="操作" sortable="custom" v-slot="scope" align="center">
        <el-button class="btn" @click="editRow(scope.row)">编辑</el-button>
        <el-button class="btn" @click="del(scope.row)">删除</el-button>
      </el-table-column>
    </el-table>
        <!-- 分页 -->
    <div style="text-align: right; margin-top: 16px;">
      <div style="display: inline-block;">
        <el-pagination
          v-model:current-page="pageIndex"
          v-model:page-size="pageSize"
          :total="total"
          @current-change="loadData"
          @size-change="loadData"
          background
          layout="total, sizes, prev, pager, next, jumper"
          :page-sizes="[5, 10, 20, 50, 100]"
        />
      </div>
    </div>

    <!-- 统一用户对话框 -->
    <el-dialog
      v-model="dialogVisible"
      :title="isEditMode ? '修改用户信息' : '添加用户'"
      width="800"
      :before-close="handleClose"
    >
      <el-form>
        <el-row :gutter="20">
          <el-col :span="8">
            <el-form-item label="账号"  class="account-item">
              <el-input v-model="formData.account"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="密码">
              <el-input v-model="formData.password"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="真实姓名">
              <el-input v-model="formData.trueName"></el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="20">
          <el-col :span="8">
            <el-form-item label="用户类型">
              <el-select placeholder="请选择类型" v-model="formData.userType" @change="handleTypeChange">
                <el-option label="管理员" :value="1"></el-option>
                <el-option label="用户" :value="2"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="角色类型">
             <el-select placeholder="请选择角色" v-model="formData.roleid" clearable>
              <!-- 下面三个参数分别为：唯一标识，显示的文字，指定绑定的值 -->
          <el-option
            v-for="item in roleOptions"
            :key="item.value" 
            :label="item.label"
            :value="item.value"
          />
       </el-select>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
      <template #footer>
        <div class="dialog-footer" align="center">
          <el-button @click="dialogVisible = false">取消</el-button>
          <el-button type="primary" @click="isEditMode ? submitUpdate() : submitAdd()">
            {{ isEditMode ? '确认修改' : '确认' }}
          </el-button>
        </div>
      </template>
    </el-dialog>
  </div>

  <!-- 角色 -->
   <div v-if="activeTab === 2">
      <el-table
        ref="roleTableRef"
        :data="roleData"
        v-loading="loading"
        height="500px"
        border
        @selection-change="handleSelectionChange"
        style="width: 100%">
      <el-table-column type="selection" width="55" align="center"/>
      <el-table-column prop="roleId" label="角色ID" sortable="custom" align="center"/>
      <el-table-column prop="roleName" label="角色名称" sortable="custom" align="center"/>
      <!--  <el-table-column> 中，formatter 是一个属性，用于自定义单元格内容的显示格式 -->
      <el-table-column :formatter="formatDate" prop="creadDate" label="创建时间" sortable="custom" align="center"/>
      <el-table-column label="操作" sortable="custom" v-slot="scope" align="center">
        <el-button class="btn" @click="editRole(scope.row)">编辑</el-button>
        <el-button class="btn" @click="Dellist">删除</el-button> 
      </el-table-column>
      </el-table>
      
      <!-- 角色对话框 -->
      <el-dialog
      v-model="Roledialog"
      :title="isRole ? '修改角色信息' : '添加角色'"
      width="400"
      :before-close="handleClose"
    >
      <el-form>
          <el-col>
            <el-form-item label="角色名称"  class="account-item">
              <el-input v-model="formRoleData.roleName"></el-input>
            </el-form-item>
          </el-col>
      </el-form>
      <template #footer>
        <div class="dialog-footer" align="center">
          <el-button @click="Roledialog = false">取消</el-button>
          <el-button type="primary" @click="isRole ? upRole1() : AddRole1()">
            {{ isRole ? '确认修改' : '确认添加' }}
          </el-button>
        </div>
      </template>
    </el-dialog>
   </div>

 


  </div>
</template>

<script setup>
import { ref, onMounted, reactive } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { GetUserData, AddUserInfo, DelUserData, UpUserData ,DelUserLIst,GetRole
  , AddRole, DelRole, UpRole } from '../../../api'

import axios from 'axios'


//控制不同按钮对应不同页面内容
//控制当前显示的tab
const activeTab = ref(1);


// 分页相关
const pageIndex = ref(1)
const pageSize = ref(10)
const total = ref(0)
const tableData = ref([]) //存储用户信息
const loading = ref(false)
const sortField = ref('')
const sortOrder = ref('')

const roleData = ref([]) //存储角色信息

// 对话框控制
const dialogVisible = ref(false)
const isEditMode = ref(false) //控制对话是编辑还是添加
const Roledialog = ref(false) //角色对话框
const isRole = ref(false) //控制角色对话框是编辑还是添加

//处理时间格式
const formatDate = (row, column, cellValue) => {
  if (!cellValue) return "-"; // 处理空值
  const date = new Date(cellValue);
  return date.toLocaleString('zh-CN', { 
    year: 'numeric', 
    month: '2-digit', 
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit',
    second: '2-digit',
    hour12: false // 24小时制
  });
};

//角色对话框

// 搜索表单
const searchForm = ref({
  searchKeyword: '',
  status: null,
  dateRange: []
})

// 统一用户表单（对话框的）数据
const formData = reactive({
  id: 0,
  account: '',
  roleid:1,
  password: '',
  trueName: '',
  userType: '',
  name: ''
})

//角色表单数据
const formRoleData= reactive({
  roleId: 0,
  roleName: ''
})  

// 打开添加对话框
const openAddDialog = () => {
  if(activeTab.value === 1) {
    isEditMode.value = false
    clearForm()
    dialogVisible.value = true
  }
  else if(activeTab.value === 2) {
    isRole.value = false
    Roledialog.value=true
  }
}

//下拉框
const roleOptions = ref([]); // 存储角色选项
// roleId是角色表字段，roleid是用户表字段
// 根据roleId获取角色名称（显示在表单中）
const getRoleName = (roleId) => {
  const role = roleOptions.value.find(item => item.value === roleId);
  return role ? role.label : '未知角色';
};
// 获取角色数据
const fetchRoles = async () => {
  try {
    const res = await GetRole();
    console.log('获取角色列表:', res);
    if (res.status && res.data) {
      roleData.value = res.data; // 存储角色信息
      //将查询到的数据，指定字段放到roleOptions数组中
      roleOptions.value = res.data.map(item => ({
        value: item.roleId,
        label: item.roleName
      }));
    }
  } catch (error) {
    console.error('获取角色列表失败:', error);
  }
};


// 编辑行
const editRow = (row) => {
    // 1. 设置当前为编辑模式
  isEditMode.value = true
    // 2. 将当前行的数据复制到表单数据对象中
    //Object.assign() 是 JavaScript 中的一个方法，用于将一个或多个源对象
    // （source objects）的所有可枚举属性复制到目标对象（target object）。它会返回修改后的目标对象。
  Object.assign(formData, { //  //第一个参数 formData：目标对象，属性将被复制到这个对象
    id: row.id,
    account: row.account,
    password: row.password, //  //第二个参数 {...}：源对象，提供要复制的属性
    trueName: row.trueName,
    roleid:row.roleid, //这里会自动匹配select的value
    userType: row.name === '管理员' ? 1 : 2,
    name: row.name
  })//效果：将源对象中的所有属性复制到 formData 对象中
  //打开对话框
  dialogVisible.value = true
}

// 类型转换
const handleTypeChange = (val) => {
  formData.name = val === 1 ? '管理员' : '用户'
  formData.userType = val
}

// 清除用户表单
const clearForm = () => {
  formData.id = 0
  formData.account = ''
  formData.password = ''
  formData.trueName = ''
  formData.userType = ''
  formData.name = ''
}

// 获取请求参数
const getRequestParams = () => ({
  pageIndex: pageIndex.value,
  pageSize: pageSize.value,
  searchKeyword: searchForm.value.searchKeyword || '',
  status: searchForm.value.status,
  startDate: searchForm.value.dateRange?.[0] || null,
  endDate: searchForm.value.dateRange?.[1] || null,
  sortField: sortField.value,
  sortOrder: sortOrder.value,
})

// 加载用户数据
const loadData = async () => {
  if(activeTab.value === 1) { // 确保只在用户信息页面加载数据
    loading.value = true
  try {
    const res = await GetUserData(getRequestParams())
    if (res.status) {
      tableData.value = res.data.items
      total.value = res.data.totalCount 
    } else {
      ElMessage.error(res.data.message || '获取数据失败')
    }
  } catch (error) {
    console.error(error)
    ElMessage.error('请求失败')
  } finally {
    loading.value = false
  }
  }
  else if(activeTab.value === 2) {
    
  }
}

// 添加用户
const submitAdd = async () => {
  if (!formData.account || !formData.password || !formData.trueName || !formData.userType) {
    ElMessage.warning('请填写完整信息')
    return
  }

  try {
    console.log(formData)
    const res = await AddUserInfo({
      id: 0,
      account: formData.account,
      password: formData.password,
      name: formData.name,
      trueName: formData.trueName,
      roleid:formData.roleid,
      displayName: null,
      avatarUrl: null,
      lastActiveAt: null,
      dateTime: new Date().toISOString()
    })

    if (res.status) {
      ElMessage.success('添加成功')
      dialogVisible.value = false
      clearForm()
      loadData()
    } else {
      ElMessage.error(res.message || '添加失败')
    }
  } catch (error) {
    console.error(error)
    ElMessage.error('请求出错')
  }
}

// 更新用户
const submitUpdate = async () => {
  if (!formData.account || !formData.password || !formData.trueName || !formData.userType || !formData.roleid) {
    ElMessage.warning('请填写完整信息')
    return
  }
  
  try {
    const res = await UpUserData(formData)
    if (res.status) {
      ElMessage.success('修改成功')
      dialogVisible.value = false
      loadData()
      clearForm()
      isEditMode.value = false
    } else {
      ElMessage.error(res.message)
    }
  } catch (err) {
    ElMessage.error(err.message)
  }
}

// 删除用户
const del = async (row) => {
  try {
    await ElMessageBox.confirm("确定要删除该用户吗？", "提示", {
      type: "warning",
    });

    const res = await DelUserData(row.id);
    if (res.status) {
      ElMessage.success(res.message)
      loadData()
    } else {
      ElMessage.error(res.message)
    }
  } catch (error) {
    if (error !== "cancel") {
      console.error(error)
      ElMessage.error("请求出错")
    }
  }
};

const multipleTableRef = ref(); // 获取用户 el-table的ref 就是前面多选框的勾

const roleTableRef = ref(); // 获取角色表格的 ref


// 监听表格选中行变化
const handleSelectionChange = (selection) => {
  userid.value = selection.map(item => item.id); // 提取选中行的 id
  roleid.value = selection.map(item => item.roleId); // 提取选中行的角色 id
};
const userid = ref([]); // 存储选中的 用户id
const roleid = ref([]); // 存储选中的 角色id

//批量删除用户
const Dellist = async () =>{
  if(activeTab.value==1){
    if (userid.value.length === 0) {
    ElMessage.warning('请至少选择一条数据！');
    return;
  };
  try {
    var res= await DelUserLIst(userid.value ); // 调用 API 传入选中的 id 数组
    console.log("1",userid.value)
    if(res.status){
       ElMessage.success('删除成功！')
    // 重新加载数据
    loadData();
    // 清空选中
    multipleTableRef.value.clearSelection();
    }
   
  } catch (error) {
    ElMessage.error('删除失败！');
    console.error(error);
  }
  }
  else if(activeTab.value==2){
   if(roleid.value.length === 0) {
    ElMessage.warning('请至少选择一条数据！');
    return;
  }
  try {
    const res = await DelRole(roleid.value); // 调用 API 传入选中的角色 id 数组
    if (res.status) {
      ElMessage.success('删除成功！');
      fetchRoles(); // 刷新角色列表
      // clearSelection 是 Element UI/Element Plus 表格组件（<el-table>）
      //  提供的一个内置方法，用于 清除表格中所有已选中的行（即取消所有勾选状态）
      roleTableRef.value.clearSelection(); // 清空选中
    } else {
      ElMessage.error(res.message || '删除失败！');
    }
  } catch (error) {
    console.error(error);
    ElMessage.error('请求出错');
  }
  }
};

  
//添加角色
const AddRole1 = async () => {
  if (!formRoleData.roleName) {
    ElMessage.warning('请填写角色名称')
    return
  }
  try {
    const res = await AddRole({
      roleId: 0,
      roleName: formRoleData.roleName,
      creadDate: new Date().toISOString()
    })

    if (res.status) {
      ElMessage.success('添加成功')
      // formRoleData.value = false
      formRoleData.roleName = ''
      fetchRoles() // 刷新角色列表
      //关闭对话框
      Roledialog.value = false
    } else {
      ElMessage.error(res.message || '添加失败')
    }
  } catch (error) {
    console.error(error)
    ElMessage.error('请求出错')
  }
};

const editRole = (row) => {
  isRole.value = true
  // 将当前行的数据复制到角色表单数据对象中
  Object.assign(formRoleData, {
    roleId: row.roleId,
    roleName: row.roleName
  })
  Roledialog.value = true
};

//编辑角色
const upRole1=async()=>{
  try {
    if (!formRoleData.roleName) {
      ElMessage.warning('请填写角色名称')
      return
    }
    const res = await UpRole(formRoleData)
    // console.log("编辑角色",row.roleId)
    if (res.status) {
      ElMessage.success('修改成功')
      Roledialog.value = false
      formRoleData.roleName = ''
      fetchRoles() // 刷新角色列表
    } else {
      ElMessage.error(res.message || '修改失败')
    }
  } catch (error) {
    console.error(error)
    ElMessage.error('请求出错')
  }
};



// 重置搜索
const resetSearch = () => {
  searchForm.value = {
    searchKeyword: '',
    status: null,
    dateRange: [],
  }
  pageIndex.value = 1
  loadData()
}

// 排序处理
const handleSortChange = ({ prop, order }) => {
  sortField.value = prop
  sortOrder.value = order === 'ascending' ? 'asc' : 'desc'
  loadData()
}

// 开关状态改变
const onSwitchChange = (row) => {
  console.log('开关状态改变，当前行数据：', row);
};

// 导出Excel
const exportExcel = async () => {
  try {
    const res = await axios.post(
      '/api/YourController/Export',
      {
        ...searchForm.value,
        startDate: searchForm.value.dateRange?.[0] || null,
        endDate: searchForm.value.dateRange?.[1] || null,
      },
      { responseType: 'blob' }
    )

    const blob = new Blob([res.data], { type: 'application/vnd.ms-excel' })
    const url = window.URL.createObjectURL(blob)
    const a = document.createElement('a')
    a.href = url
    a.download = `用户数据_${new Date().toISOString().slice(0, 10)}.xlsx`
    document.body.appendChild(a)
    a.click()
    window.URL.revokeObjectURL(url)
    document.body.removeChild(a)
  } catch (error) {
    console.error(error)
    ElMessage.error('导出失败')
  }
}

onMounted(() => {
  fetchRoles()//角色接口
  loadData()
})
</script>

<style scoped>
.btn {
  padding: 10px;
}
:deep(.el-input){
  /* margin-left: 30px; */
  height:32px ;
  width: 174.66px;
}
:deep(.account-item .el-form-item__content) {
  /* 强制让某条样式优先级最高，覆盖其他所有冲突的样式 */
  margin-left: 28px 
}
</style>