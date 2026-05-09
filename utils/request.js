/* global uni */
import { API_BASE_URL } from '@/config/api-base.js';

const request = (options) => {
  return new Promise((resolve, reject) => {
    if (typeof uni === 'undefined') {
      return reject('environment_error');
    }
    
    uni.request({
      url: API_BASE_URL + options.url,
      method: options.method || "GET",
      data: options.data || {},
      header: {
        "Content-Type": "application/json",
        "request-ajax": true,
        ...options.header,
      },
      success: (res) => {
        const { statusCode, data } = res;
        if (statusCode === 200) {
          if (data.code === 401 || data.code === 502) {
            uni.navigateTo({ url: "/pages/login/login" });
            reject(data);
          } else if (data.code !== 200 && data.code !== 1) {
            uni.showToast({
              title: data.errmsg || "请求失败",
              icon: "none",
            });
            reject(data);
          } else {
            resolve(data);
          }
        } else {
          uni.showToast({
            title: "网络错误: " + statusCode,
            icon: "none",
          });
          reject(res);
        }
      },
      fail: (err) => {
        uni.showToast({
          title: "请求失败",
          icon: "none",
        });
        reject(err);
      },
    });
  });
};

export default {
  get: (url, data) => request({ url, method: "GET", data }),
  post: (url, data) => request({ url, method: "POST", data }),
  postWithLoad: (url, data) => {
    uni.showLoading({ title: "加载中..." });
    return request({ url, method: "POST", data }).finally(() => {
      uni.hideLoading();
    });
  },
};
