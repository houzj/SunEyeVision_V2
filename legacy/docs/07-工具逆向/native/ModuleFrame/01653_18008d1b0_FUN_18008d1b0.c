
void FUN_18008d1b0(ulonglong *param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  
  puVar1 = (undefined8 *)param_1[1];
  if ((param_2 < puVar1) && (puVar3 = (undefined8 *)*param_1, puVar3 <= param_2)) {
    if (puVar1 == (undefined8 *)param_1[2]) {
      FUN_18008d5c0(param_1);
    }
    puVar1 = (undefined8 *)param_1[1];
    puVar3 = (undefined8 *)((((longlong)param_2 - (longlong)puVar3) / 0x2c) * 0x2c + *param_1);
    if (puVar1 != (undefined8 *)0x0) {
      uVar2 = puVar3[1];
      *puVar1 = *puVar3;
      puVar1[1] = uVar2;
      uVar2 = puVar3[3];
      puVar1[2] = puVar3[2];
      puVar1[3] = uVar2;
      puVar1[4] = puVar3[4];
      *(undefined4 *)(puVar1 + 5) = *(undefined4 *)(puVar3 + 5);
      param_1[1] = param_1[1] + 0x2c;
      return;
    }
  }
  else {
    if (puVar1 == (undefined8 *)param_1[2]) {
      FUN_18008d5c0(param_1);
    }
    puVar1 = (undefined8 *)param_1[1];
    if (puVar1 != (undefined8 *)0x0) {
      uVar2 = param_2[1];
      *puVar1 = *param_2;
      puVar1[1] = uVar2;
      uVar2 = param_2[3];
      puVar1[2] = param_2[2];
      puVar1[3] = uVar2;
      puVar1[4] = param_2[4];
      *(undefined4 *)(puVar1 + 5) = *(undefined4 *)(param_2 + 5);
    }
  }
  param_1[1] = param_1[1] + 0x2c;
  return;
}

