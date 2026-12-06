// rea decompile_all
// name: FUN_180009520
// address: 0x180009520
// body: available
// range: 0x180009520-0x180009625 inclusive
// range: 0x180009627-0x180009b6b inclusive
// range: 0x180009b6d-0x180009b70 inclusive
// range: 0x180009b75-0x180009b95 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180009621 to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x1800096a8 to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x1800096f9 to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x18000974a to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x18000979b to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x1800097ec to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x18000983d to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x18000988e to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x1800098df to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x180009930 to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x180009981 to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot 
// limitations_truncated: true; decompile-index.json keeps the complete list
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Type propagation algorithm not settling */

undefined8 FUN_180009520(undefined8 param_1)

{
  DWORD DVar1;
  LPCWSTR lpLibFileName;
  HMODULE pHVar2;
  LPCSTR pCVar3;
  undefined1 auStack_c8 [32];
  uint local_a8;
  uint local_a4;
  uint local_a0;
  uint local_9c;
  uint local_98;
  uint local_94;
  uint local_90;
  uint local_8c;
  uint local_88;
  uint local_84;
  uint local_80;
  uint local_7c;
  uint local_78;
  uint local_74;
  uint local_70;
  uint local_6c [3];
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
  local_10 = DAT_18001c000 ^ (ulonglong)auStack_c8;
  local_a8 = 0xe00000ff;
  local_60 = param_1;
  if (DAT_18001d778 == (HMODULE)0x0) {
    FUN_18000b0d0(local_30);
    FUN_180008390(local_30,"SMQComm.dll",0xb);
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
    DAT_18001d778 = pHVar2;
    if (pHVar2 == (HMODULE)0x0) {
      local_a8 = 0xe0000010;
      local_6c[1] = 0xe0000010;
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_6c + 1,(ThrowInfo *)&DAT_180015928);
    }
    if (0xf < local_18) {
      operator_delete((void *)CONCAT71(local_30[0]._1_7_,(CHAR)local_30[0]));
    }
    local_18 = 0xf;
    local_20 = 0;
    local_30[0]._0_1_ = '\0';
  }
  if ((DAT_18001d770 == (FARPROC)0x0) &&
     (DAT_18001d770 = GetProcAddress(DAT_18001d778,"HKR_MQ_Init"), DAT_18001d770 == (FARPROC)0x0)) {
    DVar1 = GetLastError();
    local_a8 = DVar1 | 0x640000;
    local_78 = local_a8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_78,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d790 == (FARPROC)0x0) &&
     (DAT_18001d790 = GetProcAddress(DAT_18001d778,"HKR_MQ_Fini"), DAT_18001d790 == (FARPROC)0x0)) {
    DVar1 = GetLastError();
    local_a8 = DVar1 | 0x6d0000;
    local_98 = local_a8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_98,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d780 == (FARPROC)0x0) &&
     (DAT_18001d780 = GetProcAddress(DAT_18001d778,"HKR_MQ_Create"), DAT_18001d780 == (FARPROC)0x0))
  {
    DVar1 = GetLastError();
    local_a8 = DVar1 | 0x770000;
    local_6c[0] = local_a8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_6c,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d788 == (FARPROC)0x0) &&
     (DAT_18001d788 = GetProcAddress(DAT_18001d778,"HKR_MQ_Close"), DAT_18001d788 == (FARPROC)0x0))
  {
    DVar1 = GetLastError();
    local_a8 = DVar1 | 0x810000;
    local_90 = local_a8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_90,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d7c8 == (FARPROC)0x0) &&
     (DAT_18001d7c8 = GetProcAddress(DAT_18001d778,"HKR_MQ_Bind"), DAT_18001d7c8 == (FARPROC)0x0)) {
    DVar1 = GetLastError();
    local_a8 = DVar1 | 0x8b0000;
    local_70 = local_a8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_70,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d7a0 == (FARPROC)0x0) &&
     (DAT_18001d7a0 = GetProcAddress(DAT_18001d778,"HKR_MQ_Unbind"), DAT_18001d7a0 == (FARPROC)0x0))
  {
    DVar1 = GetLastError();
    local_a8 = DVar1 | 0x950000;
    local_88 = local_a8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_88,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d7a8 == (FARPROC)0x0) &&
     (DAT_18001d7a8 = GetProcAddress(DAT_18001d778,"HKR_MQ_SetSocketOpt"),
     DAT_18001d7a8 == (FARPROC)0x0)) {
    DVar1 = GetLastError();
    local_a8 = DVar1 | 0x9f0000;
    local_6c[2] = local_a8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_6c + 2,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d768 == (FARPROC)0x0) &&
     (DAT_18001d768 = GetProcAddress(DAT_18001d778,"HKR_MQ_GetSocketOpt"),
     DAT_18001d768 == (FARPROC)0x0)) {
    DVar1 = GetLastError();
    local_a8 = DVar1 | 0xa90000;
    local_80 = local_a8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_80,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d7c0 == (FARPROC)0x0) &&
     (DAT_18001d7c0 = GetProcAddress(DAT_18001d778,"HKR_MQ_Connect"), DAT_18001d7c0 == (FARPROC)0x0)
     ) {
    DVar1 = GetLastError();
    local_a8 = DVar1 | 0xb30000;
    local_a4 = local_a8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_a4,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d7b8 == (FARPROC)0x0) &&
     (DAT_18001d7b8 = GetProcAddress(DAT_18001d778,"HKR_MQ_ConnectEx"),
     DAT_18001d7b8 == (FARPROC)0x0)) {
    DVar1 = GetLastError();
    local_a8 = DVar1 | 0xbd0000;
    local_a0 = local_a8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_a0,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d7b0 == (FARPROC)0x0) &&
     (DAT_18001d7b0 = GetProcAddress(DAT_18001d778,"HKR_MQ_Disconnect"),
     DAT_18001d7b0 == (FARPROC)0x0)) {
    DVar1 = GetLastError();
    local_a8 = DVar1 | 0xc70000;
    local_9c = local_a8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_9c,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d7e0 == (FARPROC)0x0) &&
     (DAT_18001d7e0 = GetProcAddress(DAT_18001d778,"HKR_MQ_Send"), DAT_18001d7e0 == (FARPROC)0x0)) {
    DVar1 = GetLastError();
    local_a8 = DVar1 | 0xd10000;
    local_94 = local_a8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_94,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d7d8 == (FARPROC)0x0) &&
     (DAT_18001d7d8 = GetProcAddress(DAT_18001d778,"HKR_MQ_Recv"), DAT_18001d7d8 == (FARPROC)0x0)) {
    DVar1 = GetLastError();
    local_a8 = DVar1 | 0xdb0000;
    local_8c = local_a8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_8c,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d7d0 == (FARPROC)0x0) &&
     (DAT_18001d7d0 = GetProcAddress(DAT_18001d778,"HKR_MQ_RecvEx"), DAT_18001d7d0 == (FARPROC)0x0))
  {
    DVar1 = GetLastError();
    local_a8 = DVar1 | 0xe50000;
    local_84 = local_a8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_84,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d760 == (FARPROC)0x0) &&
     (DAT_18001d760 = GetProcAddress(DAT_18001d778,"HKR_MQ_UpdateLogLevel"),
     DAT_18001d760 == (FARPROC)0x0)) {
    DVar1 = GetLastError();
    local_a8 = DVar1 | 0xef0000;
    local_7c = local_a8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_7c,(ThrowInfo *)&DAT_180015928);
  }
  if ((DAT_18001d798 == (FARPROC)0x0) &&
     (DAT_18001d798 = GetProcAddress(DAT_18001d778,"HKR_MQ_ReleaseMem"),
     DAT_18001d798 == (FARPROC)0x0)) {
    DVar1 = GetLastError();
    local_a8 = DVar1 | 0xf90000;
    local_74 = local_a8;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_74,(ThrowInfo *)&DAT_180015928);
  }
  return 0;
}

