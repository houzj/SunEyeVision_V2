
undefined8 * FUN_18008e200(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  longlong lVar5;
  undefined8 *puVar6;
  
  for (; param_1 != param_2; param_1 = (undefined8 *)((longlong)param_1 + 0x104)) {
    if (param_3 != (undefined8 *)0x0) {
      lVar5 = 2;
      puVar4 = param_1;
      puVar6 = param_3;
      do {
        uVar3 = puVar4[1];
        puVar1 = puVar6 + 0x10;
        puVar2 = puVar4 + 0x10;
        *puVar6 = *puVar4;
        puVar6[1] = uVar3;
        uVar3 = puVar4[3];
        puVar6[2] = puVar4[2];
        puVar6[3] = uVar3;
        uVar3 = puVar4[5];
        puVar6[4] = puVar4[4];
        puVar6[5] = uVar3;
        uVar3 = puVar4[7];
        puVar6[6] = puVar4[6];
        puVar6[7] = uVar3;
        uVar3 = puVar4[9];
        puVar6[8] = puVar4[8];
        puVar6[9] = uVar3;
        uVar3 = puVar4[0xb];
        puVar6[10] = puVar4[10];
        puVar6[0xb] = uVar3;
        uVar3 = puVar4[0xd];
        puVar6[0xc] = puVar4[0xc];
        puVar6[0xd] = uVar3;
        uVar3 = puVar4[0xf];
        puVar6[0xe] = puVar4[0xe];
        puVar6[0xf] = uVar3;
        lVar5 = lVar5 + -1;
        puVar4 = puVar2;
        puVar6 = puVar1;
      } while (lVar5 != 0);
      *(undefined4 *)puVar1 = *(undefined4 *)puVar2;
    }
    param_3 = (undefined8 *)((longlong)param_3 + 0x104);
  }
  return param_3;
}

