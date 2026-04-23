using System.Threading.Tasks;

/// <summary>
/// 命令接口。
/// 定义了所有可执行操作的标准契约。
/// 使用 Task 返回类型支持异步编程模式，允许非阻塞的操作执行。
/// </summary>
public interface ICommand
{
    /// <summary>
    /// 执行命令。
    /// 返回一个 Task，允许调用者等待操作完成。
    /// 这对于处理动画时长、网络请求或物理模拟等耗时操作非常有用。
    /// </summary>
    /// <returns>代表异步操作的任务</returns>
    Task Execute();
}