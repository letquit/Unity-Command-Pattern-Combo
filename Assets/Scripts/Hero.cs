using UnityEngine;

/// <summary>
/// 英雄角色类。
/// 实现了 IEntity 接口，代表游戏世界中可交互的实体。
/// 负责协调自身的动画表现与逻辑行为。
/// </summary>
[RequireComponent(typeof(AnimationManager))]
public class Hero : MonoBehaviour, IEntity
{
    // 动画管理器组件的私有引用
    private AnimationManager animationManager;

    /// <summary>
    /// 动画管理器属性。
    /// 使用空合并赋值运算符 (??=) 实现懒加载：
    /// 仅在第一次访问时查找组件，后续访问直接返回缓存引用。
    /// </summary>
    public AnimationManager Animations => animationManager ??= GetComponent<AnimationManager>();

    /// <summary>
    /// 攻击行为。
    /// 在此处处理攻击逻辑（如造成伤害）并触发动画。
    /// </summary>
    public void Attack()
    {
        Debug.Log("Attacking!");
        // 实际逻辑示例：
        // float duration = Animations.Attack();
        // CombatSystem.DealDamage(duration);
    }

    /// <summary>
    /// 旋转攻击行为。
    /// 通常用于范围攻击或特殊技能。
    /// </summary>
    public void Spin()
    {
        Debug.Log("Spinning!");
        // 实际逻辑示例：
        // Animations.Spin();
    }

    /// <summary>
    /// 跳跃行为。
    /// 处理垂直移动逻辑。
    /// </summary>
    public void Jump()
    {
        Debug.Log("Jumping!");
        // 实际逻辑示例：
        // Animations.Jump();
        // Rigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }
}