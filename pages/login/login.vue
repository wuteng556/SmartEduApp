<template>
  <view class="container">
    <!-- Logo Area -->
    <view class="logo-area">
      <!-- <view class="logo-circles">
				<view class="circle circle-blue"></view>
				<view class="circle circle-orange"></view>
			</view> -->
    </view>

    <!-- 标题 -->
    <view class="title-area">
      <text class="main-title">您好，欢迎登录！</text>
      <text class="sub-title">使用手机号验证码或者账号密码登录</text>
    </view>

    <!-- Tab Switcher -->
    <view class="tab-switcher">
      <view
        class="tab-item"
        :class="{ active: loginMode === 'code' }"
        @click="switchLoginMode('code')"
      >
        <text>手机号登录</text>
      </view>
      <view
        class="tab-item"
        :class="{ active: loginMode === 'password' }"
        @click="switchLoginMode('password')"
      >
        <text>密码登录</text>
      </view>
    </view>

    <!-- Form Area -->
    <view class="form-area">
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

      <!-- 验证码登录模式 -->
      <view v-if="loginMode === 'code'" class="input-wrapper">
        <text class="input-label">短信验证码</text>
        <view class="input-group">
          <input
            class="input"
            type="number"
            v-model="form.code"
            placeholder="请输入验证码"
            maxlength="6"
          />
          <text class="code-btn" @click="handleGetCode">{{ codeText }}</text>
        </view>
      </view>

      <!-- 密码登录模式 -->
      <view v-if="loginMode === 'password'" class="input-wrapper">
        <text class="input-label">密码</text>
        <view class="input-group">
          <input
            class="input"
            type="text"
            :password="!showPassword"
            v-model="form.password"
            placeholder="请输入密码"
            maxlength="20"
          />
          <view class="eye-icon" @click="togglePasswordVisibility">
            <text>{{ showPassword ? "隐藏" : "显示" }}</text>
          </view>
        </view>
        <view class="forgot-password-link">
          <text class="forgot-password-text" @click="goToForgotPassword"
            >忘记密码？</text
          >
        </view>
      </view>

      <button class="login-btn" @click="handleLogin">登录</button>

      <view class="register-link">
        <text class="register-text">还没有账号？</text>
        <text class="register-action" @click="goToRegister">立即注册</text>
      </view>

      <!-- Footer Area -->
      <view class="agreement-wrapper">
        <view
          class="agreement-checkbox"
          :class="{ checked: agreePolicy }"
          @click="agreePolicy = !agreePolicy"
        >
          <text v-if="agreePolicy" class="check-icon">✓</text>
        </view>
        <text class="agreement-text"
          >登录即表示同意《用户协议》&《服务条款》</text
        >
      </view>
    </view>
  </view>
</template>

<script>
export default {
  data() {
    return {
      loginMode: "code",
      form: {
        phone: "",
        code: "",
        password: "",
      },
      showPassword: false,
      countdown: 0,
      timer: null,
      agreePolicy: false,
    };
  },
  computed: {
    codeText() {
      return this.countdown > 0 ? `${this.countdown}s后重试` : "获取验证码";
    },
  },
  onLoad() {},
  methods: {
    // 切换登录方式
    switchLoginMode(mode) {
      this.loginMode = mode;
      this.form.code = "";
      this.form.password = "";
      this.showPassword = false;
      uni.setStorageSync("lastLoginMode", mode);
    },

    // 密码显隐
    togglePasswordVisibility() {
      this.showPassword = !this.showPassword;
    },

    // 获取验证码（纯前端模拟）
    handleGetCode() {
      if (this.countdown > 0) return;
      if (!this.form.phone || this.form.phone.length !== 11) {
        uni.showToast({ title: "请输入正确手机号", icon: "none" });
        return;
      }

      // 模拟发送成功
      uni.showToast({ title: "验证码已发送" });
      this.countdown = 60;
      this.timer = setInterval(() => {
        this.countdown--;
        if (this.countdown <= 0) {
          clearInterval(this.timer);
        }
      }, 1000);
    },

    // 登录（纯前端模拟）
    handleLogin() {
      if (!this.agreePolicy) {
        uni.showToast({ title: "请先同意用户协议", icon: "none" });
        return;
      }
      if (!this.form.phone || this.form.phone.length !== 11) {
        uni.showToast({ title: "请输入正确手机号", icon: "none" });
        return;
      }

      // 模拟登录成功
      uni.showLoading({ title: "登录中..." });

      setTimeout(() => {
        uni.hideLoading();
        uni.showToast({ title: "登录成功" });

        // 保存手机号
        uni.setStorageSync("lastLoginPhone", this.form.phone);

        // 模拟登录成功 跳首页
        setTimeout(() => {
          uni.switchTab({ url: "/pages/index/index" });
        }, 1500);
      }, 1500);
    },

    // 跳转注册
    goToRegister() {
      uni.navigateTo({ url: "/pages/register/register" });
    },

    // 跳转忘记密码
    goToForgotPassword() {
      uni.navigateTo({ url: "/pages/login/forgot-password" });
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
  margin-top: 300rpx;
  margin-bottom: 40rpx;
  padding: 0 40rpx;

  .logo-circles {
    position: relative;
    width: 140rpx;
    height: 100rpx;

    .circle {
      width: 90rpx;
      height: 90rpx;
      border-radius: 50%;
      position: absolute;
    }

    .circle-blue {
      background-color: #2b9fd9;
      left: 0;
      top: 0;
      z-index: 2;
      opacity: 0.8;
    }

    .circle-orange {
      background: linear-gradient(135deg, #03fff7, #2b9fd9);
      left: 50rpx;
      top: 0;
      z-index: 1;
      opacity: 0.8;
    }
  }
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

.tab-switcher {
  display: flex;
  margin-bottom: 30rpx;
  padding: 0 40rpx;

  .tab-item {
    padding: 20rpx 0;
    margin-right: 60rpx;
    font-size: 30rpx;
    color: #666;
    position: relative;
    transition: all 0.3s;

    &.active {
      color: #2b9fd9;
      font-weight: 500;

      &::after {
        content: "";
        position: absolute;
        bottom: 0;
        left: 0;
        width: 100%;
        height: 4rpx;
        background: linear-gradient(90deg, #03fff7, #3596ff);
        // border-radius: 2rpx;
      }
    }
  }
}

.form-area {
  width: 100%;
  flex: 1;
  background-color: #fff;
  border-radius: 0;
  padding: 40rpx 40rpx 80rpx;
  box-sizing: border-box;
  overflow-y: auto;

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

    .code-btn {
      font-size: 28rpx;
      color: #2b9fd9;
      z-index: 1;
      padding-left: 20rpx;
      white-space: nowrap;
    }

    .eye-icon {
      font-size: 26rpx;
      color: #2b9fd9;
      padding: 10rpx 20rpx;
      cursor: pointer;
      z-index: 10;
      position: relative;
      user-select: none;

      text {
        pointer-events: none;
      }
    }
  }

  .forgot-password-link {
    margin-top: 20rpx;
    text-align: right;

    .forgot-password-text {
      font-size: 26rpx;
      color: #2b9fd9;
      text-decoration: underline;
    }
  }

  .login-btn {
    margin-top: 60rpx;
    margin-bottom: 30rpx;
    width: 100%;
    max-width: 630rpx;
    background: linear-gradient(90deg, #2b9fd9);
    color: #fff;
    border-radius: 50rpx;
    height: 100rpx;
    line-height: 100rpx;
    font-size: 34rpx;
    font-weight: bold;
    border: none;
    box-shadow: 0 8rpx 30rpx rgba(185, 100, 19, 0.3);

    &:active {
      opacity: 0.6;
      transform: scale(0.98);
    }

    &::after {
      border: none;
    }
  }

  .register-link {
    margin-top: 30rpx;
    margin-bottom: 40rpx;
    text-align: center;
    display: flex;
    justify-content: center;
    align-items: center;

    .register-text {
      font-size: 28rpx;
      color: #666;
    }

    .register-action {
      font-size: 28rpx;
      color: #2b9fd9;
      margin-left: 10rpx;
      text-decoration: underline;
    }
  }

  .agreement-wrapper {
    display: flex;
    align-items: center;
    justify-content: center;
    margin-top: 40rpx;
    padding-bottom: 40rpx;
    flex-wrap: wrap;

    .agreement-checkbox {
      width: 32rpx;
      height: 32rpx;
      border: 2rpx solid #ddd;
      border-radius: 50%;
      margin-right: 12rpx;
      display: flex;
      align-items: center;
      justify-content: center;

      &.checked {
        background-color: #3596ff;
        border-color: #3596ff;

        .check-icon {
          color: #fff;
          font-size: 20rpx;
        }
      }
    }

    .agreement-text {
      font-size: 24rpx;
      color: #999;
      line-height: 1.5;
    }
  }
}
</style>