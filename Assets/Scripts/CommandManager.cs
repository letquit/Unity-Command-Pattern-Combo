using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Sirenix.OdinInspector; // 引入 Odin 库，用于增强编辑器面板功能
using UnityEngine;
using UnityEngine.InputSystem; // 引入 Unity 新输入系统

/// <summary>
/// 命令管理器。
/// 负责监听玩家输入，并根据输入触发相应的命令序列。
/// 实现了简单的连招系统和输入锁定机制。
/// </summary>
public class CommandManager : SerializedMonoBehaviour
{
    [Tooltip("绑定的实体角色，自动获取")]
    public IEntity Entity;
    
    [Tooltip("单个命令示例（用于测试）")]
    public ICommand singleCommand;
    
    [Tooltip("命令列表（用于连招测试）")]
    public List<ICommand> commands;
    
    // 命令调用器，负责按顺序执行命令列表
    private readonly CommandInvoker commandInvoker = new();
    
    // 标志位：当前是否正在执行命令序列
    // 用于防止在动作播放期间重复触发输入，保证动作完整性
    private bool isCommandExecuting;

    private void Start()
    {
        // 自动获取挂载在同一 GameObject 上的 IEntity 组件
        Entity = GetComponent<IEntity>();
        
        // 创建一个单独的攻击命令
        singleCommand = HeroCommand.Create<AttackCommand>(Entity);

        // 创建一个命令序列（连招）：攻击 -> 旋转 -> 跳跃
        commands = new List<ICommand>
        {
            HeroCommand.Create<AttackCommand>(Entity),
            HeroCommand.Create<SpinCommand>(Entity),
            HeroCommand.Create<JumpCommand>(Entity)
        };
    }

    /// <summary>
    /// 异步执行命令列表。
    /// 设置标志位，调用 Invoker，并在完成后重置标志位。
    /// </summary>
    private async Task ExecuteCommand(List<ICommand> commands)
    {
        isCommandExecuting = true; // 锁定输入
        await commandInvoker.ExecuteCommand(commands); // 等待所有命令执行完毕
        isCommandExecuting = false; // 解锁输入
    }

    private void Update()
    {
        // 如果正在执行命令序列，则忽略新的输入（简单的输入锁定策略）
        if (isCommandExecuting) return;
        
        // 按下键盘 "1" 键：执行单个攻击命令
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            ExecuteCommand(new List<ICommand> { singleCommand });
        }
        
        // 按下键盘 "2" 键：执行完整的连招命令序列
        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            ExecuteCommand(commands);
        }
    }
}

/// <summary>
/// 命令调用器。
/// 纯粹的逻辑类，负责按顺序串行执行一组命令。
/// </summary>
public class CommandInvoker
{
    /// <summary>
    /// 串行执行命令列表。
    /// 使用 await 确保上一个命令完全结束（包括动画等待）后，再执行下一个。
    /// </summary>
    /// <param name="commands">要执行的命令列表</param>
    public async Task ExecuteCommand(List<ICommand> commands)
    {
        foreach (var command in commands)
        {
            // 等待当前命令的异步任务完成
            // 这使得连招具有节奏感，不会出现动作重叠
            await command.Execute();
        }
    }
}