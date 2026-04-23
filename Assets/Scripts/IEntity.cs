// 注意：为了使 AnimationManager 类型在接口中可用，
// 通常需要在文件顶部添加 `using UnityEngine;`

/// <summary>
/// 实体接口。
/// 定义了游戏世界中所有可交互实体（如玩家、敌人、AI）必须具备的标准行为。
/// 这是实现“依赖倒置”的关键，允许输入系统或其他系统以统一的方式控制不同的角色。
/// </summary>
public interface IEntity
{
    /// <summary>
    /// 执行攻击动作。
    /// 实现类应在此方法中处理攻击逻辑（如判定伤害）和视觉反馈。
    /// </summary>
    void Attack();

    /// <summary>
    /// 执行旋转动作。
    /// 通常用于范围攻击或特殊技能表现。
    /// </summary>
    void Spin();

    /// <summary>
    /// 执行跳跃动作。
    /// 处理角色的垂直位移。
    /// </summary>
    void Jump();
    
    /// <summary>
    /// 获取实体的动画管理器。
    /// 允许外部系统访问动画状态，例如用于计算连招窗口或同步动画状态。
    /// </summary>
    AnimationManager Animations { get; }
}