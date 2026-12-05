// rea decompile_all
// name: FUN_18002b2e0
// address: 0x18002b2e0
// body: available
// range: 0x18002b2e0-0x18002b520 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_18002b2e0(longlong param_1,char *param_2,void *param_3,int param_4,undefined4 param_5)

{
  char cVar1;
  int iVar2;
  undefined4 uVar3;
  _String_val<std::_Simple_types<char>_> *p_Var4;
  undefined8 uVar5;
  longlong lVar6;
  int *piVar7;
  void **ppvVar8;
  undefined1 auStackY_e8 [32];
  int local_b4;
  longlong local_b0;
  void *local_a8;
  int local_a0 [34];
  ulonglong local_18;
  
  local_18 = DAT_180067000 ^ (ulonglong)auStackY_e8;
  cVar1 = HSlog_ShouldLog(4);
  if (cVar1 != '\0') {
    p_Var4 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
    uVar5 = FUN_180003ec0(p_Var4);
    HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] set image start",uVar5,
                   *(undefined4 *)(param_1 + 0x48));
  }
  if ((param_3 == (void *)0x0) || (param_2 == (char *)0x0)) {
    uVar3 = 0xe0000001;
  }
  else {
    local_a8 = (void *)0x0;
    piVar7 = local_a0;
    for (lVar6 = 0x88; lVar6 != 0; lVar6 = lVar6 + -1) {
      *(undefined1 *)piVar7 = 0;
      piVar7 = (int *)((longlong)piVar7 + 1);
    }
    ppvVar8 = &local_a8;
    for (lVar6 = 0x90; lVar6 != 0; lVar6 = lVar6 + -1) {
      *(undefined1 *)ppvVar8 = 0;
      ppvVar8 = (void **)((longlong)ppvVar8 + 1);
    }
    local_b0 = 0;
    local_b4 = 0;
    FUN_180033e40(param_1,param_2,&local_b4);
    iVar2 = FUN_1800145c0(param_1 + 0x50,*(undefined4 *)(param_1 + 0x48),(longlong)param_4,
                          (longlong *)&local_a8,&local_b0,local_b4);
    if (((iVar2 == 0) && (local_a8 != (void *)0x0)) && (local_b0 != 0)) {
      memcpy_s(local_a8,(longlong)param_4,param_3,(longlong)param_4);
      local_a0[0] = param_4;
      uVar3 = VM_M_SetGlobalVarImageEx(*(undefined8 *)(param_1 + 8),param_2,param_5,&local_a8);
      cVar1 = HSlog_ShouldLog(4);
      if (cVar1 != '\0') {
        p_Var4 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
        uVar5 = FUN_180003ec0(p_Var4);
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] set image end",uVar5,
                       *(undefined4 *)(param_1 + 0x48));
      }
    }
    else {
      uVar3 = 0xe0000002;
    }
  }
  return uVar3;
}

