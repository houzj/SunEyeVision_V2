using System;
using System.Collections;
using System.Collections.Generic;

namespace SunEyeVision.Controls.Interface;

public interface ISevModuleSet : ISevFrameBase, IParent, IChildren, IDisposable
{
	bool IsForbidden { get; set; }

	uint UnReadyModuleID { get; }

	string UnReadyModuleName { get; }

	ISevModule LocalVariablModule { get; }

	IList CommentSource { get; }

	object ProcedurePaste(object copyInfos);

	string ExportFile(string path = null, string passWord = null, bool isExportAs = false, string initDir = null);

	void CopyProcedure();

	List<string> GetAllDynamicParam();

	ISevModule AddLocalVariableModule();

	/// <summary>
	/// 按模块名在当前容器下创建模块（原厂工具箱拖入时由包内 <c>{Info}Cs.dll</c> 的类型构造完成，
	/// 本产品的模块类统一在框架层，因此由容器提供同一入口）。返回已挂到本容器的模块。
	/// </summary>
	ISevModule AddModuleByName(string moduleName);

	void AddCommentSource(object source);

	void UpdateCommentSource(object source);

	void DeleteCommentSource(string name = null);
}
