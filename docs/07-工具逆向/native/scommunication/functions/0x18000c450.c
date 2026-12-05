// rea decompile_all
// name: FUN_18000c450
// address: 0x18000c450
// body: available
// range: 0x18000c450-0x18000c750 inclusive
// range: 0x18000c76f-0x18000c79b inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18000c5be to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x18000c68e to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x00018000c60a) */
/* WARNING: Removing unreachable block (ram,0x00018000c53a) */
/* WARNING: Type propagation algorithm not settling */

ulonglong * FUN_18000c450(ulonglong *param_1,LPCSTR param_2)

{
  WCHAR WVar1;
  undefined1 auVar2 [16];
  ulonglong uVar3;
  char cVar4;
  int cchWideChar;
  __uint64 _Var5;
  LPWSTR lpWideCharStr;
  undefined2 *puVar6;
  undefined2 *puVar7;
  undefined2 *puVar8;
  ulonglong uVar9;
  undefined1 auStackY_d8 [32];
  undefined8 local_a0 [2];
  ulonglong local_90;
  ulonglong local_88;
  undefined8 local_80 [2];
  ulonglong local_70;
  ulonglong local_68;
  undefined4 local_60;
  undefined8 local_58;
  ulonglong local_50 [2];
  ulonglong local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_58 = 0xfffffffffffffffe;
  local_30 = DAT_18001c000 ^ (ulonglong)auStackY_d8;
  local_60 = 0;
  if (param_2 == (LPCSTR)0x0) {
    param_1[3] = 7;
    param_1[2] = 0;
    *(undefined2 *)param_1 = 0;
    FUN_18000c370(param_1,&DAT_180010978,0);
  }
  else {
    local_38 = 7;
    local_40 = 0;
    local_50[0]._0_2_ = 0;
    FUN_18000c370(local_50,&DAT_180010978,0);
    uVar9 = 0xffffffffffffffff;
    cchWideChar = MultiByteToWideChar(0xfde9,0,param_2,-1,(LPWSTR)0x0,0);
    uVar3 = local_40;
    if (cchWideChar == 0) {
      local_88 = 7;
      local_90 = 0;
      local_a0[0]._0_2_ = 0;
      uVar9 = local_40;
      cVar4 = FUN_18000c2f0(local_a0,local_40);
      if (cVar4 != '\0') {
        puVar7 = (undefined2 *)local_50;
        if (7 < local_38) {
          puVar7 = (undefined2 *)CONCAT62(local_50[0]._2_6_,(undefined2)local_50[0]);
        }
        puVar8 = (undefined2 *)CONCAT62(local_a0[0]._2_6_,(undefined2)local_a0[0]);
        puVar6 = (undefined2 *)local_a0;
        if (7 < local_88) {
          puVar6 = puVar8;
        }
        if (uVar3 != 0) {
          memcpy(puVar6,puVar7,uVar3 * 2);
          puVar8 = (undefined2 *)CONCAT62(local_a0[0]._2_6_,(undefined2)local_a0[0]);
        }
        puVar7 = (undefined2 *)local_a0;
        if (7 < local_88) {
          puVar7 = puVar8;
        }
        local_90 = uVar9;
        puVar7[uVar3] = 0;
      }
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_a0,(ThrowInfo *)&DAT_180015ac8);
    }
    auVar2._8_8_ = 0;
    auVar2._0_8_ = (longlong)cchWideChar;
    _Var5 = SUB168(ZEXT816(2) * auVar2,0);
    if (SUB168(ZEXT816(2) * auVar2,8) != 0) {
      _Var5 = 0xffffffffffffffff;
    }
    lpWideCharStr = (LPWSTR)thunk_FUN_18000cd1c(_Var5);
    uVar3 = local_40;
    if (lpWideCharStr == (LPWSTR)0x0) {
      local_68 = 7;
      local_70 = 0;
      local_80[0]._0_2_ = 0;
      cVar4 = FUN_18000c2f0(local_80,local_40);
      if (cVar4 != '\0') {
        puVar7 = (undefined2 *)local_50;
        if (7 < local_38) {
          puVar7 = (undefined2 *)CONCAT62(local_50[0]._2_6_,(undefined2)local_50[0]);
        }
        puVar8 = (undefined2 *)CONCAT62(local_80[0]._2_6_,(undefined2)local_80[0]);
        puVar6 = (undefined2 *)local_80;
        if (7 < local_68) {
          puVar6 = puVar8;
        }
        if (uVar3 != 0) {
          memcpy(puVar6,puVar7,uVar3 * 2);
          puVar8 = (undefined2 *)CONCAT62(local_80[0]._2_6_,(undefined2)local_80[0]);
        }
        local_70 = uVar3;
        puVar7 = (undefined2 *)local_80;
        if (7 < local_68) {
          puVar7 = puVar8;
        }
        puVar7[uVar3] = 0;
      }
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_80,(ThrowInfo *)&DAT_180015ac8);
    }
    MultiByteToWideChar(0xfde9,0,param_2,-1,lpWideCharStr,cchWideChar);
    lpWideCharStr[(longlong)cchWideChar - 1] = L'\0';
    WVar1 = *lpWideCharStr;
    uVar3 = 0;
    while (WVar1 != L'\0') {
      uVar9 = uVar9 + 1;
      uVar3 = uVar9;
      WVar1 = lpWideCharStr[uVar9];
    }
    FUN_18000c370(local_50,lpWideCharStr,uVar3);
    operator_delete__(lpWideCharStr);
    param_1[3] = 7;
    param_1[2] = 0;
    *(undefined2 *)param_1 = 0;
    if (local_38 < 8) {
      if (local_40 + 1 != 0) {
        memmove(param_1,local_50,(local_40 + 1) * 2);
      }
    }
    else {
      *param_1 = CONCAT62(local_50[0]._2_6_,(undefined2)local_50[0]);
    }
    param_1[2] = local_40;
    param_1[3] = local_38;
  }
  return param_1;
}

