
undefined8 FUN_18000dce4(int *param_1,int *param_2)

{
  undefined4 uVar1;
  undefined8 uVar2;
  int iVar3;
  undefined4 *puVar4;
  undefined4 *puVar5;
  
  if (param_1 != param_2) {
    if ((param_2[1] < *param_1) && (uVar2 = FUN_18000f0e4(), (int)uVar2 != 0)) {
      return uVar2;
    }
    puVar5 = *(undefined4 **)(param_1 + 4);
    puVar4 = *(undefined4 **)(param_2 + 4);
    iVar3 = 0;
    if (0 < *param_1) {
      do {
        uVar1 = *puVar5;
        iVar3 = iVar3 + 1;
        puVar5 = puVar5 + 1;
        *puVar4 = uVar1;
        puVar4 = puVar4 + 1;
      } while (iVar3 < *param_1);
    }
    for (; iVar3 < *param_2; iVar3 = iVar3 + 1) {
      *puVar4 = 0;
      puVar4 = puVar4 + 1;
    }
    *param_2 = *param_1;
    param_2[2] = param_1[2];
  }
  return 0;
}

