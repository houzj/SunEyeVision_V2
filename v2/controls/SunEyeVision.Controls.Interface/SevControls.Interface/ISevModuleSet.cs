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

	void AddCommentSource(object source);

	void UpdateCommentSource(object source);

	void DeleteCommentSource(string name = null);
}
