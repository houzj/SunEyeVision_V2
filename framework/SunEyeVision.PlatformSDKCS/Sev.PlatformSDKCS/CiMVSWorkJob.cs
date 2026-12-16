// CiMVSWorkJob 实现类 —— 按《CiMVSWorkJob能力映射证据表-20261216》重写（推倒重来，注入接口实现全部废弃）。
//
// 唯一依据：docs/05-框架架构/2026/12/16/CiMVSWorkJob能力映射证据表-20261216.md
// 原厂形态铁证（FUN_18061fc10:46/47）：handler 从全局单例取能力对象 + 虚表槽调用，无 this 注入。
// 本仓等价全局入口：SevPlatformHostBackend.Engine（SevPlatformHostBackend.cs:657，进程内唯一，无外部注入入口）。
//
// 铁律：
//   1) 只实现证据表 §3.1 明确列出、且 ISevPlatformHostBackend 接口真实存在的能力；
//   2) 其余一律 NotImplementedException("待补证：...")，绝不伪造成功；
//   3) §3.2 连续运行/停止/间隔 7 项：本仓 ProcessManager 实例在 ServerSDKManager.mProcessManager，
//      ServerSDKManager 非静态单例、无全局访问入口，故留缺口，禁止硬接；
//   4) 不定义 ISolutionBackend/IExecutionBackend/IParamBackend，构造不注入任何后端。
//
// 报文（证据表 §3.3）：按本仓 SevPlatformFrameCodec 约定解析 —— 首段为 atoi 命令号，
// '-' 之后为载荷，载荷按 '\t' / '\x1F' / '*' 分段；原厂 5 段报文差异待补证。
// 注：证据表 §3.1 中 `GetParamValue`/`GetUIParam`/`GetObjectLimits` 在接口里的真实名为
// TryGetParamValue/TryGetUIParam/TryGetObjectLimits（已 grep 确认），本类一律调用真实名。

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SunEyeVision.ServerCommand;

namespace SunEyeVision.PlatformSDKCS
{
    public sealed class CiMVSWorkJob : ICiMVSWorkJob
    {
        // 原厂错误码。
        private const int Ok = 0;
        private const int ParamInvalid = unchecked((int)0xE0000001);
        private const int NotEnabled = unchecked((int)0xE0000007);
        private const int InvalidRequest = unchecked((int)0xE0000109);
        private const int ProcedureNotFound = unchecked((int)0xE0000316);

        // 原厂形态：无注入构造，直接取全局单例能力。
        public CiMVSWorkJob()
        {
        }

        // =====================================================================
        // 报文解析（保留队员原有逻辑：atoi 命令号 + 分段载荷；跨程序集等价实现）
        // =====================================================================

        /// <summary>取帧正文：命令码后有效内容到首个 NUL 止，固定缓冲尾部 0 不算字段。</summary>
        private static string BodyOf(byte[] commandData, int dataLength)
        {
            if (commandData == null || dataLength <= 0 || dataLength > commandData.Length)
            {
                return null;
            }
            int end = Array.IndexOf(commandData, (byte)0, 0, dataLength);
            if (end < 0)
            {
                end = dataLength;
            }
            string frame = Encoding.UTF8.GetString(commandData, 0, end);
            int dash = frame.IndexOf('-');
            return dash < 0 ? string.Empty : frame.Substring(dash + 1);
        }

        private static string[] Split(string text, params char[] separators)
        {
            return text == null ? Array.Empty<string>() : text.Split(separators, StringSplitOptions.None);
        }

        private static bool TryUint(string text, out uint value)
        {
            return uint.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }

        private static bool TryInt(string text, out int value)
        {
            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }

        private static int Fail(bool backendResult)
        {
            return backendResult ? Ok : ParamInvalid;
        }

        /// <summary>证据表未列能力 / 无一手报文证据：停手补证，不伪造成功。</summary>
        private static NotImplementedException Missing(string command, string reason)
        {
            return new NotImplementedException("待补证：原厂命令 " + command + " " + reason);
        }

        private static NotImplementedException NoCapability(string command)
        {
            return new NotImplementedException(
                "待补证：命令 " + command + " 的能力未列入证据表 §3.1，ISevPlatformHostBackend 无可确认的全局能力入口");
        }

        /// <summary>证据表 §3.2 七项连续运行/停止/间隔的统一缺口说明。</summary>
        private static NotImplementedException NoGlobalEntry(string command)
        {
            return new NotImplementedException(
                "待补证：本仓 ProcessManager 无全局单例入口（命令 " + command +
                "，ProcessManager 实例在 ServerSDKManager.mProcessManager，ServerSDKManager 非静态单例）");
        }

        // =====================================================================
        // 方案类（证据表 §3.1）→ SevPlatformHostBackend.Engine.Try*Solution
        // =====================================================================

        public int ControlSaveSolution(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1082：本仓收发两端为「路径\t密码」两段；原厂 5 段报文差异待补证。
            string[] fields = Split(BodyOf(commandData, dataLength), '\t');
            if (fields.Length < 1 || string.IsNullOrEmpty(fields[0]))
            {
                int __r1 = ParamInvalid;
                if (__r1 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r1);
                }
                return __r1;
            }
            string password = fields.Length > 1 ? fields[1] : string.Empty;
            int __r2 = SevPlatformHostBackend.Engine.TrySaveSolution(fields[0], password) ? Ok : NotEnabled;
            if (__r2 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r2);
            }
            return __r2;
        }

        public int ControlLoadSolution(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1083：同 1082，「路径\t密码」两段。
            string[] fields = Split(BodyOf(commandData, dataLength), '\t');
            if (fields.Length < 1 || string.IsNullOrEmpty(fields[0]))
            {
                int __r3 = ParamInvalid;
                if (__r3 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r3);
                }
                return __r3;
            }
            string password = fields.Length > 1 ? fields[1] : string.Empty;
            int __r4 = SevPlatformHostBackend.Engine.TryLoadSolution(fields[0], password) ? Ok : NotEnabled;
            if (__r4 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r4);
            }
            return __r4;
        }

        public int ControlCloseSolution(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1084：原厂载荷为客户端类型，本仓关闭动作不区分类型；解析合法性后直接清对象图。
            if (BodyOf(commandData, dataLength) == null)
            {
                int __r5 = ParamInvalid;
                if (__r5 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r5);
                }
                return __r5;
            }
            int __r6 = SevPlatformHostBackend.Engine.TryCloseSolution() ? Ok : NotEnabled;
            if (__r6 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r6);
            }
            return __r6;
        }

        public int ControlSaveSolutionLocalhost(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1085：与 1082 共用 TrySaveSolution；两号位载荷差异待补证。
            string[] fields = Split(BodyOf(commandData, dataLength), '\t');
            if (fields.Length < 1 || string.IsNullOrEmpty(fields[0]))
            {
                int __r7 = ParamInvalid;
                if (__r7 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r7);
                }
                return __r7;
            }
            string password = fields.Length > 1 ? fields[1] : string.Empty;
            int __r8 = SevPlatformHostBackend.Engine.TrySaveSolution(fields[0], password) ? Ok : NotEnabled;
            if (__r8 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r8);
            }
            return __r8;
        }

        public int ControlLoadSolutionLocalhost(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1086：与 1083 共用 TryLoadSolution；两号位载荷差异待补证。
            string[] fields = Split(BodyOf(commandData, dataLength), '\t');
            if (fields.Length < 1 || string.IsNullOrEmpty(fields[0]))
            {
                int __r9 = ParamInvalid;
                if (__r9 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r9);
                }
                return __r9;
            }
            string password = fields.Length > 1 ? fields[1] : string.Empty;
            int __r10 = SevPlatformHostBackend.Engine.TryLoadSolution(fields[0], password) ? Ok : NotEnabled;
            if (__r10 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r10);
            }
            return __r10;
        }

        public int ControlGetSolutionFilePath(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1087：四参接口无 out，写回缓冲布局待补证；仅以读到真实路径为成功判据。
            if (BodyOf(commandData, dataLength) == null)
            {
                int __r11 = ParamInvalid;
                if (__r11 != Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r11);
                }
                // 数据应答待接线层按Engine结果生成（成功时 response 保持 null）
                return __r11;
            }
            int __r12 = SevPlatformHostBackend.Engine.TryGetSolutionPath(out string path, out string _) && !string.IsNullOrEmpty(path) ? Ok : NotEnabled;
            if (__r12 != Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r12);
            }
            // 数据应答待接线层按Engine结果生成（成功时 response 保持 null）
            return __r12;
        }

        public int ControlCheckSolutionVersion(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1017：载荷「路径\t密码」；版本结构写回偏移待补证。
            string[] fields = Split(BodyOf(commandData, dataLength), '\t');
            if (fields.Length < 1 || string.IsNullOrEmpty(fields[0]))
            {
                int __r13 = ParamInvalid;
                if (__r13 != Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r13);
                }
                // 数据应答待接线层按Engine结果生成（成功时 response 保持 null）
                return __r13;
            }
            string password = fields.Length > 1 ? fields[1] : string.Empty;
            int __r14 = SevPlatformHostBackend.Engine.TryGetSolutionVersion(fields[0], out string targetVersion, out string _) && !string.IsNullOrEmpty(targetVersion) ? Ok : NotEnabled;
            if (__r14 != Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r14);
            }
            // 数据应答待接线层按Engine结果生成（成功时 response 保持 null）
            return __r14;
        }

        public int ClientLightSaveSol(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1108：轻保存到当前方案路径。
            if (BodyOf(commandData, dataLength) == null)
            {
                int __r15 = ParamInvalid;
                if (__r15 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r15);
                }
                return __r15;
            }
            int __r16 = SevPlatformHostBackend.Engine.TryLightSaveSolution() ? Ok : NotEnabled;
            if (__r16 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r16);
            }
            return __r16;
        }

        // =====================================================================
        // 参数类（证据表 §3.1）→ TryGetParamValue / SetParamValue / TryGetUIParam /
        //                         SetUIParam / ClearUIParams / DeleteUIParam / TryGetObjectLimits
        // =====================================================================

        public int ControlModuAlgParamDeal(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1016："{模块ID}-Set*{名}*{值}" / "{模块ID}-Get*{名}*{缓冲长}"。
            string body = BodyOf(commandData, dataLength);
            int dash = body == null ? -1 : body.IndexOf('-');
            if (dash <= 0 || !TryUint(body.Substring(0, dash), out uint moduleId))
            {
                int __r17 = InvalidRequest;
                if (__r17 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r17);
                }
                return __r17;
            }
            string tail = body.Substring(dash + 1);
            bool isWrite = tail.StartsWith("Set*", StringComparison.Ordinal);
            bool isRead = tail.StartsWith("Get*", StringComparison.Ordinal);
            if (!isWrite && !isRead)
            {
                int __r18 = InvalidRequest;
                if (__r18 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r18);
                }
                return __r18;
            }
            string[] fields = tail.Substring(4).Split('*');
            if (fields.Length < 2 || string.IsNullOrEmpty(fields[0]))
            {
                int __r19 = InvalidRequest;
                if (__r19 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r19);
                }
                return __r19;
            }
            if (isWrite)
            {
                int __r20 = Fail(SevPlatformHostBackend.Engine.SetParamValue(moduleId, fields[0], fields[1]));
                if (__r20 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r20);
                }
                return __r20;
            }
            int __r21 = SevPlatformHostBackend.Engine.TryGetParamValue(moduleId, fields[0], out string value) && value != null ? Ok : ParamInvalid;
            if (__r21 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r21);
            }
            return __r21;
        }

        public int DeleteUiParamByKey(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1071："{模块ID}\x1F{键}"。
            string[] fields = Split(BodyOf(commandData, dataLength), '\x1F', '\t');
            if (fields.Length < 2 || !TryUint(fields[0], out uint moduleId) || string.IsNullOrEmpty(fields[1]))
            {
                int __r22 = InvalidRequest;
                if (__r22 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r22);
                }
                return __r22;
            }
            int __r23 = Fail(SevPlatformHostBackend.Engine.DeleteUIParam(moduleId, fields[1]));
            if (__r23 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r23);
            }
            return __r23;
        }

        public int ClientClearUiParamById(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1079：载荷=对象ID。
            if (!TryUint(BodyOf(commandData, dataLength)?.Trim(), out uint objectId))
            {
                int __r24 = InvalidRequest;
                if (__r24 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r24);
                }
                return __r24;
            }
            int __r25 = Fail(SevPlatformHostBackend.Engine.ClearUIParams(objectId));
            if (__r25 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r25);
            }
            return __r25;
        }

        public int IsUiParamExist(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1145："{模块ID}\x1F{键}"，以 TryGetUIParam 读到真实值判存在。
            string[] fields = Split(BodyOf(commandData, dataLength), '\x1F', '\t');
            if (fields.Length < 2 || !TryUint(fields[0], out uint moduleId) || string.IsNullOrEmpty(fields[1]))
            {
                int __r26 = InvalidRequest;
                if (__r26 != Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r26);
                }
                return __r26;
            }
            int __r27 = SevPlatformHostBackend.Engine.TryGetUIParam(moduleId, fields[1], out byte[] value) && value != null ? Ok : ParamInvalid;
            if (__r27 != Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r27);
            }
            else
            {
                // 应答格式照 SevPlatformHost.cs:897-900 case 0：存在检查成功仅回 "OK"。
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            return __r27;
        }

        public int ClientGetObjectLimitCount(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1058：原厂报文只带命令码；回传缓冲布局待补证，仅以读到真实上限判成功。
            int __r28 = SevPlatformHostBackend.Engine.TryGetObjectLimits(out uint _, out uint _) ? Ok : ParamInvalid;
            if (__r28 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r28);
            }
            return __r28;
        }

        // =====================================================================
        // 动态参数（证据表 §3.1）
        // =====================================================================

        public int ClientAddDynamicParam(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            string[] fields = Split(BodyOf(commandData, dataLength), '\t', '-');
            if (fields.Length < 2 || !TryUint(fields[0], out uint objectId) || string.IsNullOrEmpty(fields[1]))
            {
                int __r29 = InvalidRequest; // 待补证：字段口径
                if (__r29 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r29);
                }
                return __r29;
            }
            int __r30 = Fail(SevPlatformHostBackend.Engine.TryAddDynamicParam(objectId, fields[1]));
            if (__r30 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r30);
            }
            return __r30;
        }

        public int ClientModifyDynamicParam(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            string[] fields = Split(BodyOf(commandData, dataLength), '\t', '-');
            if (fields.Length < 3 || !TryUint(fields[0], out uint objectId))
            {
                int __r31 = InvalidRequest; // 待补证：字段口径
                if (__r31 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r31);
                }
                return __r31;
            }
            int __r32 = Fail(SevPlatformHostBackend.Engine.TryModifyDynamicParam(objectId, fields[1], fields[2]));
            if (__r32 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r32);
            }
            return __r32;
        }

        public int ClientDeleteDynamicParam(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            string[] fields = Split(BodyOf(commandData, dataLength), '\t', '-');
            if (fields.Length < 2 || !TryUint(fields[0], out uint objectId) || string.IsNullOrEmpty(fields[1]))
            {
                int __r33 = InvalidRequest; // 待补证：字段口径
                if (__r33 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r33);
                }
                return __r33;
            }
            int __r34 = Fail(SevPlatformHostBackend.Engine.TryDeleteDynamicParam(objectId, fields[1]));
            if (__r34 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r34);
            }
            return __r34;
        }

        public int ClientGetAllDynamicParam(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            if (!TryUint(BodyOf(commandData, dataLength)?.Trim(), out uint objectId))
            {
                int __r35 = InvalidRequest; // 待补证：字段口径
                if (__r35 != Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r35);
                }
                // 数据应答待接线层按Engine结果生成（成功时 response 保持 null）
                return __r35;
            }
            int __r36 = SevPlatformHostBackend.Engine.TryGetAllDynamicParam(objectId, out string[] _) ? Ok : ParamInvalid;
            if (__r36 != Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r36);
            }
            // 数据应答待接线层按Engine结果生成（成功时 response 保持 null）
            return __r36;
        }

        public int ClientSetDynamicParamRelation(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            string[] fields = Split(BodyOf(commandData, dataLength), '\t', '-');
            if (fields.Length < 4 || !TryUint(fields[0], out uint destId) || !TryUint(fields[2], out uint sourceId))
            {
                int __r37 = InvalidRequest; // 待补证：字段口径
                if (__r37 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r37);
                }
                return __r37;
            }
            int __r38 = Fail(SevPlatformHostBackend.Engine.TryAddDynamicParamRelation(destId, fields[1], sourceId, fields[3]));
            if (__r38 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r38);
            }
            return __r38;
        }

        public int ClientGetDynamicParamRelationByKey(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            string[] fields = Split(BodyOf(commandData, dataLength), '\t', '-');
            if (fields.Length < 2 || !TryUint(fields[0], out uint objectId) || string.IsNullOrEmpty(fields[1]))
            {
                int __r39 = InvalidRequest; // 待补证：字段口径
                if (__r39 != Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r39);
                }
                // 数据应答待接线层按Engine结果生成（成功时 response 保持 null）
                return __r39;
            }
            int __r40 = SevPlatformHostBackend.Engine.TryGetDynamicParamRelations(objectId, fields[1], out IList<KeyValuePair<uint, string>> _) ? Ok : ParamInvalid;
            if (__r40 != Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r40);
            }
            // 数据应答待接线层按Engine结果生成（成功时 response 保持 null）
            return __r40;
        }

        public int ClientDeleteDynamicParamRelation(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            string[] fields = Split(BodyOf(commandData, dataLength), '\t', '-');
            if (fields.Length < 4 || !TryUint(fields[0], out uint destId) || !TryUint(fields[2], out uint sourceId))
            {
                int __r41 = InvalidRequest; // 待补证：字段口径
                if (__r41 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r41);
                }
                return __r41;
            }
            int __r42 = Fail(SevPlatformHostBackend.Engine.TryDeleteDynamicParamRelation(destId, fields[1], sourceId, fields[3]));
            if (__r42 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r42);
            }
            return __r42;
        }

        // =====================================================================
        // 节点类（证据表 §3.1）
        // =====================================================================

        public int ControlAddOneModuleSync(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1020："{父类型}-{父ID}-{模块名}-{显示名}"。
            string[] fields = Split(BodyOf(commandData, dataLength), '-');
            if (fields.Length < 4 || !TryUint(fields[0], out uint parentNodeType)
                || !TryUint(fields[1], out uint parentId) || string.IsNullOrEmpty(fields[2]))
            {
                int __r43 = InvalidRequest;
                if (__r43 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r43);
                }
                return __r43;
            }
            int __r44 = SevPlatformHostBackend.Engine.TryCreateServerModule(parentId, parentNodeType, fields[2], fields[3], out uint _, out string _, out uint _) ? Ok : ParamInvalid;
            if (__r44 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r44);
            }
            return __r44;
        }

        public int ControlAddOneModuleWithProcId(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1019："{流程ID}-{模块名}"。
            string[] fields = Split(BodyOf(commandData, dataLength), '-');
            if (fields.Length < 2 || !TryUint(fields[0], out uint processId) || string.IsNullOrEmpty(fields[1]))
            {
                int __r45 = InvalidRequest;
                if (__r45 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r45);
                }
                return __r45;
            }
            int __r46 = Fail(SevPlatformHostBackend.Engine.TryAddServerModule(processId, fields[1], out uint _));
            if (__r46 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r46);
            }
            return __r46;
        }

        public int AddOneProcedure(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1025：按 1020 同族口径「父类型-父ID-名称」解析，方案根(1,10999)建流程，待补证。
            string[] fields = Split(BodyOf(commandData, dataLength), '-');
            if (fields.Length < 3 || !TryUint(fields[2], out uint processId) || string.IsNullOrEmpty(fields[1]))
            {
                int __r47 = InvalidRequest; // 待补证
                if (__r47 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r47);
                }
                return __r47;
            }
            int __r48 = Fail(SevPlatformHostBackend.Engine.TryAddModule(processId, fields[1], out uint _));
            if (__r48 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r48);
            }
            return __r48;
        }

        public int DeleteOneProcedure(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1026："none-{流程ID}"；删前判存在，不存在不伪造成功。
            string[] fields = Split(BodyOf(commandData, dataLength), '-');
            string idText = fields.Length >= 2 ? fields[1] : fields.Length == 1 ? fields[0] : null;
            if (!TryUint(idText, out uint processId))
            {
                int __r49 = InvalidRequest;
                if (__r49 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r49);
                }
                return __r49;
            }
            if (!SevPlatformHostBackend.Engine.TryGetNode(processId, out string _))
            {
                int __r50 = ParamInvalid; // 原厂 0xE0000316
                if (__r50 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r50);
                }
                return __r50;
            }
            SevPlatformHostBackend.Engine.DeleteNode(processId);
            int __r51 = Ok;
            if (__r51 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r51);
            }
            return __r51;
        }

        public int ControlDeleteGroupAndSons(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1044：载荷=组ID，后端 DeleteNode 已含子树/连线清理；字段口径待补证。
            if (!TryUint(BodyOf(commandData, dataLength)?.Trim(), out uint groupId))
            {
                int __r52 = InvalidRequest; // 待补证
                if (__r52 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r52);
                }
                return __r52;
            }
            if (!SevPlatformHostBackend.Engine.TryGetNode(groupId, out string _))
            {
                int __r53 = ParamInvalid;
                if (__r53 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r53);
                }
                return __r53;
            }
            SevPlatformHostBackend.Engine.DeleteNode(groupId);
            int __r54 = Ok;
            if (__r54 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r54);
            }
            return __r54;
        }

        public int ClientGetMultiModuConn(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1074："{id1},{id2}\t..."；应答照 AnswerModuleConnects（SevPlatformHost.cs:4912-4931）：
            // "OK-" + base64(UTF8("preId:nextId;..."))。
            string[] fields = Split(BodyOf(commandData, dataLength)?.Trim(), ',', '\t', '-');
            uint[] ids = new uint[fields.Length];
            for (int i = 0; i < fields.Length; i++)
            {
                if (!TryUint(fields[i], out ids[i]))
                {
                    int __r55 = InvalidRequest; // 待补证
                    if (__r55 != Ok)
                    {
                        response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r55);
                    }
                    return __r55;
                }
            }
            IList<(uint PreModuleId, uint NextModuleId)> edges = SevPlatformHostBackend.Engine.GetModuleConnects(ids);
            int __r56 = edges != null ? Ok : ParamInvalid;
            if (__r56 != Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r56);
            }
            else
            {
                StringBuilder edgeText = new StringBuilder();
                foreach ((uint preId, uint nextId) in edges)
                {
                    if (edgeText.Length > 0)
                    {
                        edgeText.Append(';');
                    }
                    edgeText.Append(preId.ToString(CultureInfo.InvariantCulture));
                    edgeText.Append(':');
                    edgeText.Append(nextId.ToString(CultureInfo.InvariantCulture));
                }
                string answer = "OK-" + Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(edgeText.ToString()));
                response = System.Text.Encoding.UTF8.GetBytes(answer);
            }
            return __r56;
        }

        public int ClientClearModuleHistoryResult(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1103：载荷=模块ID。
            if (!TryUint(BodyOf(commandData, dataLength)?.Trim(), out uint moduleId))
            {
                int __r57 = InvalidRequest; // 待补证
                if (__r57 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r57);
                }
                return __r57;
            }
            int __r58 = Fail(SevPlatformHostBackend.Engine.TryClearModuleResults(moduleId));
            if (__r58 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r58);
            }
            return __r58;
        }

        public int ModifySubInputName(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1154："{模块ID}\t{旧名}\t{新名}"。
            string[] fields = Split(BodyOf(commandData, dataLength), '\t', '-');
            if (fields.Length < 3 || !TryUint(fields[0], out uint moduleId))
            {
                int __r59 = InvalidRequest; // 待补证
                if (__r59 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r59);
                }
                return __r59;
            }
            int __r60 = Fail(SevPlatformHostBackend.Engine.TryRenameModuleInput(moduleId, fields[1], fields[2]));
            if (__r60 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r60);
            }
            return __r60;
        }

        public int ControlModuleConnect(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1005："{前ID}\t{后ID}"。
            string[] fields = Split(BodyOf(commandData, dataLength), '\t', '-');
            if (fields.Length < 2 || !TryUint(fields[0], out uint pre) || !TryUint(fields[1], out uint next))
            {
                int __r61 = InvalidRequest; // 待补证
                if (__r61 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r61);
                }
                return __r61;
            }
            int __r62 = Fail(SevPlatformHostBackend.Engine.ConnectModules(pre, next));
            if (__r62 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r62);
            }
            return __r62;
        }

        public int ControlModuleDisconnect(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1006：同 1005。
            string[] fields = Split(BodyOf(commandData, dataLength), '\t', '-');
            if (fields.Length < 2 || !TryUint(fields[0], out uint pre) || !TryUint(fields[1], out uint next))
            {
                int __r63 = InvalidRequest; // 待补证
                if (__r63 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r63);
                }
                return __r63;
            }
            int __r64 = Fail(SevPlatformHostBackend.Engine.DisconnectModules(pre, next));
            if (__r64 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r64);
            }
            return __r64;
        }

        public int CopyModuleParam_V320(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1040："{源ID}\t{目标ID}"，完整参数复制。
            string[] fields = Split(BodyOf(commandData, dataLength), '\t', '-');
            if (fields.Length < 2 || !TryUint(fields[0], out uint source) || !TryUint(fields[1], out uint dest))
            {
                int __r65 = InvalidRequest;
                if (__r65 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r65);
                }
                return __r65;
            }
            int __r66 = Fail(SevPlatformHostBackend.Engine.TryCopyModuleParams(source, dest, algorithmOnly: false));
            if (__r66 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r66);
            }
            return __r66;
        }

        public int ControlCopyModuleAlgParam(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1045："{源ID}\t{目标ID}"，仅算法参数。
            string[] fields = Split(BodyOf(commandData, dataLength), '\t', '-');
            if (fields.Length < 2 || !TryUint(fields[0], out uint source) || !TryUint(fields[1], out uint dest))
            {
                int __r67 = InvalidRequest;
                if (__r67 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r67);
                }
                return __r67;
            }
            int __r68 = Fail(SevPlatformHostBackend.Engine.TryCopyModuleParams(source, dest, algorithmOnly: true));
            if (__r68 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r68);
            }
            return __r68;
        }

        // =====================================================================
        // 流程运行参数（证据表 §3.1：TryGetProcStopOnNg / TrySetProcStopOnNg）
        // =====================================================================

        public int ControlSetRunParam(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            string[] fields = Split(BodyOf(commandData, dataLength), '\t', '-');
            if (fields.Length < 2 || !TryUint(fields[0], out uint processId) || !TryUint(fields[1], out uint action))
            {
                int __r69 = InvalidRequest; // 待补证：字段口径
                if (__r69 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r69);
                }
                return __r69;
            }
            int __r70 = Fail(SevPlatformHostBackend.Engine.TrySetProcStopOnNg(processId, action));
            if (__r70 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r70);
            }
            return __r70;
        }

        public int ControlSetRunParamByProcId(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            string[] fields = Split(BodyOf(commandData, dataLength), '\t', '-');
            if (fields.Length < 2 || !TryUint(fields[0], out uint processId) || !TryUint(fields[1], out uint action))
            {
                int __r71 = InvalidRequest; // 待补证：字段口径
                if (__r71 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r71);
                }
                return __r71;
            }
            int __r72 = Fail(SevPlatformHostBackend.Engine.TrySetProcStopOnNg(processId, action));
            if (__r72 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r72);
            }
            return __r72;
        }

        public int ControlGetRunParamByProcId(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            if (!TryUint(BodyOf(commandData, dataLength)?.Trim(), out uint processId))
            {
                int __r73 = InvalidRequest;
                if (__r73 != Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r73);
                }
                return __r73;
            }
            // 应答照 SevPlatformHost.cs:964-966：成功回 "OK"+action（停止 NG 动作）。
            bool got = SevPlatformHostBackend.Engine.TryGetProcStopOnNg(processId, out uint action);
            int __r74 = got ? Ok : ParamInvalid;
            if (__r74 != Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r74);
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK" + action.ToString(CultureInfo.InvariantCulture));
            }
            return __r74;
        }

        // =====================================================================
        // 执行类（证据表 §3.1：TryExecuteProcedure / GetProcedureIds / IsProcedureRunning）
        // 注：连续运行/停止/间隔 7 项见 §3.2，统一 NoGlobalEntry。
        // =====================================================================

        public int ControlExecuteOnce(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1003：无流程参数执行方案内全部流程；载荷可带单流程 ID（本仓扩展）。
            string[] fields = Split(BodyOf(commandData, dataLength), '\t', '-');
            if (fields.Length >= 2 && TryUint(fields[1], out uint onlyProcId) && onlyProcId != 0u)
            {
                int __r75 = ExecuteOne(onlyProcId);
                if (__r75 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r75);
                }
                return __r75;
            }
            uint[] ids = SevPlatformHostBackend.Engine.GetProcedureIds();
            if (ids == null || ids.Length == 0)
            {
                int __r76 = ProcedureNotFound;
                if (__r76 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r76);
                }
                return __r76;
            }
            int failed = 0;
            foreach (uint id in ids)
            {
                // 每个流程走完整执行链（闸/状态/结果回灌/完成释放），与单流程 ExecuteOne 同语义。
                if (ExecuteOne(id) != Ok)
                {
                    failed++;
                }
            }
            if (failed == ids.Length)
            {
                int __r77 = ProcedureNotFound;
                if (__r77 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r77);
                }
                return __r77;
            }
            int __r78 = failed == 0 ? Ok : ParamInvalid;
            if (__r78 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r78);
            }
            return __r78;
        }

        public int ControlExecuteOnceByProcId(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1030："{命令号}-{流程ID}"。
            string[] fields = Split(BodyOf(commandData, dataLength), '\t', '-');
            if (fields.Length < 1 || !TryUint(fields[fields.Length >= 2 ? 1 : 0], out uint processId) || processId == 0u)
            {
                int __r79 = ParamInvalid;
                if (__r79 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r79);
                }
                return __r79;
            }
            int __r80 = ExecuteOne(processId);
            if (__r80 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r80);
            }
            return __r80;
        }

        public int ControlExecuteOnceByProcIdWithCount(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1053："{流程ID}\t{次数}"（首段命令号已由 BodyOf 裁剪）。
            string[] fields = Split(BodyOf(commandData, dataLength), '\t', '-');
            if (fields.Length < 1 || !TryUint(fields[0], out uint procId) || procId == 0u)
            {
                int __r81 = ParamInvalid;
                if (__r81 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r81);
                }
                return __r81;
            }
            uint count = 1u;
            if (fields.Length >= 2 && !TryUint(fields[1], out count))
            {
                int __r82 = ParamInvalid;
                if (__r82 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r82);
                }
                return __r82;
            }
            if (count == 0u)
            {
                int __r83 = ParamInvalid;
                if (__r83 == Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("OK");
                }
                else
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r83);
                }
                return __r83;
            }
            for (uint i = 0u; i < count; i++)
            {
                int code = ExecuteOne(procId);
                if (code != Ok)
                {
                    int __r84 = code;
                    if (__r84 == Ok)
                    {
                        response = System.Text.Encoding.UTF8.GetBytes("OK");
                    }
                    else
                    {
                        response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r84);
                    }
                    return __r84;
                }
            }
            int __r85 = Ok;
            if (__r85 == Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK");
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r85);
            }
            return __r85;
        }

        public int GetProcedureStatus(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
        {
            response = null;
            // 1054：报文 "%d-%d"，应答 "OK-"+workStatus（SevPlatformHost.cs:433-438）。
            // 细粒度 nWorkStatus 待补证：暂以 IsProcedureRunning 得忙=1/闲=0。
            string[] fields = Split(BodyOf(commandData, dataLength), '\t', '-');
            if (fields.Length < 1 || !TryUint(fields[fields.Length >= 2 ? 1 : 0], out uint processId) || processId == 0u)
            {
                int __r86 = ParamInvalid;
                if (__r86 != Ok)
                {
                    response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r86);
                }
                return __r86;
            }
            bool running = SevPlatformHostBackend.Engine.IsProcedureRunning(processId);
            int __r87 = Ok;
            if (__r87 != Ok)
            {
                response = System.Text.Encoding.UTF8.GetBytes("Err*" + __r87);
            }
            else
            {
                response = System.Text.Encoding.UTF8.GetBytes("OK-" + (running ? "1" : "0"));
            }
            return __r87;
        }

        private int ExecuteOne(uint procId)
        {
            // 走本仓完整执行链 SevPlatformHost.ExecuteProcedure（含 ExecutionGate 互斥、
            // SetProcessWorkStatus 状态推送、BroadcastExecutionResult 结果回灌、ReportIdle 完成释放），
            // 而不是裸调 TryExecuteProcedure——那会丢掉这四件事，导致执行后界面不更新/图像链错位。
            // 返回码：本仓 Ok=0 原样透传；负错误码归一为 ProcedureNotFound（不伪造成功）。
            int code = SevPlatformHost.ExecuteProcedure(procId);
            return code == 0 ? Ok : ProcedureNotFound;
        }

        // =====================================================================
        // 证据表 §3.2：连续运行 / 停止 / 间隔 7 项 —— 无全局入口，留缺口
        // =====================================================================

        public int ControlContineExecuteStart(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoGlobalEntry("1007 ControlContineExecuteStart");

        public int ControlContineExecuteStartByProcId(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoGlobalEntry("1031 ControlContineExecuteStartByProcId");

        public int ControlStopExecute(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoGlobalEntry("1008 ControlStopExecute");

        public int ControlStopExecuteByProcId(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoGlobalEntry("1032 ControlStopExecuteByProcId");

        public int ControlSetContineExecuteTimeGap(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoGlobalEntry("1009 ControlSetContineExecuteTimeGap");

        public int ControlSetContineExecuteTimeGapByProcId(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoGlobalEntry("1033 ControlSetContineExecuteTimeGapByProcId");

        public int ControlGetContineExecuteTimeGapByProcId(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoGlobalEntry("1036 ControlGetContineExecuteTimeGapByProcId");

        // =====================================================================
        // 其余命令：证据表未列本仓能力，一律 NotImplementedException（绝不伪造成功）
        // =====================================================================

        public int AddContainerRelateModule(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1156 AddContainerRelateModule");
        public int ClearProcOutputFilter(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1101 ClearProcOutputFilter");
        public int ClientCheckCurrentSolModify(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1078 ClientCheckCurrentSolModify");
        public int ClientDeleteDynamicRelateUserData(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw Missing("1143 ClientDeleteDynamicRelateUserData", "动态关联用户数据表本仓未迁入");
        public int ClientDeleteProcOutputFilter(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1100 ClientDeleteProcOutputFilter");
        public int ClientExportModuleData(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1068 ClientExportModuleData");
        public int ClientExportMultiModuleData(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1072 ClientExportMultiModuleData");
        public int ClientGetAutoSaveSolInfo(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1106 ClientGetAutoSaveSolInfo");
        public int ClientGetDynamicRunParamValue(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw Missing("1137 ClientGetDynamicRunParamValue", "动态运行参数值存储本仓未迁入");
        public int ClientGetModuleIdByDisplayName(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1057 ClientGetModuleIdByDisplayName");
        public int ClientGetMultiModuSub(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw Missing("1075 ClientGetMultiModuSub", "订阅项类型属 PlatformSDKCS，能力未列入证据表 §3.1");
        public int ClientGetOneModuleInfo(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1144 ClientGetOneModuleInfo");
        public int ClientGetProcOutputFilter(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1099 ClientGetProcOutputFilter");
        public int ClientImportMultiModuleData(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1073 ClientImportMultiModuleData");
        public int ClientQueryIoBeSub(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw Missing("1081 ClientQueryIoBeSub", "按参数反查订阅的查询本仓未迁入");
        public int ClientSetAutoSaveSolInfo(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1107 ClientSetAutoSaveSolInfo");
        public int ClientSetDynamicRunParamValue(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw Missing("1136 ClientSetDynamicRunParamValue", "动态运行参数值存储本仓未迁入");
        public int ClientSetProcOutputFilter(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1098 ClientSetProcOutputFilter");
        public int ClientSetServerReadyEvent(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1051 ClientSetServerReadyEvent");
        public int CloseSingleCommandDealer(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1004 CloseSingleCommandDealer");
        public int ControlExportGroupLocalhost(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1091 ControlExportGroupLocalhost");
        public int ControlExportMultiProcLocal(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1114 ControlExportMultiProcLocal");
        public int ControlExportProcedureLocalhost(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1095 ControlExportProcedureLocalhost");
        public int ControlGetAllGlobalModules(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1076 ControlGetAllGlobalModules");
        public int ControlGetAllProcedure(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1028 ControlGetAllProcedure");
        public int ControlGetAutoLoadSolu(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1024 ControlGetAutoLoadSolu");
        public int ControlGetModulesByProcId(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1029 ControlGetModulesByProcId");
        public int ControlGetModulesList(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1015 ControlGetModulesList");
        public int ControlGetPlatformInfo(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1022 ControlGetPlatformInfo");
        public int ControlGetProxyTempPath(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1090 ControlGetProxyTempPath");
        public int ControlGetServerProcessor(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1088 ControlGetServerProcessor");
        public int ControlGetSoluProgress(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1014 ControlGetSoluProgress");
        public int ControlGetTakeOverState(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1021 ControlGetTakeOverState");
        public int ControlImportGroupLocalhost(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1092 ControlImportGroupLocalhost");
        public int ControlImportMultiProcLocal(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1115 ControlImportMultiProcLocal");
        public int ControlImportProcedureLocalhost(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1097 ControlImportProcedureLocalhost");
        public int ControlRegisterCommandDealer(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1001 ControlRegisterCommandDealer");
        public int ControlReleaseExportGroSharedMem(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1093 ControlReleaseExportGroSharedMem");
        public int ControlReleaseExportProceSharedMem(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1096 ControlReleaseExportProceSharedMem");
        public int ControlReleaseSaveSolSharedMem(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1089 ControlReleaseSaveSolSharedMem");
        public int ControlResetModuleAlgParam(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1049 ControlResetModuleAlgParam（TryResetModuleParams 未列入证据表 §3.1）");
        public int ControlSetAutoLoadSolu(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1023 ControlSetAutoLoadSolu");
        public int ControlSetMaxModuleCount(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1010 ControlSetMaxModuleCount");
        public int ControlUnRegisterCommandDealer(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1002 ControlUnRegisterCommandDealer");
        public int GetAllProcedureShieldState(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1104 GetAllProcedureShieldState");
        public int GetContainerRelateModuleInfo(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1157 GetContainerRelateModuleInfo（TryGetContainerRelateModule 未列入证据表 §3.1）");
        public int GetDongleSeries(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1160 GetDongleSeries");
        public int GetModuleListByType(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1035 GetModuleListByType");
        public int GetModuleState(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1039 GetModuleState");
        public int GetMultiModuleLoadState(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1142 GetMultiModuleLoadState");
        public int GetMultiModuleState(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1105 GetMultiModuleState");
        public int GetProcRunPolicy(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1042 GetProcRunPolicy");
        public int GetProcedureShieldGlobalCtrl(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1037 GetProcedureShieldGlobalCtrl");
        public int GetProxyP2PAddr(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1121 GetProxyP2PAddr");
        public int GetSaveImageModuleBigfile(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1164 GetSaveImageModuleBigfile");
        public int ModifyRegisterPwd(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1120 ModifyRegisterPwd");
        public int NotifyClientLoadSolFinish(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1094 NotifyClientLoadSolFinish");
        public int SelfExecuteCommandDealer(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1013 SelfExecuteCommandDealer");
        public int SetCurrentSolModifyFlag(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1080 SetCurrentSolModifyFlag");
        public int SetModuleDisplayName(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1018 SetModuleDisplayName");
        public int SetModuleState(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1038 SetModuleState");
        public int SetNewRegisterPwd(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1119 SetNewRegisterPwd");
        public int SetNoneReportModuResult(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1077 SetNoneReportModuResult");
        public int SetProcRunPolicy(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1041 SetProcRunPolicy");
        public int SetProcedureName(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1027 SetProcedureName");
        public int SetProcedureShieldGlobalCtrl(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1034 SetProcedureShieldGlobalCtrl");
        public int SetReportModuResult(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1066 SetReportModuResult");
        public int SetReportModuResult_V42(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1122 SetReportModuResult_V42");
        public int SetSaveImageModuleBigfile(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1163 SetSaveImageModuleBigfile");
        public int SubPubConnectCommandDealerEx(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1011 SubPubConnectCommandDealerEx");
        public int SubPubDisconnectCommandDealerEx(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw NoCapability("1012 SubPubDisconnectCommandDealerEx");
        public int TransmitSdk2ProxyMsgNoReply(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw Missing("1046/1047/1048/1070/1110/1116/1117/1147/1167 TransmitSdk2ProxyMsgNoReply",
                "聚合转发含多条子命令；全局变量绑定子命令（SetParamBinding/DeleteParamBinding）未列入证据表 §3.1，禁止逐条臆造");
        public int TransmitSdk2ProxyMsgWithReply(object context, object param2, byte[] commandData, int dataLength, out byte[] response)
            => throw Missing("1050/1067/1118/... TransmitSdk2ProxyMsgWithReply",
                "聚合转发含多条子命令；GetParamBindings 等子命令未列入证据表 §3.1，禁止逐条臆造");
    }
}
