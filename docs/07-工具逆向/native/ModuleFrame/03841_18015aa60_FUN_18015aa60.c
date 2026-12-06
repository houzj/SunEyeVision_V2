
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18015aa60(longlong param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  longlong *plVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_68 [32];
  longlong *local_48;
  undefined4 local_40 [2];
  longlong *local_38;
  undefined8 local_30;
  longlong **local_28;
  undefined1 local_20 [8];
  undefined8 *local_18;
  ulonglong local_10;
  
  local_30 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  local_40[0] = 0;
  local_18 = param_2;
  FUN_18015a8a0(&local_38,param_2,local_40);
  local_48 = local_38;
  local_38 = (longlong *)0x0;
  local_28 = &local_48;
  puVar1 = *(undefined8 **)(param_1 + 0x30);
  for (puVar4 = *(undefined8 **)(param_1 + 0x28); puVar4 != puVar1; puVar4 = puVar4 + 2) {
    plVar2 = (longlong *)*puVar4;
    uVar3 = (**(code **)(*local_48 + 0x10))(local_48,local_20);
    (**(code **)(*plVar2 + 0x20))(plVar2,uVar3);
  }
  if (local_48 != (longlong *)0x0) {
    (**(code **)*local_48)(local_48,1);
  }
  if (0xf < (ulonglong)param_2[3]) {
    operator_delete((void *)*param_2);
  }
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  return;
}

