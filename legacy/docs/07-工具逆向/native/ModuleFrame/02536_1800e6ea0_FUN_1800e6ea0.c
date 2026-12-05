
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 * FUN_1800e6ea0(undefined8 param_1,undefined1 *param_2,undefined1 *param_3)

{
  undefined1 auVar1 [16];
  bool bVar2;
  int iVar3;
  LPCSTR pCVar4;
  __uint64 _Var5;
  LPCWSTR lpWideCharStr;
  LPCWSTR lpMultiByteStr;
  undefined1 *puVar6;
  LPCWSTR pWVar7;
  undefined1 auStackY_c8 [32];
  undefined1 local_50;
  undefined7 uStack_4f;
  undefined8 local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_30 = DAT_1802a6230 ^ (ulonglong)auStackY_c8;
  pWVar7 = (LPCWSTR)0x0;
  if (*(longlong *)(param_3 + 0x10) == 0) {
    *(undefined8 *)(param_2 + 0x18) = 0xf;
    *(undefined8 *)(param_2 + 0x10) = 0;
    *param_2 = 0;
    FUN_180006470(param_2,param_3,0,0xffffffffffffffff);
  }
  else {
    local_38 = 0xf;
    local_40 = 0;
    local_50 = 0;
    FUN_180006300(&local_50,&DAT_18021cf35,0);
    bVar2 = false;
    pCVar4 = (LPCSTR)FUN_180006450(param_3);
    iVar3 = MultiByteToWideChar(0xfde9,0,pCVar4,-1,(LPWSTR)0x0,0);
    lpMultiByteStr = pWVar7;
    lpWideCharStr = pWVar7;
    if (0 < iVar3) {
      auVar1._8_8_ = 0;
      auVar1._0_8_ = (longlong)(iVar3 + 1);
      _Var5 = SUB168(ZEXT816(2) * auVar1,0);
      if (SUB168(ZEXT816(2) * auVar1,8) != 0) {
        _Var5 = 0xffffffffffffffff;
      }
      lpWideCharStr = operator_new(_Var5);
      pCVar4 = (LPCSTR)FUN_180006450(param_3);
      iVar3 = MultiByteToWideChar(0xfde9,0,pCVar4,-1,lpWideCharStr,iVar3 + 1);
      if ((0 < iVar3) &&
         (iVar3 = WideCharToMultiByte(0,0,lpWideCharStr,-1,(LPSTR)0x0,0,(LPCSTR)0x0,(LPBOOL)0x0),
         lpMultiByteStr = (LPCWSTR)0x0, 0 < iVar3)) {
        lpMultiByteStr = operator_new((longlong)(iVar3 + 1));
        iVar3 = WideCharToMultiByte(0,0,lpWideCharStr,-1,(LPSTR)lpMultiByteStr,iVar3 + 1,(LPCSTR)0x0
                                    ,(LPBOOL)0x0);
        if (0 < iVar3) {
          if ((char)*lpMultiByteStr != '\0') {
            pWVar7 = (LPCWSTR)0xffffffffffffffff;
            do {
              pWVar7 = (LPCWSTR)((longlong)pWVar7 + 1);
            } while (*(char *)((longlong)lpMultiByteStr + (longlong)pWVar7) != '\0');
          }
          FUN_180006300(&local_50,lpMultiByteStr,pWVar7);
          bVar2 = true;
        }
      }
    }
    if (lpWideCharStr != (LPCWSTR)0x0) {
      operator_delete__(lpWideCharStr);
    }
    if (lpMultiByteStr != (LPCWSTR)0x0) {
      operator_delete__(lpMultiByteStr);
    }
    puVar6 = &local_50;
    if (!bVar2) {
      puVar6 = param_3;
    }
    *(undefined8 *)(param_2 + 0x18) = 0xf;
    *(undefined8 *)(param_2 + 0x10) = 0;
    *param_2 = 0;
    FUN_180006470(param_2,puVar6,0,0xffffffffffffffff);
    if (0xf < local_38) {
      operator_delete((void *)CONCAT71(uStack_4f,local_50));
    }
  }
  return param_2;
}

