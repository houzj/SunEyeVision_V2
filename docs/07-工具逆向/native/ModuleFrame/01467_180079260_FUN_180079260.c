
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 * FUN_180079260(undefined8 param_1,undefined8 *param_2,LPCSTR param_3,char param_4)

{
  WCHAR WVar1;
  undefined1 auVar2 [16];
  bool bVar3;
  char cVar4;
  uint CodePage;
  int iVar5;
  undefined8 uVar6;
  __uint64 _Var7;
  WCHAR *lpWideCharStr;
  LPWSTR pWVar8;
  LPWSTR pWVar9;
  undefined1 auStackY_2c8 [32];
  undefined2 local_268;
  undefined6 uStack_266;
  longlong local_258;
  ulonglong local_250;
  WCHAR local_248;
  undefined1 local_246 [510];
  ulonglong local_48;
  
  local_48 = DAT_1802a6230 ^ (ulonglong)auStackY_2c8;
  pWVar9 = (LPWSTR)0x0;
  if (param_3 == (LPCSTR)0x0) {
    param_2[3] = 7;
    param_2[2] = 0;
    *(undefined2 *)param_2 = 0;
    FUN_18003f2e0(param_2,&DAT_18021eee0);
    return param_2;
  }
  local_250 = 7;
  local_258 = 0;
  local_268 = 0;
  FUN_18003f2e0(&local_268,&DAT_18021eee0,0);
  local_248 = L'\0';
  memset(local_246,0,0x1fe);
  bVar3 = false;
  CodePage = -(uint)(param_4 != '\0') & 0xfde9;
  pWVar8 = (LPWSTR)0xffffffffffffffff;
  iVar5 = MultiByteToWideChar(CodePage,0,param_3,-1,(LPWSTR)0x0,0);
  if (iVar5 < 1) {
    cVar4 = FUN_18001dbc0(4);
    lpWideCharStr = pWVar9;
    if (cVar4 == '\0') goto LAB_18007944e;
    GetLastError();
    uVar6 = FUN_18001db50();
  }
  else {
    if (iVar5 < 0x101) {
      lpWideCharStr = &local_248;
    }
    else {
      auVar2._8_8_ = 0;
      auVar2._0_8_ = (longlong)iVar5;
      _Var7 = SUB168(ZEXT816(2) * auVar2,0);
      if (SUB168(ZEXT816(2) * auVar2,8) != 0) {
        _Var7 = 0xffffffffffffffff;
      }
      lpWideCharStr = operator_new(_Var7);
      bVar3 = true;
    }
    iVar5 = MultiByteToWideChar(CodePage,0,param_3,-1,lpWideCharStr,iVar5);
    if (0 < iVar5) {
      WVar1 = *lpWideCharStr;
      while (WVar1 != L'\0') {
        pWVar8 = (LPWSTR)((longlong)pWVar8 + 1);
        pWVar9 = pWVar8;
        WVar1 = lpWideCharStr[(longlong)pWVar8];
      }
      FUN_18003f2e0(&local_268,lpWideCharStr,pWVar9);
      goto LAB_18007944e;
    }
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 == '\0') goto LAB_18007944e;
    GetLastError();
    uVar6 = FUN_18001db50();
  }
  FUN_180015b40(uVar6,4,"[%s@%d] MultiByteToWideChar failed, sys error=%d",
                "CConvertCharset::ToUnicode");
LAB_18007944e:
  if ((bVar3) && (lpWideCharStr != (LPWSTR)0x0)) {
    operator_delete__(lpWideCharStr);
  }
  param_2[3] = 7;
  param_2[2] = 0;
  *(undefined2 *)param_2 = 0;
  if (local_250 < 8) {
    if (local_258 + 1 != 0) {
      memmove(param_2,&local_268,(local_258 + 1) * 2);
    }
  }
  else {
    *param_2 = CONCAT62(uStack_266,local_268);
  }
  param_2[2] = local_258;
  param_2[3] = local_250;
  return param_2;
}

