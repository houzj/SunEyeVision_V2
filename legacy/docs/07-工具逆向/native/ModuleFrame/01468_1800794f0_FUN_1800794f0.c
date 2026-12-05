
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 * FUN_1800794f0(undefined8 param_1,undefined8 *param_2,LPCWSTR param_3,char param_4)

{
  bool bVar1;
  char cVar2;
  uint CodePage;
  int iVar3;
  undefined8 uVar4;
  CHAR *lpMultiByteStr;
  LPSTR pCVar5;
  LPSTR pCVar6;
  undefined1 auStackY_1d8 [32];
  undefined1 local_168;
  undefined7 uStack_167;
  longlong local_158;
  ulonglong local_150;
  CHAR local_148;
  undefined1 local_147 [255];
  ulonglong local_48;
  
  local_48 = DAT_1802a6230 ^ (ulonglong)auStackY_1d8;
  pCVar6 = (LPSTR)0x0;
  if (param_3 == (LPCWSTR)0x0) {
    param_2[3] = 0xf;
    param_2[2] = 0;
    *(undefined1 *)param_2 = 0;
    FUN_180006300(param_2,&DAT_18021cf35);
    return param_2;
  }
  local_150 = 0xf;
  local_158 = 0;
  local_168 = 0;
  FUN_180006300(&local_168,&DAT_18021cf35,0);
  local_148 = '\0';
  memset(local_147,0,0xff);
  bVar1 = false;
  CodePage = -(uint)(param_4 != '\0') & 0xfde9;
  pCVar5 = (LPSTR)0xffffffffffffffff;
  iVar3 = WideCharToMultiByte(CodePage,0,param_3,-1,(LPSTR)0x0,0,(LPCSTR)0x0,(LPBOOL)0x0);
  if (iVar3 < 1) {
    cVar2 = FUN_18001dbc0(4);
    lpMultiByteStr = pCVar6;
    if (cVar2 == '\0') goto LAB_1800796ea;
    GetLastError();
    uVar4 = FUN_18001db50();
  }
  else {
    bVar1 = 0x100 < iVar3;
    if (bVar1) {
      lpMultiByteStr = operator_new((longlong)iVar3);
    }
    else {
      lpMultiByteStr = &local_148;
    }
    iVar3 = WideCharToMultiByte(CodePage,0,param_3,-1,lpMultiByteStr,iVar3,(LPCSTR)0x0,(LPBOOL)0x0);
    if (0 < iVar3) {
      cVar2 = *lpMultiByteStr;
      while (cVar2 != '\0') {
        pCVar5 = pCVar5 + 1;
        pCVar6 = pCVar5;
        cVar2 = lpMultiByteStr[(longlong)pCVar5];
      }
      FUN_180006300(&local_168,lpMultiByteStr,pCVar6);
      goto LAB_1800796ea;
    }
    cVar2 = FUN_18001dbc0(4);
    if (cVar2 == '\0') goto LAB_1800796ea;
    GetLastError();
    uVar4 = FUN_18001db50();
  }
  FUN_180015b40(uVar4,4,"[%s@%d] WideCharToMultiByte failed, sys error=%d",
                "CConvertCharset::ToMultibyte");
LAB_1800796ea:
  if ((bVar1) && (lpMultiByteStr != (LPSTR)0x0)) {
    operator_delete__(lpMultiByteStr);
  }
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  if (local_150 < 0x10) {
    if (local_158 + 1U != 0) {
      memmove(param_2,&local_168,local_158 + 1U);
    }
  }
  else {
    *param_2 = CONCAT71(uStack_167,local_168);
  }
  param_2[2] = local_158;
  param_2[3] = local_150;
  return param_2;
}

