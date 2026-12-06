
undefined8 * FUN_1800e4aa0(undefined8 *param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  
  if (param_1 != param_2) {
    FUN_180070280();
    uVar3 = *param_1;
    *param_1 = *param_2;
    *param_2 = uVar3;
    uVar3 = param_1[1];
    param_1[1] = param_2[1];
    param_2[1] = uVar3;
  }
  puVar1 = param_2 + 2;
  puVar2 = param_1 + 2;
  if (puVar2 != puVar1) {
    FUN_180070280(puVar2);
    uVar3 = *puVar2;
    *puVar2 = *puVar1;
    *puVar1 = uVar3;
    uVar3 = param_1[3];
    param_1[3] = param_2[3];
    param_2[3] = uVar3;
  }
  return param_1;
}

