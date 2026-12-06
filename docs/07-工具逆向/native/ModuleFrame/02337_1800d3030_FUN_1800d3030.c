
undefined8 * FUN_1800d3030(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  
  if (param_1 != param_2) {
    puVar4 = param_1 + 1;
    do {
      if (param_3 != (undefined8 *)0x0) {
        puVar1 = puVar4 + -1;
        *param_3 = 0;
        param_3[1] = 0;
        if (param_3 != puVar1) {
          param_3[1] = *puVar4;
          *puVar4 = 0;
          uVar3 = *param_3;
          *param_3 = *puVar1;
          *puVar1 = uVar3;
        }
        puVar1 = param_3 + 4;
        puVar2 = puVar4 + 3;
        *(undefined4 *)(param_3 + 2) = *(undefined4 *)(puVar4 + 1);
        *(undefined4 *)(param_3 + 3) = *(undefined4 *)(puVar4 + 2);
        *puVar1 = 0;
        param_3[5] = 0;
        if (puVar1 != puVar2) {
          param_3[5] = puVar4[4];
          puVar4[4] = 0;
          uVar3 = *puVar1;
          *puVar1 = *puVar2;
          *puVar2 = uVar3;
        }
      }
      param_3 = param_3 + 6;
      puVar1 = puVar4 + 5;
      puVar4 = puVar4 + 6;
    } while (puVar1 != param_2);
  }
  return param_3;
}

