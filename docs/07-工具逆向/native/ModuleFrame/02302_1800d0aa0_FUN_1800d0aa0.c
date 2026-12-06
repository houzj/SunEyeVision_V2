
void FUN_1800d0aa0(undefined8 *param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  
  if (param_1 != param_2) {
    uVar4 = *param_1;
    puVar1 = param_1 + 2;
    *param_1 = *param_2;
    *param_2 = uVar4;
    uVar4 = param_1[1];
    param_1[1] = param_2[1];
    param_2[1] = uVar4;
    puVar2 = param_2 + 2;
    if (puVar1 != puVar2) {
      uVar4 = *puVar1;
      *puVar1 = *puVar2;
      *puVar2 = uVar4;
      uVar4 = param_1[3];
      param_1[3] = param_2[3];
      param_2[3] = uVar4;
      uVar4 = param_1[4];
      param_1[4] = param_2[4];
      param_2[4] = uVar4;
    }
    uVar4 = param_1[5];
    param_1[5] = param_2[5];
    param_2[5] = uVar4;
    uVar4 = param_1[6];
    param_1[6] = param_2[6];
    param_2[6] = uVar4;
    uVar3 = *(undefined4 *)(param_1 + 7);
    *(undefined4 *)(param_1 + 7) = *(undefined4 *)(param_2 + 7);
    *(undefined4 *)(param_2 + 7) = uVar3;
  }
  return;
}

