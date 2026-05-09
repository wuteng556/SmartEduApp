<template>
  <view @click="toLogin">
    <button>??</button>
  </view>
</template>

<script>
export default {
  data() {
    return {};
  },
  methods: {
    toLogin() {
      uni.navigateTo({
        url: "/pages/login/login",
      });
    },
  },
};
</script>

<style>
</style>