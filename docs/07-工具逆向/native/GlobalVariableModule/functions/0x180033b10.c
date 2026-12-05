// rea decompile_all
// name: FUN_180033b10
// address: 0x180033b10
// body: available
// range: 0x180033b10-0x180033e3f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined4
FUN_180033b10(longlong param_1,LPCSTR param_2,longlong *param_3,uint *param_4,uint *param_5)

{
  short sVar1;
  uint uVar2;
  char cVar3;
  _String_val<std::_Simple_types<char>_> *p_Var4;
  undefined8 uVar5;
  ulonglong uVar6;
  undefined1 *puVar7;
  undefined4 local_54;
  uint *local_48;
  HANDLE local_40;
  DWORD local_38;
  DWORD local_34;
  ulonglong local_30;
  longlong local_28;
  void *local_20;
  ulonglong local_18;
  
  local_54 = 0;
  if (param_2 == (LPCSTR)0x0) {
    return 0xe0000001;
  }
  local_40 = (HANDLE)0x0;
  local_48 = (uint *)0x0;
  local_40 = FUN_18000cf70(param_2);
  if (local_40 == (HANDLE)0x0) {
    cVar3 = HSlog_ShouldLog(4);
    if (cVar3 != '\0') {
      local_38 = GetLastError();
      p_Var4 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
      uVar5 = FUN_180003ec0(p_Var4);
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] get var image OpenFileMapping fail.[%lu]",uVar5,
                     *(undefined4 *)(param_1 + 0x48),"CVariableModuBase::CopyShareMemory",0xec3,
                     local_38);
    }
    local_54 = 0xe0000002;
  }
  else {
    local_48 = FUN_18000d000(local_40);
    if (local_48 == (uint *)0x0) {
      cVar3 = HSlog_ShouldLog(4);
      if (cVar3 != '\0') {
        local_34 = GetLastError();
        p_Var4 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
        uVar5 = FUN_180003ec0(p_Var4);
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] get var image MapViewOfFile fail.[%lu]",uVar5,
                       *(undefined4 *)(param_1 + 0x48),"CVariableModuBase::CopyShareMemory",0xecb,
                       local_34);
      }
      local_54 = 0xe0000002;
    }
    else {
      sVar1 = *(short *)((longlong)local_48 + 0xe);
      uVar2 = *local_48;
      if (*param_3 != 0) {
        if (*param_4 < uVar2) {
          local_20 = (void *)*param_3;
          operator_delete__(local_20);
          *param_3 = 0;
          *param_4 = 0;
        }
        else {
          local_30 = (ulonglong)*param_4;
          puVar7 = (undefined1 *)*param_3;
          for (uVar6 = local_30; uVar6 != 0; uVar6 = uVar6 - 1) {
            *puVar7 = 0;
            puVar7 = puVar7 + 1;
          }
        }
      }
      if (*param_3 == 0) {
        local_28 = thunk_FUN_1800502e4((ulonglong)uVar2);
        *param_3 = local_28;
        if (*param_3 == 0) {
          cVar3 = HSlog_ShouldLog(4);
          if (cVar3 != '\0') {
            p_Var4 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
            uVar5 = FUN_180003ec0(p_Var4);
            HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] get var image new ImageData fail.",uVar5,
                           *(undefined4 *)(param_1 + 0x48),"CVariableModuBase::CopyShareMemory",
                           0xee4);
          }
          local_54 = 0xe0000002;
          goto LAB_180033e24;
        }
        local_18 = (ulonglong)uVar2;
        puVar7 = (undefined1 *)*param_3;
        for (uVar6 = local_18; uVar6 != 0; uVar6 = uVar6 - 1) {
          *puVar7 = 0;
          puVar7 = puVar7 + 1;
        }
        *param_4 = uVar2;
      }
      memcpy_s((void *)*param_3,(ulonglong)uVar2,(void *)((longlong)local_48 + (longlong)sVar1),
               (ulonglong)uVar2);
      *param_5 = uVar2;
    }
  }
LAB_180033e24:
  FUN_18000d090((longlong *)&local_40,(longlong *)&local_48);
  return local_54;
}

