
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_GetModuleNodeInfo(undefined4 param_1,undefined4 *param_2)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined1 auStack_3c8 [32];
  undefined1 *local_3a8;
  undefined4 local_3a0;
  undefined8 *local_398;
  void *local_388 [3];
  ulonglong local_370;
  undefined4 local_368;
  undefined4 local_364;
  undefined8 local_360;
  undefined8 uStack_358;
  undefined8 local_350;
  undefined8 uStack_348;
  undefined4 local_340;
  undefined4 uStack_33c;
  undefined4 uStack_338;
  undefined4 uStack_334;
  undefined4 local_330;
  undefined4 uStack_32c;
  undefined4 uStack_328;
  undefined4 uStack_324;
  undefined1 local_320 [776];
  ulonglong local_18;
  
                    /* 0x1423b0  115  VM_M_GetModuleNodeInfo */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_3c8;
  if (param_2 == (undefined4 *)0x0) {
    uVar2 = 0xe0000001;
  }
  else {
    local_368 = 0;
    memset(&local_364,0,0x344);
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    uVar2 = FUN_180058670(param_1,&local_368);
    *param_2 = local_368;
    *(undefined8 *)(param_2 + 2) = local_360;
    *(undefined8 *)(param_2 + 4) = uStack_358;
    *(undefined8 *)(param_2 + 6) = local_350;
    *(undefined8 *)(param_2 + 8) = uStack_348;
    local_3a8 = local_320;
    param_2[1] = local_364;
    param_2[10] = local_340;
    param_2[0xb] = uStack_33c;
    param_2[0xc] = uStack_338;
    param_2[0xd] = uStack_334;
    param_2[0xe] = local_330;
    param_2[0xf] = uStack_32c;
    param_2[0x10] = uStack_328;
    param_2[0x11] = uStack_324;
    _snprintf_s((char *)(param_2 + 0x12),0x40,0xffffffffffffffff,"%s");
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      local_398 = (undefined8 *)FUN_18008f870(local_388,uVar2);
      if (0xf < (ulonglong)local_398[3]) {
        local_398 = (undefined8 *)*local_398;
      }
      uVar3 = FUN_18001db50();
      local_3a8 = (undefined1 *)CONCAT44(local_3a8._4_4_,0x7a4);
      local_3a0 = param_1;
      FUN_180015b40(uVar3,0,"[%s@%d] VM_M_GetModuleNodeInfo(nModuleId=%d) return code: %s",
                    "VM_M_GetModuleNodeInfo");
      if (0xf < local_370) {
        operator_delete(local_388[0]);
      }
    }
  }
  return uVar2;
}

