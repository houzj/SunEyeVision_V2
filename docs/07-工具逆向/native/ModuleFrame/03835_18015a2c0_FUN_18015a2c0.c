
void FUN_18015a2c0(longlong *param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  
  puVar1 = (undefined8 *)param_1[1];
  if ((param_2 < puVar1) && (puVar2 = (undefined8 *)*param_1, puVar2 <= param_2)) {
    if (puVar1 == (undefined8 *)param_1[2]) {
      FUN_18015a230(param_1);
    }
    puVar3 = (undefined8 *)param_1[1];
    puVar1 = (undefined8 *)(*param_1 + ((longlong)param_2 - (longlong)puVar2 >> 3) * 8);
    if (puVar3 != (undefined8 *)0x0) {
      uVar4 = *puVar1;
      *puVar1 = 0;
      *puVar3 = uVar4;
      param_1[1] = param_1[1] + 8;
      return;
    }
  }
  else {
    if (puVar1 == (undefined8 *)param_1[2]) {
      FUN_18015a230(param_1);
    }
    puVar1 = (undefined8 *)param_1[1];
    if (puVar1 != (undefined8 *)0x0) {
      uVar4 = *param_2;
      *param_2 = 0;
      *puVar1 = uVar4;
    }
  }
  param_1[1] = param_1[1] + 8;
  return;
}

