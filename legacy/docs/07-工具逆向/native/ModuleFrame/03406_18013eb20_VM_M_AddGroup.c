
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 VM_M_AddGroup(undefined4 *param_1)

{
  undefined8 uVar1;
  undefined1 auStack_368 [32];
  undefined4 local_348;
  undefined4 local_344;
  undefined8 local_340;
  undefined8 uStack_338;
  undefined4 local_330;
  undefined4 uStack_32c;
  undefined4 uStack_328;
  undefined4 uStack_324;
  undefined8 local_320;
  undefined8 local_318;
  undefined8 uStack_310;
  undefined8 local_308;
  undefined8 uStack_300;
  undefined8 local_2f8;
  undefined8 uStack_2f0;
  undefined8 local_2e8;
  undefined8 uStack_2e0;
  ulonglong local_18;
  
                    /* 0x13eb20  11  VM_M_AddGroup */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_368;
  if (param_1 == (undefined4 *)0x0) {
    uVar1 = 0xe0000001;
  }
  else {
    memset(&local_344,0,0x32c);
    local_348 = *param_1;
    local_318 = *(undefined8 *)(param_1 + 2);
    uStack_310 = *(undefined8 *)(param_1 + 4);
    local_308 = *(undefined8 *)(param_1 + 6);
    uStack_300 = *(undefined8 *)(param_1 + 8);
    local_344 = param_1[1];
    local_2f8 = *(undefined8 *)(param_1 + 10);
    uStack_2f0 = *(undefined8 *)(param_1 + 0xc);
    local_2e8 = *(undefined8 *)(param_1 + 0xe);
    uStack_2e0 = *(undefined8 *)(param_1 + 0x10);
    local_340 = *(undefined8 *)(param_1 + 0x12);
    uStack_338 = *(undefined8 *)(param_1 + 0x14);
    local_330 = param_1[0x16];
    uStack_32c = param_1[0x17];
    uStack_328 = param_1[0x18];
    uStack_324 = param_1[0x19];
    local_320 = *(undefined8 *)(param_1 + 0x1a);
    uVar1 = VM_M_AddGroupEx(&local_348);
  }
  return uVar1;
}

