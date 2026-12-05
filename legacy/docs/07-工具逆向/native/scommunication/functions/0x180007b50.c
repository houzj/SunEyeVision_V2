// rea decompile_all
// name: FUN_180007b50
// address: 0x180007b50
// body: available
// range: 0x180007b50-0x180007c5e inclusive
// range: 0x180007c60-0x180008296 inclusive
// range: 0x180008298-0x18000829b inclusive
// range: 0x1800082a0-0x1800082c0 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180007c5a to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x180007ce1 to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x180007d32 to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x180007d82 to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x180007dd3 to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x180007e24 to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x180007e75 to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x180007ec6 to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x180007f17 to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x180007f68 to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x180007fb9 to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot 
// limitations_truncated: true; decompile-index.json keeps the complete list
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Type propagation algorithm not settling */

undefined8 FUN_180007b50(undefined8 param_1)

{
  DWORD DVar1;
  LPCWSTR lpLibFileName;
  HMODULE pHVar2;
  LPCSTR pCVar3;
  undefined1 auStack_d8 [32];
  uint local_b8;
  uint local_b4;
  uint local_b0;
  uint local_ac;
  uint local_a8;
  uint local_a4;
  uint local_a0;
  uint local_9c;
  uint local_98;
  uint local_94;
  uint local_90;
  uint local_8c;
  uint local_88 [3];
  uint local_7c;
  uint local_78;
  uint local_74;
  uint local_70;
  uint local_6c;
  uint local_68 [2];
  undefined8 local_60;
  undefined2 local_58;
  undefined6 uStack_56;
  undefined8 local_48;
  ulonglong local_40;
  undefined8 local_38;
  ulonglong local_30 [2];
  undefined8 local_20;
  ulonglong local_18;
  ulonglong local_10;
  
  local_38 = 0xfffffffffffffffe;
  local_10 = DAT_18001c000 ^ (ulonglong)auStack_d8;
  local_b8 = 0xe00000ff;
  local_60 = param_1;
  if (DAT_18001d6f0 == (HMODULE)0x0) {
    FUN_18000b0d0(local_30);
    FUN_180008390(local_30,"PCIEMQComm.dll",0xe);
    pCVar3 = (LPCSTR)local_30;
    if (0xf < local_18) {
      pCVar3 = (LPCSTR)CONCAT71(local_30[0]._1_7_,(CHAR)local_30[0]);
    }
    lpLibFileName = (LPCWSTR)FUN_18000c450((ulonglong *)&local_58,pCVar3);
    if (7 < *(ulonglong *)(lpLibFileName + 0xc)) {
      lpLibFileName = *(LPCWSTR *)lpLibFileName;
    }
    pHVar2 = LoadLibraryExW(lpLibFileName,(HANDLE)0x0,8);
    if (7 < local_40) {
      operator_delete((void *)CONCAT62(uStack_56,local_58));
    }
    local_40 = 7;
    local_48 = 0;
    local_58 = 0;
    DAT_18001d6f0 = pHVar2;
    if (pHVar2 == (HMODULE)0x0) {
      local_b8 = 0xe0000010;
      local_88[1] = 0xe0000010;
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_88 + 1,(ThrowInfo *)&DAT_180015928);
    }
    if (0xf < local_18) {
      operator_delete((void *)CONCAT71(local_30[0]._1_7_,(CHAR)local_30[0]));
    }
    local_18 = 0xf;
    local_20 = 0;
    local_30[0]._0_1_ = '\0';
  }
  if ((DAT_18001d6d0 == (FARPROC)0x0) &&
     (DAT_18001d6d0 = GetProcAddress(DAT_18001d6f0,"PCIE_MQ_Init"), DAT_18001d6d0 == (FARPROC)0x0))
  {
    DVar1 = GetLastError();
    local_b8 = DVar1 | 0x6d0000;
    local_ac = local_b8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_ac,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d708 == (FARPROC)0x0) &&
     (DAT_18001d708 = GetProcAddress(DAT_18001d6f0,"PCIE_MQ_Fini"), DAT_18001d708 == (FARPROC)0x0))
  {
    DVar1 = GetLastError();
    local_b8 = DVar1 | 0x760000;
    local_6c = local_b8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_6c,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d6e8 == (FARPROC)0x0) &&
     (DAT_18001d6e8 = GetProcAddress(DAT_18001d6f0,"PCIE_MQ_EnumDevs"),
     DAT_18001d6e8 == (FARPROC)0x0)) {
    DVar1 = GetLastError();
    local_b8 = DVar1 | 0x800000;
    local_a4 = local_b8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_a4,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d6e0 == (FARPROC)0x0) &&
     (DAT_18001d6e0 = GetProcAddress(DAT_18001d6f0,"PCIE_MQ_GetDevInfo"),
     DAT_18001d6e0 == (FARPROC)0x0)) {
    DVar1 = GetLastError();
    local_b8 = DVar1 | 0x8a0000;
    local_7c = local_b8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_7c,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d6d8 == (FARPROC)0x0) &&
     (DAT_18001d6d8 = GetProcAddress(DAT_18001d6f0,"PCIE_MQ_SetDevAliasName"),
     DAT_18001d6d8 == (FARPROC)0x0)) {
    DVar1 = GetLastError();
    local_b8 = DVar1 | 0x940000;
    local_9c = local_b8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_9c,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d6f8 == (FARPROC)0x0) &&
     (DAT_18001d6f8 = GetProcAddress(DAT_18001d6f0,"PCIE_MQ_Create"), DAT_18001d6f8 == (FARPROC)0x0)
     ) {
    DVar1 = GetLastError();
    local_b8 = DVar1 | 0x9e0000;
    local_70 = local_b8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_70,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d700 == (FARPROC)0x0) &&
     (DAT_18001d700 = GetProcAddress(DAT_18001d6f0,"PCIE_MQ_Close"), DAT_18001d700 == (FARPROC)0x0))
  {
    DVar1 = GetLastError();
    local_b8 = DVar1 | 0xa80000;
    local_94 = local_b8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_94,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d740 == (FARPROC)0x0) &&
     (DAT_18001d740 = GetProcAddress(DAT_18001d6f0,"PCIE_MQ_Bind"), DAT_18001d740 == (FARPROC)0x0))
  {
    DVar1 = GetLastError();
    local_b8 = DVar1 | 0xb20000;
    local_74 = local_b8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_74,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d720 == (FARPROC)0x0) &&
     (DAT_18001d720 = GetProcAddress(DAT_18001d6f0,"PCIE_MQ_Unbind"), DAT_18001d720 == (FARPROC)0x0)
     ) {
    DVar1 = GetLastError();
    local_b8 = DVar1 | 0xbc0000;
    local_8c = local_b8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_8c,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d728 == (FARPROC)0x0) &&
     (DAT_18001d728 = GetProcAddress(DAT_18001d6f0,"PCIE_MQ_SetSocketOpt"),
     DAT_18001d728 == (FARPROC)0x0)) {
    DVar1 = GetLastError();
    local_b8 = DVar1 | 0xc60000;
    local_68[0] = local_b8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_68,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d6c8 == (FARPROC)0x0) &&
     (DAT_18001d6c8 = GetProcAddress(DAT_18001d6f0,"PCIE_MQ_GetSocketOpt"),
     DAT_18001d6c8 == (FARPROC)0x0)) {
    DVar1 = GetLastError();
    local_b8 = DVar1 | 0xd00000;
    local_b4 = local_b8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_b4,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d738 == (FARPROC)0x0) &&
     (DAT_18001d738 = GetProcAddress(DAT_18001d6f0,"PCIE_MQ_Connect"), DAT_18001d738 == (FARPROC)0x0
     )) {
    DVar1 = GetLastError();
    local_b8 = DVar1 | 0xda0000;
    local_b0 = local_b8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_b0,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d730 == (FARPROC)0x0) &&
     (DAT_18001d730 = GetProcAddress(DAT_18001d6f0,"PCIE_MQ_Disconnect"),
     DAT_18001d730 == (FARPROC)0x0)) {
    DVar1 = GetLastError();
    local_b8 = DVar1 | 0xe40000;
    local_a8 = local_b8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_a8,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d758 == (FARPROC)0x0) &&
     (DAT_18001d758 = GetProcAddress(DAT_18001d6f0,"PCIE_MQ_Send"), DAT_18001d758 == (FARPROC)0x0))
  {
    DVar1 = GetLastError();
    local_b8 = DVar1 | 0xee0000;
    local_a0 = local_b8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_a0,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d750 == (FARPROC)0x0) &&
     (DAT_18001d750 = GetProcAddress(DAT_18001d6f0,"PCIE_MQ_Recv"), DAT_18001d750 == (FARPROC)0x0))
  {
    DVar1 = GetLastError();
    local_b8 = DVar1 | 0xf80000;
    local_98 = local_b8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_98,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d748 == (FARPROC)0x0) &&
     (DAT_18001d748 = GetProcAddress(DAT_18001d6f0,"PCIE_MQ_RecvEx"), DAT_18001d748 == (FARPROC)0x0)
     ) {
    DVar1 = GetLastError();
    local_b8 = DVar1 | 0x1020000;
    local_90 = local_b8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_90,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d6c0 == (FARPROC)0x0) &&
     (DAT_18001d6c0 = GetProcAddress(DAT_18001d6f0,"PCIE_MQ_UpdateLogLevel"),
     DAT_18001d6c0 == (FARPROC)0x0)) {
    DVar1 = GetLastError();
    local_b8 = DVar1 | 0x10c0000;
    local_88[0] = local_b8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_88,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d710 == (FARPROC)0x0) &&
     (DAT_18001d710 = GetProcAddress(DAT_18001d6f0,"PCIE_MQ_GetAvailablePort"),
     DAT_18001d710 == (FARPROC)0x0)) {
    DVar1 = GetLastError();
    local_b8 = DVar1 | 0x1160000;
    local_88[2] = local_b8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_88 + 2,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d718 == (FARPROC)0x0) &&
     (DAT_18001d718 = GetProcAddress(DAT_18001d6f0,"PCIE_MQ_FreeMemory"),
     DAT_18001d718 == (FARPROC)0x0)) {
    DVar1 = GetLastError();
    local_b8 = DVar1 | 0x1200000;
    local_78 = local_b8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_78,(ThrowInfo *)&DAT_180015928);
  }
  return 0;
}

