
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_18003dbe0(LPCWSTR param_1)

{
  int iVar1;
  BOOL BVar2;
  ulonglong uVar3;
  wchar_t *_Filename;
  intptr_t _FindHandle;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined1 auStack_2f8 [32];
  undefined8 local_2d8;
  undefined2 local_2d0;
  undefined6 uStack_2ce;
  undefined8 local_2c0;
  ulonglong local_2b8;
  undefined2 local_2b0;
  undefined6 uStack_2ae;
  undefined8 local_2a0;
  ulonglong local_298;
  void *local_290 [3];
  ulonglong local_278;
  void *local_270 [3];
  ulonglong local_258;
  _wfinddata64_t local_248;
  ulonglong local_18;
  
  local_2d8 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_2f8;
  uVar3 = FUN_18003d850();
  if ((char)uVar3 != '\0') {
    FUN_18003cf70(local_290,param_1);
    _Filename = (wchar_t *)FUN_18003ece0(&local_2d0,local_290,L"/*.*");
    if (7 < *(ulonglong *)(_Filename + 0xc)) {
      _Filename = *(wchar_t **)_Filename;
    }
    _FindHandle = _wfindfirst64(_Filename,&local_248);
    if (7 < local_2b8) {
      operator_delete((void *)CONCAT62(uStack_2ce,local_2d0));
    }
    if (_FindHandle != -1) {
      do {
        if (((((byte)local_248.attrib & 0x10) != 0) &&
            ((local_248.name[0] != DAT_18021da38 || (local_248.name[1] != DAT_18021da3a)))) &&
           ((local_248.name[0] != DAT_18021da3c ||
            ((local_248.name[1] != DAT_18021da3e || (local_248.name[2] != DAT_18021da40)))))) {
          uVar4 = FUN_18003ece0(local_270,local_290,&DAT_18021dc58);
          uVar4 = FUN_18003e9c0(&local_2d0,uVar4,local_248.name);
          puVar5 = (undefined8 *)FUN_18003e9c0(&local_2b0,uVar4,&DAT_18021dc58);
          if (7 < (ulonglong)puVar5[3]) {
            puVar5 = (undefined8 *)*puVar5;
          }
          FUN_18003dbe0(puVar5);
          if (7 < local_298) {
            operator_delete((void *)CONCAT62(uStack_2ae,local_2b0));
          }
          local_298 = 7;
          local_2a0 = 0;
          local_2b0 = 0;
          if (7 < local_2b8) {
            operator_delete((void *)CONCAT62(uStack_2ce,local_2d0));
          }
          local_2b8 = 7;
          local_2c0 = 0;
          local_2d0 = 0;
          if (7 < local_258) {
            operator_delete(local_270[0]);
          }
        }
        iVar1 = _wfindnext64(_FindHandle,&local_248);
      } while (iVar1 == 0);
      _findclose(_FindHandle);
    }
    BVar2 = RemoveDirectoryW(param_1);
    if (7 < local_278) {
      operator_delete(local_290[0]);
    }
    uVar3 = (ulonglong)(BVar2 != 0);
  }
  return uVar3;
}

