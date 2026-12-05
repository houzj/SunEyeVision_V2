
void FUN_180192650(ulonglong *param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  
  puVar1 = (undefined8 *)param_1[1];
  if ((param_2 < puVar1) && (puVar3 = (undefined8 *)*param_1, puVar3 <= param_2)) {
    if (puVar1 == (undefined8 *)param_1[2]) {
      FUN_18018feb0(param_1,1);
    }
    puVar1 = (undefined8 *)param_1[1];
    puVar3 = (undefined8 *)((((longlong)param_2 - (longlong)puVar3) / 0x1c) * 0x1c + *param_1);
    if (puVar1 != (undefined8 *)0x0) {
      uVar2 = puVar3[1];
      *puVar1 = *puVar3;
      puVar1[1] = uVar2;
      puVar1[2] = puVar3[2];
      *(undefined4 *)(puVar1 + 3) = *(undefined4 *)(puVar3 + 3);
      param_1[1] = param_1[1] + 0x1c;
      return;
    }
  }
  else {
    if (puVar1 == (undefined8 *)param_1[2]) {
      FUN_18018feb0(param_1,1);
    }
    puVar1 = (undefined8 *)param_1[1];
    if (puVar1 != (undefined8 *)0x0) {
      uVar2 = param_2[1];
      *puVar1 = *param_2;
      puVar1[1] = uVar2;
      puVar1[2] = param_2[2];
      *(undefined4 *)(puVar1 + 3) = *(undefined4 *)(param_2 + 3);
    }
  }
  param_1[1] = param_1[1] + 0x1c;
  return;
}

