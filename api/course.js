import request from '@/utils/request';

export default {
  // 获取课程列表
  getCourseList: (params) => request.get('/course/getCourseList', params),
  // 获取升学路径列表
  getEduPathList: () => request.get('/course/getEduPathList')
};
