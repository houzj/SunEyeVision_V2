
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180646a60(longlong param_1,undefined8 *param_2)

{
  undefined1 *puVar1;
  undefined1 *puVar2;
  bool bVar3;
  undefined1 auStack_58 [32];
  undefined1 auStack_38 [21];
  undefined1 auStack_23 [3];
  undefined1 *puStack_20;
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  bVar3 = param_1 < 0;
  if (bVar3) {
    param_1 = -param_1;
  }
  puVar1 = (undefined1 *)FUN_18063c5a0(auStack_38,param_1);
  if (bVar3) {
    puVar1 = puVar1 + -1;
    *puVar1 = 0x2d;
  }
  puVar2 = auStack_23 + (param_2[2] - (longlong)puVar1);
  puStack_20 = puVar1;
  if ((undefined1 *)param_2[3] < puVar2) {
    (**(code **)*param_2)(param_2,puVar2);
  }
  memmove(param_2[1] + param_2[2],puVar1,auStack_23 + -(longlong)puVar1);
  param_2[2] = puVar2;
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_58);
  return;
}

