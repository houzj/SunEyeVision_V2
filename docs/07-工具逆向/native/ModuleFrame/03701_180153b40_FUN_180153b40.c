
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong * FUN_180153b40(longlong param_1,longlong *param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  undefined1 *puVar2;
  undefined1 auStack_a8 [32];
  longlong local_88;
  longlong local_80;
  longlong local_78;
  longlong lStack_70;
  undefined1 *local_68;
  undefined4 local_60;
  undefined8 local_58;
  undefined1 local_50 [24];
  undefined8 local_38;
  undefined8 local_30;
  undefined8 *local_28;
  ulonglong local_20;
  
  local_30 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  local_60 = 0;
  local_58 = *(undefined8 *)(param_1 + 0x30);
  local_68 = *(undefined1 **)(param_1 + 0x28);
  local_80 = param_1 + 0x88;
  local_88 = param_1 + 0x78;
  local_28 = param_3;
  FUN_1801539a0(&local_78,param_3,&local_68,&local_58);
  LOCK();
  *(undefined4 *)(local_78 + 0x40) = *(undefined4 *)(param_1 + 0x40);
  UNLOCK();
  LOCK();
  *(undefined4 *)(local_78 + 0x44) = *(undefined4 *)(param_1 + 0x44);
  UNLOCK();
  local_68 = local_50;
  local_38 = 0;
  puVar1 = *(undefined8 **)(param_1 + 0x60);
  if (puVar1 == (undefined8 *)0x0) {
    local_38 = 0;
  }
  else {
    if (puVar1 == (undefined8 *)(param_1 + 0x48)) {
      puVar2 = local_50;
    }
    else {
      puVar2 = (undefined1 *)0x0;
    }
    local_38 = (**(code **)*puVar1)(puVar1,puVar2);
  }
  FUN_180153a90(local_78,local_50);
  *param_2 = local_78;
  param_2[1] = lStack_70;
  local_78 = 0;
  lStack_70 = 0;
  if (0xf < (ulonglong)param_3[3]) {
    operator_delete((void *)*param_3);
  }
  param_3[3] = 0xf;
  param_3[2] = 0;
  *(undefined1 *)param_3 = 0;
  return param_2;
}

