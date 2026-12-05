
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f7b40(longlong *param_1,undefined8 *param_2)

{
  char cVar1;
  undefined8 *puVar2;
  undefined1 auStack_38 [32];
  undefined8 uStack_18;
  ulonglong uStack_10;
  
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_38;
  if ((uint)((int)param_1[1] - (int)*param_1) < 8) {
    cVar1 = FUN_1806f76a0(param_1,&uStack_18,8);
    if (cVar1 == '\0') {
      FUN_180745b60(uStack_10 ^ (ulonglong)auStack_38);
      return;
    }
    puVar2 = &uStack_18;
  }
  else {
    puVar2 = (undefined8 *)*param_1;
    *param_1 = (longlong)(puVar2 + 1);
  }
  *param_2 = *puVar2;
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_38);
  return;
}

