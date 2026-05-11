<template>
  <view class="empty-login-page">
    <view class="empty-state">
      <image class="empty-icon" src="/static/img/emptyLogin.png" mode="aspectFit" />
      <text class="empty-text">请先登录再来查看~</text>
      <button class="login-btn" @click="goToLogin">登录</button>
    </view>
  </view>
</template>

<script>
export default {
  name: "EmptyLogin",
  methods: {
    goToLogin() {
      // 跳转到登录页
      uni.navigateTo({
        url: "/pages/login/login"
      });
    }
  }
};
</script>

<style lang="scss" scoped>
.empty-login-page {
  min-height: 100vh;
  background-color: #f5f7fa;
  display: flex;
  align-items: center;
  justify-content: center;
}

.empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 60rpx;
}

.empty-icon {
  width: 300rpx;
  height: 300rpx;
  margin-bottom: 40rpx;
}

.empty-text {
  font-size: 28rpx;
  color: #999999;
  margin-bottom: 60rpx;
}

.login-btn {
  width: 400rpx;
  height: 80rpx;
  background: linear-gradient(90deg, #2b9fd9, #3596ff);
  color: #ffffff;
  font-size: 32rpx;
  font-weight: 500;
  border-radius: 50rpx;
  border: none;
  display: flex;
  align-items: center;
  justify-content: center;

  &:active {
    opacity: 0.8;
    transform: scale(0.98);
  }

  &::after {
    border: none;
  }
}
</style>