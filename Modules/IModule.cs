using MiniBox.CoreModels;

namespace MiniBox.Modules;

public interface IModule
{
    void SetUp(ModuleContext moduleContext);
    void TearDown(ModuleContext moduleContext);
    Task ExecuteAsync(ModuleContext moduleContext);
    
}