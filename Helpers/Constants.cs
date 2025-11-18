namespace SmartEduApp.Helpers;

/// <summary>
/// 应用程序常量
/// </summary>
public static class Constants
{
    #region 数据库相关

    /// <summary>
    /// 数据库名称
    /// </summary>
    public static class DatabaseNames
    {
        public const string Main = "main.db";
        public const string Chinese = "chinese.db";
        public const string Math = "math.db";
        public const string English = "english.db";
        public const string Resources = "resources.db";
    }

    /// <summary>
    /// 缓存键
    /// </summary>
    public static class CacheKeys
    {
        public const string CurrentStudent = "current_student";
        public const string SystemSettings = "system_settings";
        public const string Achievements = "achievements";
        public const string TodayProgress = "today_progress";
    }

    /// <summary>
    /// 缓存过期时间（分钟）
    /// </summary>
    public static class CacheExpiration
    {
        public const int Short = 5;      // 5分钟
        public const int Medium = 30;    // 30分钟
        public const int Long = 60;      // 1小时
        public const int VeryLong = 1440; // 24小时
    }

    #endregion

    #region 学科相关

    /// <summary>
    /// 学科类型
    /// </summary>
    public static class SubjectTypes
    {
        public const string Chinese = "Chinese";
        public const string Math = "Math";
        public const string English = "English";
    }

    /// <summary>
    /// 年级
    /// </summary>
    public static class GradeLevels
    {
        public const int Grade1 = 1;
        public const int Grade2 = 2;
        public const int Grade3 = 3;
        public const int Grade4 = 4;
        public const int Grade5 = 5;
        public const int Grade6 = 6;
    }

    /// <summary>
    /// 难度等级
    /// </summary>
    public static class DifficultyLevels
    {
        public const string Easy = "Easy";
        public const string Medium = "Medium";
        public const string Hard = "Hard";
    }

    #endregion

    #region 学习相关

    /// <summary>
    /// 学习状态
    /// </summary>
    public static class LearningStatus
    {
        public const string NotStarted = "NotStarted";
        public const string InProgress = "InProgress";
        public const string Completed = "Completed";
        public const string Mastered = "Mastered";
    }

    /// <summary>
    /// 练习类型
    /// </summary>
    public static class ExerciseTypes
    {
        public const string Practice = "Practice";        // 练习
        public const string Test = "Test";               // 测试
        public const string Review = "Review";           // 复习
        public const string Challenge = "Challenge";     // 挑战
    }

    /// <summary>
    /// 答题结果
    /// </summary>
    public static class AnswerResults
    {
        public const string Correct = "Correct";
        public const string Incorrect = "Incorrect";
        public const string Partial = "Partial";         // 部分正确
    }

    #endregion

    #region 积分和成就

    /// <summary>
    /// 积分类型
    /// </summary>
    public static class PointsTypes
    {
        public const string Learning = "Learning";       // 学习获得
        public const string Achievement = "Achievement"; // 成就获得
        public const string Daily = "Daily";            // 每日签到
        public const string Bonus = "Bonus";            // 奖励
    }

    /// <summary>
    /// 成就类型
    /// </summary>
    public static class AchievementTypes
    {
        public const string Learning = "Learning";       // 学习成就
        public const string Streak = "Streak";          // 连续签到
        public const string Mastery = "Mastery";        // 精通成就
        public const string Special = "Special";        // 特殊成就
    }

    /// <summary>
    /// 等级经验值
    /// </summary>
    public static class LevelExperience
    {
        public const int Level1 = 0;
        public const int Level2 = 100;
        public const int Level3 = 300;
        public const int Level4 = 600;
        public const int Level5 = 1000;
        public const int Level6 = 1500;
        public const int Level7 = 2100;
        public const int Level8 = 2800;
        public const int Level9 = 3600;
        public const int Level10 = 4500;
    }

    #endregion

    #region 时间相关

    /// <summary>
    /// 学习时长限制（分钟）
    /// </summary>
    public static class TimeConstraints
    {
        public const int MinSessionTime = 5;            // 最短学习时间
        public const int MaxSessionTime = 45;           // 最长学习时间
        public const int RecommendedSessionTime = 25;   // 推荐学习时间
        public const int BreakTime = 5;                 // 休息时间
    }

    #endregion

    #region 系统设置

    /// <summary>
    /// 设置键
    /// </summary>
    public static class SettingKeys
    {
        public const string Theme = "Theme";
        public const string SoundEnabled = "SoundEnabled";
        public const string VibrationEnabled = "VibrationEnabled";
        public const string NotificationEnabled = "NotificationEnabled";
        public const string AutoSaveEnabled = "AutoSaveEnabled";
        public const string DailyGoal = "DailyGoal";
        public const string ParentalControlEnabled = "ParentalControlEnabled";
    }

    /// <summary>
    /// 默认设置值
    /// </summary>
    public static class DefaultSettings
    {
        public const string Theme = "Light";
        public const bool SoundEnabled = true;
        public const bool VibrationEnabled = true;
        public const bool NotificationEnabled = true;
        public const bool AutoSaveEnabled = true;
        public const int DailyGoal = 30; // 30分钟
        public const bool ParentalControlEnabled = false;
    }

    #endregion

    #region 文件路径

    /// <summary>
    /// 资源路径
    /// </summary>
    public static class ResourcePaths
    {
        public const string Images = "Resources/Images";
        public const string Audio = "Resources/Raw/Audio";
        public const string Videos = "Resources/Raw/Videos";
        public const string Documents = "Resources/Raw/Documents";
    }

    #endregion

    #region 界面相关

    /// <summary>
    /// 页面路由
    /// </summary>
    public static class Routes
    {
        // 学习辅导
        public const string Chinese = "chinese";
        public const string Math = "math";
        public const string English = "english";

        // 兴趣培养
        public const string Science = "science";
        public const string Art = "art";
        public const string Programming = "programming";

        // 课程训练
        public const string SyncCourse = "synccourse";
        public const string Training = "training";
        public const string Plan = "plan";

        // 家长中心
        public const string Report = "report";
        public const string Settings = "settings";
    }

    /// <summary>
    /// 动画持续时间（毫秒）
    /// </summary>
    public static class AnimationDurations
    {
        public const uint Fast = 200;
        public const uint Normal = 300;
        public const uint Slow = 500;
    }

    #endregion
}
