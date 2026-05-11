<template>
  <view class="home-page page-container">
    <!-- 搜索栏模块 -->
    <view class="search-header">
      <view class="search-bar" @click="goSearch">
        <uni-icons type="search" size="18" color="#2563EB"></uni-icons>
        <text class="placeholder">搜索课程、试卷、知识点</text>
      </view>
    </view>

    <!-- ⚡ 快捷入口 (宫格布局) -->
    <view class="quick-entry-section">
      <view class="section-header">
        <text class="module-title">快捷入口</text>
      </view>
      <view class="entry-grid">
        <view
          class="entry-item"
          v-for="(item, index) in quickEntries"
          :key="index"
          @click="handleEntryClick(item)"
        >
          <view class="icon-wrapper">
            <image :src="item.icon" mode="aspectFit" class="entry-icon"></image>
          </view>
          <text class="entry-name">{{ item.name }}</text>
        </view>
      </view>
    </view>

    <!-- 动态分类选项卡 -->
    <view class="category-tabs">
      <scroll-view scroll-x class="tab-scroll" show-scrollbar="false">
        <view class="tab-container">
          <view
            class="tab-item"
            v-for="opt in eduPathOptions"
            :key="opt.value"
            :class="{ active: currentCategory === opt.value }"
            @click="changeCategory(opt.value)"
          >
            <text>{{ opt.label }}</text>
            <view
              class="active-line"
              v-if="currentCategory === opt.value"
            ></view>
          </view>
        </view>
      </scroll-view>
    </view>

    <!--  推荐课程  -->
    <view class="recommend-section">
      <view class="section-header">
        <text class="module-title">推荐课程</text>
        <view class="more-link" @click="goCourseList">
          <text>全部</text>
          <uni-icons type="right" size="12" color="#64748B"></uni-icons>
        </view>
      </view>

      <view class="course-list">
        <view
          class="course-card"
          v-for="(course, index) in courses"
          :key="index"
          @click="goCourseDetail(course)"
        >
          <view class="course-cover-wrapper">
            <image
              class="course-cover"
              :src="course.icon || defaultCover"
              mode="aspectFill"
            />
            <view class="status-tag" :class="course.statusClass">{{
              course.statusText
            }}</view>
          </view>
          <view class="course-info">
            <text class="course-title">{{ course.courseName }}</text>
            <view class="course-meta">
              <text class="browse-count">{{ course.browse || 0 }} 人在学</text>
              <text class="course-type">{{ course.eduPathName }}</text>
            </view>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
import courseApi from "@/api/course";

export default {
  data() {
    return {
      currentCategory: "all",
      quickEntries: [
        {
          name: "在线课程",
          icon: "/static/img/kecheng.png",
          path: "/pages/course/course",
        },
        {
          name: "错题本",
          icon: "/static/img/cuoti.png",
          path: "/pages/exercise/exercise",
        },
        {
          name: "AI教师",
          icon: "/static/img/aiTeacher.png",
          path: "/pages/exercise/exercise",
        },
        {
          name: "AIC助理",
          icon: "/static/img/AiSecretary.png",
          path: "/pages/exercise/exercise",
        },
        {
          name: "模拟考试",
          icon: "/static/img/monikaoshi.png",
          path: "/pages/exercise/exercise",
        },
        {
          name: "专项突破",
          icon: "/static/img/zhuanxiangtupo.png",
          path: "/pages/exercise/exercise",
        },
        {
          name: "精品教材",
          icon: "/static/img/jiaocai.png",
          path: "/pages/course/course",
        },
        {
          name: "学习报告",
          icon: "/static/img/xuexibaogao.png",
          path: "/pages/mine/mine",
        },
      ],
      eduPathOptions: [{ label: "全部", value: "all" }],
      courses: [],
      defaultCover: "/static/logo.png",
      loading: false,
      showMore: false, // 是否展示全部内容
    };
  },
  onLoad() {
    this.fetchEduPathList();
    this.fetchCourses();
  },
  methods: {
    async fetchEduPathList() {
      try {
        const res = await courseApi.getEduPathList();
        if (res.code === 200 && res.data) {
          this.eduPathOptions = [{ label: "全部", value: "all" }, ...res.data];
        }
      } catch (e) {
        console.error(e);
      }
    },
    async fetchCourses() {
      this.loading = true;
      try {
        const isAll = this.currentCategory === "all";
        const params = {
          pageNo: 1,
          pageSize: this.showMore ? 100 : 6, // 根据 showMore 状态决定显示数量
          eduPath: isAll ? undefined : this.currentCategory,
        };
        const res = await courseApi.getCourseList(params);
        if (res.code === 200 && res.data) {
          this.courses = res.data.list.map((item) => ({
            ...item,
            statusText: item.status === 1 ? "开课中" : "已结课",
            statusClass: item.status === 1 ? "ongoing" : "ended",
          }));
        }
      } catch (e) {
        console.error(e);
      } finally {
        this.loading = false;
      }
    },
    changeCategory(val) {
      this.currentCategory = val;
      this.showMore = false; // 切换分类时重置为显示6门
      this.fetchCourses();
    },
    handleEntryClick(item) {
      const isLogin = uni.getStorageSync('token') ? true : false;
      
      if (!isLogin) {
        uni.navigateTo({
          url: "/pages/login/emptyLogin"
        });
        return;
      }


      uni.switchTab({ url: item.path });
    },
    goSearch() {
      uni.showToast({ title: "搜索功能开发中", icon: "none" });
    },
    goCourseList() {
      this.showMore = true; // 点击“全部”按钮时，展示该分类下的所有内容
      this.fetchCourses();
    },
    goCourseDetail(course) {
      console.log("跳转课程详情:", course.id);
    },
  },
};
</script>

<style lang="scss" scoped>
.home-page {
  background-color: $color-bg-primary;
  min-height: 100vh;
}

/* 搜索栏样式 */
.search-header {
  padding: $spacing-sm $spacing-base;
  background-color: $color-bg-white;

  .search-bar {
    height: 80rpx;
    background-color: #f1f5f9;
    border-radius: $radius-base;
    display: flex;
    align-items: center;
    padding: 0 $spacing-base;
    box-shadow: 0 2rpx 6rpx rgba(0, 0, 0, 0.02);
    transition: all 0.2s;

    &:active {
      transform: scale(0.98);
      background-color: #e2e8f0;
    }

    .placeholder {
      margin-left: $spacing-xs;
      font-size: $font-size-body;
      color: $color-text-placeholder;
    }
  }
}

/* 快捷入口样式 */
.quick-entry-section {
  padding: $spacing-base $spacing-base 0;

  .entry-grid {
    display: grid;
    grid-template-columns: repeat(4, 1fr);
    background-color: $color-bg-white;
    padding: $spacing-base 0;
    border-radius: $radius-large;
    box-shadow: $shadow-light;
    margin-top: $spacing-sm;
  }

  .entry-item {
    display: flex;
    flex-direction: column;
    align-items: center;
    padding: $spacing-sm 0;

    &:active {
      transform: scale(0.92);
    }

    .icon-wrapper {
      width: 96rpx;
      height: 96rpx;
      display: flex;
      align-items: center;
      justify-content: center;
      margin-bottom: $spacing-xs;

      .entry-icon {
        width: 80rpx;
        height: 80rpx;
      }
    }

    .entry-name {
      font-size: $font-size-small;
      color: $color-text-main;
      font-weight: 500;
    }
  }
}

/*  分类选项卡样式 */
.category-tabs {
  margin-top: $spacing-base;
  padding: 0 $spacing-base;

  .tab-scroll {
    white-space: nowrap;
  }

  .tab-container {
    display: inline-flex;
    gap: $spacing-lg;
    padding: $spacing-xs 0;
  }

  .tab-item {
    position: relative;
    padding: $spacing-xs 0;
    font-size: $font-size-body;
    color: $color-text-sub;
    transition: all 0.3s;

    &.active {
      color: $color-primary;
      font-weight: 600;
      font-size: 32rpx;
    }

    .active-line {
      position: absolute;
      bottom: -4rpx;
      left: 50%;
      transform: translateX(-50%);
      width: 32rpx;
      height: 6rpx;
      background-color: $color-primary;
      border-radius: 4rpx;
    }
  }
}

/*  推荐课程卡片样式 */
.recommend-section {
  padding: $spacing-base;

  .section-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: $spacing-sm;

    .module-title {
      font-size: $font-size-module-title;
      font-weight: 600;
      color: $color-text-main;
    }

    .more-link {
      display: flex;
      align-items: center;
      font-size: $font-size-small;
      color: $color-text-sub;
    }
  }

  .course-list {
    display: grid;
    grid-template-columns: repeat(2, 1fr);
    gap: $spacing-base;
    padding-bottom: $spacing-base;
  }

  .course-card {
    background-color: $color-bg-white;
    border-radius: $radius-large;
    overflow: hidden;
    box-shadow: $shadow-light;
    transition: all 0.2s;
    display: flex;
    flex-direction: column;

    &:active {
      transform: translateY(2rpx);
      box-shadow: none;
    }

    .course-cover-wrapper {
      width: 100%;
      height: 0;
      padding-bottom: 56.25%; /* 16:9 ratio */
      position: relative;

      .course-cover {
        position: absolute;
        width: 100%;
        height: 100%;
        top: 0;
        left: 0;
      }

      .status-tag {
        position: absolute;
        top: $spacing-xs;
        left: $spacing-xs;
        padding: 4rpx 12rpx;
        border-radius: 8rpx;
        font-size: 20rpx;
        color: #ffffff;
        backdrop-filter: blur(4px);

        &.ongoing {
          background-color: rgba(16, 185, 129, 0.8);
        }
        &.ended {
          background-color: rgba(100, 116, 139, 0.8);
        }
      }
    }

    .course-info {
      padding: $spacing-sm;

      .course-title {
        font-size: $font-size-body;
        font-weight: 600;
        color: $color-text-main;
        height: 84rpx;
        line-height: 1.4;
        display: -webkit-box;
        -webkit-box-orient: vertical;
        -webkit-line-clamp: 2;
        overflow: hidden;
      }

      .course-meta {
        margin-top: $spacing-xs;
        display: flex;
        justify-content: space-between;
        align-items: center;

        .browse-count {
          font-size: 22rpx;
          color: $color-text-sub;
        }

        .course-type {
          font-size: 20rpx;
          color: $color-primary;
          background-color: #eff6ff;
          padding: 2rpx 8rpx;
          border-radius: 4rpx;
        }
      }
    }
  }
}
</style>
