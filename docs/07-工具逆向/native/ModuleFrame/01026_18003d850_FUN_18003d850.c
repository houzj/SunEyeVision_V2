
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18003d850(undefined8 param_1)

{
  errno_t eVar1;
  int iVar2;
  wchar_t *pwVar3;
  intptr_t iVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  undefined1 auStack_318 [32];
  undefined8 local_2f8;
  wchar_t local_2f0;
  undefined6 uStack_2ee;
  undefined8 local_2e0;
  ulonglong local_2d8;
  undefined2 local_2d0;
  undefined6 uStack_2ce;
  undefined8 local_2c0;
  ulonglong local_2b8;
  void *local_2b0 [3];
  ulonglong local_298;
  void *local_290 [3];
  ulonglong local_278;
  void *local_270 [3];
  ulonglong local_258;
  _wfinddata64_t local_248;
  ulonglong local_18;
  
  local_2f8 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_318;
  FUN_18003cf70(&local_2f0,param_1);
  pwVar3 = &local_2f0;
  if (7 < local_2d8) {
    pwVar3 = (wchar_t *)CONCAT62(uStack_2ee,local_2f0);
  }
  eVar1 = _waccess_s(pwVar3,0);
  if (eVar1 == -1) {
    if (local_2d8 < 8) {
      return 1;
    }
    local_270[0] = (void *)CONCAT62(uStack_2ee,local_2f0);
  }
  else {
    if (7 < local_2d8) {
      operator_delete((void *)CONCAT62(uStack_2ee,local_2f0));
    }
    FUN_18003cf70(local_270,param_1);
    pwVar3 = (wchar_t *)FUN_18003ece0(local_290,local_270,L"/*.*");
    if (7 < *(ulonglong *)(pwVar3 + 0xc)) {
      pwVar3 = *(wchar_t **)pwVar3;
    }
    iVar4 = _wfindfirst64(pwVar3,&local_248);
    if (7 < local_278) {
      operator_delete(local_290[0]);
    }
    if (iVar4 != -1) {
      do {
        if (((byte)local_248.attrib & 0x10) == 0) {
          uVar5 = FUN_18003ece0(&local_2f0,local_270,&DAT_18021dc58);
          FUN_18003e9c0(local_290,uVar5,local_248.name);
          if (7 < local_2d8) {
            operator_delete((void *)CONCAT62(uStack_2ee,local_2f0));
          }
          local_2d8 = 7;
          local_2e0 = 0;
          local_2f0 = L'\0';
          local_2b8 = 7;
          local_2c0 = 0;
          local_2d0 = 0;
          FUN_18003efa0(&local_2d0,local_290,0,0xffffffffffffffff);
          puVar6 = (undefined8 *)FUN_1800dabb0(local_2b0,&local_2d0,1);
          if (0xf < (ulonglong)puVar6[3]) {
            puVar6 = (undefined8 *)*puVar6;
          }
          FUN_1800daa40(puVar6);
          if (0xf < local_298) {
            operator_delete(local_2b0[0]);
          }
          if (7 < local_278) {
            operator_delete(local_290[0]);
          }
        }
        iVar2 = _wfindnext64(iVar4,&local_248);
      } while (iVar2 == 0);
      _findclose(iVar4);
    }
    pwVar3 = (wchar_t *)FUN_18003ece0(local_2b0,local_270,L"/*.*");
    if (7 < *(ulonglong *)(pwVar3 + 0xc)) {
      pwVar3 = *(wchar_t **)pwVar3;
    }
    iVar4 = _wfindfirst64(pwVar3,&local_248);
    if (7 < local_298) {
      operator_delete(local_2b0[0]);
    }
    if (iVar4 != -1) {
      do {
        if (((((byte)local_248.attrib & 0x10) != 0) &&
            ((local_248.name[0] != DAT_18021da38 || (local_248.name[1] != DAT_18021da3a)))) &&
           ((local_248.name[0] != DAT_18021da3c ||
            ((local_248.name[1] != DAT_18021da3e || (local_248.name[2] != DAT_18021da40)))))) {
          uVar5 = FUN_18003ece0(local_2b0,local_270,&DAT_18021dc58);
          uVar5 = FUN_18003e9c0(&local_2d0,uVar5,local_248.name);
          puVar6 = (undefined8 *)FUN_18003e9c0(&local_2f0,uVar5,&DAT_18021dc58);
          if (7 < (ulonglong)puVar6[3]) {
            puVar6 = (undefined8 *)*puVar6;
          }
          FUN_18003d850(puVar6);
          if (7 < local_2d8) {
            operator_delete((void *)CONCAT62(uStack_2ee,local_2f0));
          }
          local_2d8 = 7;
          local_2e0 = 0;
          local_2f0 = L'\0';
          if (7 < local_2b8) {
            operator_delete((void *)CONCAT62(uStack_2ce,local_2d0));
          }
          local_2b8 = 7;
          local_2c0 = 0;
          local_2d0 = 0;
          if (7 < local_298) {
            operator_delete(local_2b0[0]);
          }
        }
        iVar2 = _wfindnext64(iVar4,&local_248);
      } while (iVar2 == 0);
      _findclose(iVar4);
    }
    if (local_258 < 8) {
      return 1;
    }
  }
  operator_delete(local_270[0]);
  return 1;
}

