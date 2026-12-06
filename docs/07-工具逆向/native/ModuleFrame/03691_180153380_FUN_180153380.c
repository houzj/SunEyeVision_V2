
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong * FUN_180153380(longlong param_1,longlong *param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  undefined1 *puVar2;
  undefined1 auStack_98 [32];
  undefined4 local_78;
  undefined1 *local_70;
  undefined8 local_68;
  undefined1 local_60 [24];
  undefined8 local_48;
  undefined8 local_40;
  longlong *local_38;
  undefined8 *local_30;
  ulonglong local_28;
  
  local_40 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  local_78 = 0;
  local_68 = *(undefined8 *)(param_1 + 0x30);
  local_70 = *(undefined1 **)(param_1 + 0x28);
  local_38 = param_2;
  local_30 = param_3;
  FUN_180153290(param_2,param_3,&local_70,&local_68);
  local_78 = 1;
  LOCK();
  *(undefined4 *)(*param_2 + 0x40) = *(undefined4 *)(param_1 + 0x40);
  UNLOCK();
  LOCK();
  *(undefined4 *)(*param_2 + 0x44) = *(undefined4 *)(param_1 + 0x44);
  UNLOCK();
  local_70 = local_60;
  local_48 = 0;
  puVar1 = *(undefined8 **)(param_1 + 0x60);
  if (puVar1 == (undefined8 *)0x0) {
    local_48 = 0;
  }
  else {
    if (puVar1 == (undefined8 *)(param_1 + 0x48)) {
      puVar2 = local_60;
    }
    else {
      puVar2 = (undefined1 *)0x0;
    }
    local_48 = (**(code **)*puVar1)(puVar1,puVar2);
  }
  FUN_180153a90(*param_2,local_60);
  if (0xf < (ulonglong)param_3[3]) {
    operator_delete((void *)*param_3);
  }
  param_3[3] = 0xf;
  param_3[2] = 0;
  *(undefined1 *)param_3 = 0;
  return param_2;
}

