// rea decompile_all
// name: FUN_1800153c0
// address: 0x1800153c0
// body: available
// range: 0x1800153c0-0x1800157f6 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_1800153c0(longlong param_1,undefined4 param_2,longlong *param_3)

{
  char cVar1;
  int iVar2;
  _String_val<std::_Simple_types<char>_> *p_Var3;
  undefined8 uVar4;
  HANDLE pvVar5;
  LPVOID pvVar6;
  double dVar7;
  undefined8 in_stack_ffffffffffffff78;
  undefined4 uVar8;
  undefined8 in_stack_ffffffffffffff80;
  longlong lVar9;
  undefined4 uVar10;
  DWORD local_60 [2];
  longlong local_58;
  longlong local_50;
  DWORD local_48;
  DWORD local_44;
  DWORD local_40;
  longlong local_38;
  longlong local_30;
  undefined4 local_28;
  longlong local_20;
  longlong local_18;
  longlong local_10;
  
  uVar10 = (undefined4)((ulonglong)in_stack_ffffffffffffff80 >> 0x20);
  uVar8 = (undefined4)((ulonglong)in_stack_ffffffffffffff78 >> 0x20);
  if (param_3 == (longlong *)0x0) {
    return 0xe0000001;
  }
  if ((int)param_3[2] != 0) {
    local_38 = (longlong)param_3 + 0x14;
    local_50 = -1;
    do {
      local_50 = local_50 + 1;
    } while (*(char *)(local_38 + local_50) != '\0');
    if (local_50 != 0) {
      local_28 = 0;
      local_60[0] = 0;
      dVar7 = (double)*(uint *)(param_3 + 2) * 1.1 + 128.0;
      local_58 = 0;
      if ((9.223372036854776e+18 <= dVar7) &&
         (dVar7 = dVar7 - 9.223372036854776e+18, dVar7 < 9.223372036854776e+18)) {
        local_58 = -0x8000000000000000;
      }
      local_58 = (longlong)dVar7 + local_58;
      pvVar5 = FUN_18000ced0((LPCSTR)((longlong)param_3 + 0x14),local_58,local_60);
      param_3[1] = (longlong)pvVar5;
      *(undefined4 *)(param_3 + 2) = (undefined4)local_58;
      if (local_60[0] != 0) {
        cVar1 = HSlog_ShouldLog(4);
        if (cVar1 != '\0') {
          local_48 = GetLastError();
          local_30 = (longlong)param_3 + 0x14;
          p_Var3 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
          uVar4 = FUN_180003ec0(p_Var3);
          lVar9 = local_58;
          HSlog_LogPrint(4,
                         "[%s] [ModuId:%d] [%s@%d] Create file mapping, name=%s, size=%llu, error=%d"
                         ,uVar4,param_2,"CModuleSharedMemoryBase::CreateOpenMapping",0x124,local_30,
                         local_58,local_48);
          uVar10 = (undefined4)((ulonglong)lVar9 >> 0x20);
        }
        FUN_180015800(param_1,param_2,param_3);
        iVar2 = FUN_180015bd0(param_1,(char *)((longlong)param_3 + 0x14));
        if (iVar2 != 0) {
          return 0xe0000015;
        }
        pvVar5 = FUN_18000ced0((LPCSTR)((longlong)param_3 + 0x14),local_58,local_60);
        param_3[1] = (longlong)pvVar5;
        *(undefined4 *)(param_3 + 2) = (undefined4)local_58;
        if (local_60[0] != 0) {
          cVar1 = HSlog_ShouldLog(4);
          if (cVar1 != '\0') {
            local_40 = GetLastError();
            local_20 = (longlong)param_3 + 0x14;
            p_Var3 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
            uVar4 = FUN_180003ec0(p_Var3);
            HSlog_LogPrint(4,
                           "[%s] [ModuId:%d] [%s@%d] Create file mapping, name=%s, size=%llu, error=%d"
                           ,uVar4,param_2,"CModuleSharedMemoryBase::CreateOpenMapping",0x130,
                           local_20,local_58,local_40);
          }
          FUN_180015800(param_1,param_2,param_3);
          return 0xe0000015;
        }
      }
      pvVar6 = FUN_18000cfb0((HANDLE)param_3[1]);
      *param_3 = (longlong)pvVar6;
      if (*param_3 == 0) {
        cVar1 = HSlog_ShouldLog(4);
        if (cVar1 != '\0') {
          local_44 = GetLastError();
          local_10 = (longlong)param_3 + 0x14;
          p_Var3 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
          uVar4 = FUN_180003ec0(p_Var3);
          HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Map view of file failed, name=%s, sys error=%d"
                         ,uVar4,param_2,"CModuleSharedMemoryBase::CreateOpenMapping",0x13a,local_10,
                         CONCAT44(uVar10,local_44));
        }
        FUN_180015800(param_1,param_2,param_3);
        return 0xe0000015;
      }
      return 0;
    }
  }
  cVar1 = HSlog_ShouldLog(4);
  if (cVar1 != '\0') {
    local_18 = (longlong)param_3 + 0x14;
    p_Var3 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
    uVar4 = FUN_180003ec0(p_Var3);
    HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] CreateOpenMapping fail,size=%d, len=%d",uVar4,param_2
                   ,"CModuleSharedMemoryBase::CreateOpenMapping",0x119,
                   CONCAT44(uVar8,(int)param_3[2]),local_18);
  }
  return 0xe0000001;
}

