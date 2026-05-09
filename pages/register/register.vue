<template>
  <view class="container">
    <!-- Logo Area -->
    <view class="logo-area"> </view>

    <!-- 标题 -->
    <view class="title-area">
      <text class="main-title">欢迎注册！</text>
      <text class="sub-title">请填写以下信息完成账号创建</text>
    </view>

    <!-- Form Area -->
    <view class="form-area">
      <!-- 用户名输入 -->
      <view class="input-wrapper">
        <text class="input-label">用户名</text>
        <view class="input-group">
          <input
            class="input"
            type="text"
            v-model="form.userName"
            placeholder="请输入用户名"
          />
        </view>
      </view>

      <!-- 手机号输入 -->
      <view class="input-wrapper">
        <text class="input-label">手机号</text>
        <view class="input-group">
          <input
            class="input"
            type="number"
            v-model="form.phone"
            placeholder="请输入手机号"
            maxlength="11"
          />
        </view>
      </view>

      <!-- 密码输入 -->
      <view class="input-wrapper">
        <text class="input-label">密码</text>
        <view class="input-group">
          <input
            class="input"
            :password="!showPassword"
            v-model="form.password"
            placeholder="请设置密码"
            maxlength="20"
          />
          <view class="eye-icon" @click="togglePasswordVisibility">
            <text>{{ showPassword ? "隐藏" : "显示" }}</text>
          </view>
        </view>
      </view>

      <!-- 确认密码输入 -->
      <view class="input-wrapper">
        <text class="input-label">确认密码</text>
        <view class="input-group">
          <input
            class="input"
            :password="!showConfirmPassword"
            v-model="form.confirmPassword"
            placeholder="请再次输入密码"
            maxlength="20"
          />
          <view class="eye-icon" @click="toggleConfirmPasswordVisibility">
            <text>{{ showConfirmPassword ? "隐藏" : "显示" }}</text>
          </view>
        </view>
      </view>

      <button class="register-btn" :loading="loading" @click="handleRegister">
        注册
      </button>

      <view class="login-link">
        <text class="login-text">已有账号？</text>
        <text class="login-action" @click="goLogin">立即登录</text>
      </view>
    </view>
  </view>
</template>

<script>
export default {
  data() {
    return {
      form: {
        userName: "",
        phone: "",
        password: "",
        confirmPassword: "",
      },
      showPassword: false,
      showConfirmPassword: false,
      agreePolicy: false,
      loading: false,
    };
  },
  methods: {
    // 切换密码显隐
    togglePasswordVisibility() {
      this.showPassword = !this.showPassword;
    },
    // 切换确认密码显隐
    toggleConfirmPasswordVisibility() {
      this.showConfirmPassword = !this.showConfirmPassword;
    },
    // 返回登录
    goLogin() {
      uni.navigateBack();
    },
    // 校验
    validate() {
      const { userName, phone, password, confirmPassword } = this.form;
      if (!userName) return "请输入用户名";
      if (!phone || phone.length !== 11) return "请输入正确手机号";
      if (!password || password.length < 6) return "密码至少6位";
      if (password !== confirmPassword) return "两次输入密码不一致";

      return null;
    },
    // 注册逻辑
    handleRegister() {
      const error = this.validate();
      if (error) {
        uni.showToast({ title: error, icon: "none" });
        return;
      }

      this.loading = true;
      // 模拟注册成功
      setTimeout(() => {
        this.loading = false;
        uni.showToast({ title: "注册成功", icon: "success" });
        setTimeout(() => {
          uni.reLaunch({ url: "/pages/index/index" });
        }, 1500);
      }, 1000);
    },
  },
};
</script>

<style lang="scss">
page {
  background-color: #ffffff;
  height: 100%;
}

.container {
  padding: 0;
  display: flex;
  flex-direction: column;
  min-height: 100vh;
  position: relative;
  background-color: #ffffff;
  padding-bottom: env(safe-area-inset-bottom);
}

.logo-area {
  margin-top: 150rpx; // 注册页稍微往上一点，因为字段多
  margin-bottom: 40rpx;
  padding: 0 40rpx;
}

.title-area {
  margin-bottom: 40rpx;
  padding: 0 40rpx;

  .main-title {
    display: block;
    font-size: 48rpx;
    font-weight: bold;
    color: #333;
    margin-bottom: 16rpx;
  }

  .sub-title {
    display: block;
    font-size: 28rpx;
    color: #999;
  }
}

.form-area {
  width: 100%;
  flex: 1;
  background-color: #fff;
  padding: 20rpx 40rpx 80rpx;
  box-sizing: border-box;

  .input-wrapper {
    margin-bottom: 40rpx;

    .input-label {
      display: block;
      font-size: 30rpx;
      font-weight: bold;
      color: #222;
      margin-bottom: 20rpx;
    }
  }

  .input-group {
    border-bottom: 1rpx solid #eee;
    height: 90rpx;
    display: flex;
    align-items: center;
    position: relative;

    .input {
      flex: 1;
      font-size: 30rpx;
      color: #333;
    }

    .eye-icon {
      font-size: 26rpx;
      color: #2b9fd9;
      padding: 10rpx 20rpx;
      cursor: pointer;
      z-index: 10;
      position: relative;
      user-select: none;
    }
  }

  .register-btn {
    margin-top: 60rpx;
    margin-bottom: 30rpx;
    width: 100%;
    background: linear-gradient(90deg, #2b9fd9);
    color: #000000;
    border-radius: 50rpx;
    height: 100rpx;
    line-height: 100rpx;
    font-size: 34rpx;
    font-weight: bold;
    border: none;
    box-shadow: 0 8rpx 30rpx rgba(43, 159, 217, 0.3);

    &:active {
      opacity: 0.6;
      transform: scale(0.98);
    }

    &::after {
      border: none;
    }
  }

  .login-link {
    text-align: center;
    margin-bottom: 40rpx;

    .login-text {
      font-size: 28rpx;
      color: #999;
    }

    .login-action {
      font-size: 28rpx;
      color: #2b9fd9;
      font-weight: 500;
      margin-left: 10rpx;
    }
  }

  .agreement-wrapper {
    display: flex;
    align-items: center;
    justify-content: center;
    margin-top: 20rpx;

    .agreement-checkbox {
      width: 32rpx;
      height: 32rpx;
      border: 2rpx solid #ddd;
      border-radius: 8rpx;
      margin-right: 16rpx;
      display: flex;
      align-items: center;
      justify-content: center;
      transition: all 0.2s;

      &.checked {
        background-color: #2b9fd9;
        border-color: #2b9fd9;
      }

      .check-icon {
        color: #fff;
        font-size: 24rpx;
        font-weight: bold;
      }
    }

    .agreement-text {
      font-size: 24rpx;
      color: #999;
    }
  }
}
</style>
