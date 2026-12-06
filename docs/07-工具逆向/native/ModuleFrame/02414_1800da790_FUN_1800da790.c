
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 * FUN_1800da790(undefined8 param_1,char *param_2)

{
  undefined8 uVar1;
  HANDLE pvVar2;
  undefined8 *puVar3;
  LPCWSTR ****lpFileName;
  undefined1 auStack_308 [32];
  undefined8 local_2e8;
  LPCWSTR ***local_2e0 [3];
  ulonglong local_2c8;
  undefined2 local_2c0;
  undefined6 uStack_2be;
  undefined8 local_2b0;
  ulonglong local_2a8;
  void *local_2a0 [3];
  ulonglong local_288;
  _WIN32_FIND_DATAW local_278;
  ulonglong local_28;
  
  local_2e8 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_308;
  puVar3 = (undefined8 *)0x0;
  local_278.dwFileAttributes = 0;
  memset(&local_278.ftCreationTime,0,0x24c);
  uVar1 = FUN_1800daac0(&local_2c0,param_1,DAT_1802a66c4 == 1);
  FUN_18003e9c0(local_2e0,uVar1,L"/*.*");
  if (7 < local_2a8) {
    operator_delete((void *)CONCAT62(uStack_2be,local_2c0));
  }
  local_2a8 = 7;
  local_2b0 = 0;
  local_2c0 = 0;
  lpFileName = local_2e0;
  if (7 < local_2c8) {
    lpFileName = (LPCWSTR ****)local_2e0[0];
  }
  pvVar2 = FindFirstFileW((LPCWSTR)lpFileName,&local_278);
  if (pvVar2 != (HANDLE)0xffffffffffffffff) {
    puVar3 = operator_new(0x408);
    *puVar3 = pvVar2;
    sprintf_s((char *)(puVar3 + 1),0x400,"%s");
    if ((local_278.dwFileAttributes & 0x10) == 0) {
      if (((char)local_278.dwFileAttributes < '\0') || ((local_278.dwFileAttributes & 0x20) != 0)) {
        param_2[0x200] = '\x01';
        param_2[0x201] = '\0';
        param_2[0x202] = '\0';
        param_2[0x203] = '\0';
      }
      else {
        param_2[0x200] = '\0';
        param_2[0x201] = '\0';
        param_2[0x202] = '\0';
        param_2[0x203] = '\0';
      }
    }
    else {
      param_2[0x200] = '\x02';
      param_2[0x201] = '\0';
      param_2[0x202] = '\0';
      param_2[0x203] = '\0';
    }
    FUN_1800dab80(local_2a0,local_278.cFileName);
    sprintf_s(param_2,0x200,"%s");
    if (0xf < local_288) {
      operator_delete(local_2a0[0]);
    }
  }
  if (7 < local_2c8) {
    operator_delete(local_2e0[0]);
  }
  return puVar3;
}

