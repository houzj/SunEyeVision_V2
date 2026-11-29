// 证据片段：原厂「复制参数 / 粘贴参数」的客户端实现
// 来源程序集：C:\Program Files\VisionMaster4.4.0\Applications\myLibs\VM.Core.dll
//   sha256 = 6dcbef2e09ef475053a9f5bcc98eabe9294b14db22c1009196ab1a36976a4281
//   assembly = VM.Core 1.0.0.0, MVID = 8faacad1-2b5d-43c6-be7c-cab1038dc3ba
// 反编译工具：ilspycmd 11.2.0.10050（-t VM.Core.VmModule），2026-11-30 取
// 说明：只保留与「参数粘贴语义」相关的方法体，其他成员未收录。

namespace VM.Core;

public partial class VmModule
{
    /// <summary>
    /// 复制参数
    /// </summary>
    /// <returns></returns>
    public bool PasteParam(object copyInfo)
    {
        try
        {
            string sub = (string)copyInfo;
            object obj = VmSolution.Instance[sub];
            if (obj is VmModule vmModule)
            {
                // 源与目标必须是同一模块类型（StrModuleName 相同），否则直接失败。
                if (vmModule.StrModuleName != StrModuleName)
                {
                    return false;
                }
                if (vmModule == this)
                {
                    return false;
                }
                object moduleAllParams = GetModuleAllParams();
                string displayName = AppLocalizationService.GetLang("Lang_Edit") + FullName + AppLocalizationService.GetLang("Tab_Params");
                // 一次粘贴 = 一个参数撤销操作（ParamUnRedoOperation，携带旧参数快照）。
                Ioc.Get<IUnRedoService>()?.Register(new ParamUnRedoOperation(Param_Redo, Param_Undo, Param_Update, new UnRedo_ParamsData
                {
                    ModuleFullName = FullName,
                    OldParamList = moduleAllParams,
                    NewParamList = null
                }), displayName);
                // 真正复制走服务端模块管理器：只复制算法参数，不动拓扑/位置/名称。
                ServerSDKManager.serverSDKManager.mModuleManager.CopyModuleAlgParam(vmModule.ID, ID);
                Dictionary<object, object> dictionary = new Dictionary<object, object>();
                dictionary.Add(vmModule, this);
                if (vmModule.Params.Data != null)
                {
                    // 源参数树有绑定时，同步到目标（绑定重定向规则在参数树实现里）。
                    (vmModule.Params.Data as IUpdateItemRoot)?.UpdateSingleParamBind(vmModule, this);
                }
                return true;
            }
        }
        catch (VmException)
        {
        }
        return false;
    }
}
