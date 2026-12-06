
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180646770(int param_1,undefined8 *param_2)

{
  undefined1 *puVar1;
  longlong lVar2;
  undefined1 *puVar3;
  undefined1 auStack_58 [32];
  undefined1 auStack_38 [21];
  undefined1 auStack_23 [3];
  undefined1 *puStack_20;
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  lVar2 = (longlong)param_1;
  if (param_1 < 0) {
    lVar2 = -lVar2;
  }
  puVar1 = (undefined1 *)FUN_18063c5a0(auStack_38,lVar2);
  if (param_1 < 0) {
    puVar1 = puVar1 + -1;
    *puVar1 = 0x2d;
  }
  puVar3 = auStack_23 + (param_2[2] - (longlong)puVar1);
  puStack_20 = puVar1;
  if ((undefined1 *)param_2[3] < puVar3) {
    (**(code **)*param_2)(param_2,puVar3);
  }
  memmove(param_2[1] + param_2[2],puVar1,auStack_23 + -(longlong)puVar1);
  param_2[2] = puVar3;
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_58);
  return;
}

