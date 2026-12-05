
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_18003de00(LPCWSTR param_1)

{
  BOOL BVar1;
  DWORD DVar2;
  undefined4 extraout_var;
  undefined4 extraout_var_00;
  wchar_t *pwVar3;
  ulonglong uVar4;
  undefined4 extraout_var_01;
  undefined4 extraout_var_02;
  undefined1 auStack_248 [32];
  wchar_t local_228;
  undefined1 local_226 [526];
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_248;
  BVar1 = CreateDirectoryW(param_1,(LPSECURITY_ATTRIBUTES)0x0);
  uVar4 = CONCAT44(extraout_var,BVar1);
  if (BVar1 == 0) {
    DVar2 = GetLastError();
    uVar4 = CONCAT44(extraout_var_00,DVar2);
    if (DVar2 != 0xb7) {
      if (DVar2 == 3) {
        local_228 = L'\0';
        memset(local_226,0,0x206);
        wcscpy_s(&local_228,0x104,param_1);
        pwVar3 = wcsrchr(&local_228,L'\\');
        uVar4 = 0;
        if (pwVar3 != (wchar_t *)0x0) {
          *pwVar3 = L'\0';
          uVar4 = FUN_18003de00(&local_228);
          if ((char)uVar4 != '\0') {
            BVar1 = CreateDirectoryW(param_1,(LPSECURITY_ATTRIBUTES)0x0);
            uVar4 = CONCAT44(extraout_var_01,BVar1);
            if (BVar1 == 0) {
              DVar2 = GetLastError();
              uVar4 = CONCAT44(extraout_var_02,DVar2);
              if (DVar2 != 0xb7) goto LAB_18003debb;
            }
            return CONCAT71((int7)(uVar4 >> 8),1);
          }
        }
      }
LAB_18003debb:
      return uVar4 & 0xffffffffffffff00;
    }
  }
  return CONCAT71((int7)(uVar4 >> 8),1);
}

