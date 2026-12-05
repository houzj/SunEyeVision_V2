
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 VM_M_AddModuleNode(undefined4 *param_1)

{
  undefined8 uVar1;
  undefined1 auStack_3a8 [32];
  undefined4 local_388;
  undefined4 local_384;
  undefined8 local_380;
  undefined8 uStack_378;
  undefined8 local_370;
  undefined8 uStack_368;
  undefined8 local_360;
  undefined8 uStack_358;
  undefined8 local_350;
  undefined8 uStack_348;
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
  
                    /* 0x139760  16  VM_M_AddModuleNode */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_3a8;
  if (param_1 == (undefined4 *)0x0) {
    uVar1 = 0xe0000001;
  }
  else {
    memset(&local_384,0,0x36c);
    local_388 = *param_1;
    local_380 = *(undefined8 *)(param_1 + 2);
    uStack_378 = *(undefined8 *)(param_1 + 4);
    local_370 = *(undefined8 *)(param_1 + 6);
    uStack_368 = *(undefined8 *)(param_1 + 8);
    local_384 = param_1[1];
    local_360 = *(undefined8 *)(param_1 + 10);
    uStack_358 = *(undefined8 *)(param_1 + 0xc);
    local_350 = *(undefined8 *)(param_1 + 0xe);
    uStack_348 = *(undefined8 *)(param_1 + 0x10);
    local_318 = *(undefined8 *)(param_1 + 0x12);
    uStack_310 = *(undefined8 *)(param_1 + 0x14);
    local_2f8 = *(undefined8 *)(param_1 + 0x1a);
    uStack_2f0 = *(undefined8 *)(param_1 + 0x1c);
    local_308 = *(undefined8 *)(param_1 + 0x16);
    uStack_300 = *(undefined8 *)(param_1 + 0x18);
    local_2e8 = *(undefined8 *)(param_1 + 0x1e);
    uStack_2e0 = *(undefined8 *)(param_1 + 0x20);
    local_340 = *(undefined8 *)(param_1 + 0x22);
    uStack_338 = *(undefined8 *)(param_1 + 0x24);
    local_330 = param_1[0x26];
    uStack_32c = param_1[0x27];
    uStack_328 = param_1[0x28];
    uStack_324 = param_1[0x29];
    local_320 = *(undefined8 *)(param_1 + 0x2a);
    uVar1 = VM_M_AddModuleNodeEx(&local_388);
  }
  return uVar1;
}

