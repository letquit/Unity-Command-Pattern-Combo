using System;
using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// 英雄命令基类。
/// 实现了 ICommand 接口，并封装了对 IEntity（英雄）的引用。
/// 提供了泛型工厂方法，简化具体命令的实例化过程。
/// </summary>
public abstract class HeroCommand : ICommand
{
    // 受保护的英雄实体引用，供子类使用
    protected readonly IEntity hero;

    /// <summary>
    /// 构造函数。
    /// 注入英雄实体，确保命令知道要控制谁。
    /// </summary>
    /// <param name="hero">被控制的英雄实体</param>
    protected HeroCommand(IEntity hero)
    {
        this.hero = hero;
    }

    /// <summary>
    /// 执行命令的抽象方法。
    /// 子类必须实现具体的异步逻辑。
    /// </summary>
    public abstract Task Execute();

    /// <summary>
    /// 泛型工厂方法。
    /// 利用反射动态创建指定类型的命令实例。
    /// 例如：HeroCommand.Create<AttackCommand>(hero);
    /// </summary>
    /// <typeparam name="T">具体的命令类型</typeparam>
    /// <param name="hero">注入的英雄实体</param>
    /// <returns>新创建的命令实例</returns>
    public static T Create<T>(IEntity hero) where T : HeroCommand
    {
        // 使用 Activator 创建实例，自动匹配带有 IEntity 参数的构造函数
        return (T) Activator.CreateInstance(typeof(T), hero);
    }
}

/// <summary>
/// 攻击命令。
/// 负责处理攻击动作的完整流程：执行攻击 -> 等待动画 -> 恢复待机。
/// </summary>
public class AttackCommand : HeroCommand
{
    public AttackCommand(IEntity hero) : base(hero) { }

    /// <summary>
    /// 异步执行攻击流程。
    /// </summary>
    public override async Task Execute()
    {
        // 1. 触发逻辑层攻击
        hero.Attack();
        
        // 2. 触发动画并等待动画播放完毕
        // Awaitable.WaitForSecondsAsync 是 Unity 的异步等待工具，非阻塞
        await Awaitable.WaitForSecondsAsync(hero.Animations.Attack());
        
        // 3. 动画结束后，恢复待机状态
        hero.Animations.Idle();
    }
}

/// <summary>
/// 旋转攻击命令。
/// 逻辑结构与攻击命令类似，处理旋转动作的时序。
/// </summary>
public class SpinCommand : HeroCommand
{
    public SpinCommand(IEntity hero) : base(hero) { }

    public override async Task Execute()
    {
        hero.Spin();
        await Awaitable.WaitForSecondsAsync(hero.Animations.Spin());
        hero.Animations.Idle();
    }
}

/// <summary>
/// 跳跃命令。
/// 处理跳跃动作的时序，确保跳跃动画播放完整。
/// </summary>
public class JumpCommand : HeroCommand
{
    public JumpCommand(IEntity hero) : base(hero) { }

    public override async Task Execute()
    {
        hero.Jump();
        await Awaitable.WaitForSecondsAsync(hero.Animations.Jump());
        hero.Animations.Idle();
    }
}