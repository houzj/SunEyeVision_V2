
void FUN_180034430(ulonglong *param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  puVar1 = (undefined8 *)param_1[1];
  if ((param_2 < puVar1) && (puVar2 = (undefined8 *)*param_1, puVar2 <= param_2)) {
    if (puVar1 == (undefined8 *)param_1[2]) {
      FUN_180036310(param_1);
    }
    puVar2 = (undefined8 *)((((longlong)param_2 - (longlong)puVar2) / 0x38) * 0x38 + *param_1);
    puVar1 = (undefined8 *)param_1[1];
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = *puVar2;
      puVar1[1] = puVar2[1];
      puVar1[2] = puVar2[2];
      puVar1[3] = puVar2[3];
      FUN_18003a650(puVar1 + 4,puVar2 + 4,param_3,param_4,uVar3);
    }
  }
  else {
    if (puVar1 == (undefined8 *)param_1[2]) {
      FUN_180036310(param_1);
    }
    puVar1 = (undefined8 *)param_1[1];
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = *param_2;
      puVar1[1] = param_2[1];
      puVar1[2] = param_2[2];
      puVar1[3] = param_2[3];
      FUN_18003a650(puVar1 + 4,param_2 + 4,param_3,param_4,uVar3);
    }
  }
  param_1[1] = param_1[1] + 0x38;
  return;
}

