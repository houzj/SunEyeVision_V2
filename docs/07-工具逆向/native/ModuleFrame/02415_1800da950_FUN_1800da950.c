
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800da950(undefined8 *param_1,char *param_2)

{
  BOOL BVar1;
  undefined8 uVar2;
  undefined1 auStack_2a8 [32];
  void *local_288 [3];
  ulonglong local_270;
  _WIN32_FIND_DATAW local_268;
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_2a8;
  local_268.dwFileAttributes = 0;
  memset(&local_268.ftCreationTime,0,0x24c);
  BVar1 = FindNextFileW((HANDLE)*param_1,&local_268);
  if (BVar1 == 0) {
    uVar2 = 0;
  }
  else {
    if ((local_268.dwFileAttributes & 0x10) == 0) {
      if (((char)local_268.dwFileAttributes < '\0') || ((local_268.dwFileAttributes & 0x20) != 0)) {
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
    FUN_1800dab80(local_288,local_268.cFileName);
    sprintf_s(param_2,0x200,"%s");
    if (0xf < local_270) {
      operator_delete(local_288[0]);
    }
    uVar2 = 1;
  }
  return uVar2;
}

