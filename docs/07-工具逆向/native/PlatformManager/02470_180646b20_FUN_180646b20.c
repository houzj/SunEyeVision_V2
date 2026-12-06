
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180646b20(undefined8 param_1,undefined8 *param_2)

{
  longlong lVar1;
  undefined1 *puVar2;
  undefined1 auStack_58 [32];
  undefined1 auStack_38 [21];
  undefined1 auStack_23 [3];
  longlong lStack_20;
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  lVar1 = FUN_18063c5a0(auStack_38,param_1);
  puVar2 = auStack_23 + (param_2[2] - lVar1);
  lStack_20 = lVar1;
  if ((undefined1 *)param_2[3] < puVar2) {
    (**(code **)*param_2)(param_2,puVar2);
  }
  memmove(param_2[1] + param_2[2],lVar1,auStack_23 + -lVar1);
  param_2[2] = puVar2;
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_58);
  return;
}

