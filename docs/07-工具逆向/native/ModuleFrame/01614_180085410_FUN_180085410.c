
void FUN_180085410(longlong *param_1,undefined8 param_2,undefined4 *param_3)

{
  undefined4 *puVar1;
  ulonglong uVar2;
  longlong lVar3;
  undefined4 *puVar4;
  
  puVar4 = (undefined4 *)param_1[1];
  puVar1 = (undefined4 *)*param_1;
  uVar2 = (longlong)puVar4 - (longlong)puVar1 >> 2;
  if (uVar2 < 0x7d1) {
    if (1999 < uVar2) {
      return;
    }
    if ((param_3 < puVar4) && (puVar1 <= param_3)) {
      FUN_18001f010(param_1,2000 - uVar2);
      param_3 = (undefined4 *)(*param_1 + ((longlong)param_3 - (longlong)puVar1 >> 2) * 4);
    }
    else {
      FUN_18001f010(param_1,2000 - uVar2);
    }
    puVar4 = (undefined4 *)param_1[1];
    for (lVar3 = 2000 - (param_1[1] - *param_1 >> 2); lVar3 != 0; lVar3 = lVar3 + -1) {
      *puVar4 = *param_3;
      puVar4 = puVar4 + 1;
    }
    puVar4 = (undefined4 *)param_1[1];
    uVar2 = (longlong)puVar4 - *param_1 >> 2;
  }
  param_1[1] = (longlong)(puVar4 + (2000 - uVar2));
  return;
}

