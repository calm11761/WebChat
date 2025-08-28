<template>
  <div class="p-4" style="margin-top: 80px;">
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
        <el-button type="danger">批量删除</el-button>
        <el-button type="success" @click="exportExcel">导出</el-button>
      </el-form-item>
    </el-form>

    <!-- 表格 -->
    <el-table
      :data="tableData"
      v-loading="loading"
      height="500px"
      border
      @sort-change="handleSortChange"
      style="width: 100%"
    >
      <!-- 多选框 -->
      <el-table-column type="selection" width="55" align="center" />
      <el-table-column prop="account" label="账号" sortable="custom" align="center"/>
      <el-table-column prop="password" label="密码" align="center" />
      <el-table-column prop="name" label="用户类型" :formatter="formatStatus" align="center"/>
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
            <el-form-item label="账号">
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
</template>

<script setup>
import { ref, onMounted, reactive } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { GetUserData, AddUserInfo, DelUserData, UpUserData } from '../../../api'
import axios from 'axios'

// 分页相关
const pageIndex = ref(1)
const pageSize = ref(10)
const total = ref(0)
const tableData = ref([])
const loading = ref(false)
const sortField = ref('')
const sortOrder = ref('')

// 对话框控制
const dialogVisible = ref(false)
const isEditMode = ref(false)

// 搜索表单
const searchForm = ref({
  searchKeyword: '',
  status: null,
  dateRange: []
})

// 统一表单数据
const formData = reactive({
  id: 0,
  account: '',
  password: '',
  trueName: '',
  userType: '',
  name: ''
})

// 打开添加对话框
const openAddDialog = () => {
  isEditMode.value = false
  clearForm()
  dialogVisible.value = true
}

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

// 清除表单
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

// 加载数据
const loadData = async () => {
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

// 添加用户
const submitAdd = async () => {
  if (!formData.account || !formData.password || !formData.trueName || !formData.userType) {
    ElMessage.warning('请填写完整信息')
    return
  }

  try {
    const res = await AddUserInfo({
      id: 0,
      account: formData.account,
      password: formData.password,
      name: formData.name,
      trueName: formData.trueName,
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
  if (!formData.account || !formData.password || !formData.trueName || !formData.userType) {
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
  loadData()
})
</script>

<style scoped>
.btn {
  padding: 10px;
}
</style>