
void FUN_18008d290(longlong *param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  undefined4 uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  longlong lVar7;
  
  puVar4 = (undefined8 *)param_1[1];
  if ((param_2 < puVar4) && (puVar6 = (undefined8 *)*param_1, puVar6 <= param_2)) {
    if (puVar4 == (undefined8 *)param_1[2]) {
      FUN_18008d660(param_1);
    }
    if ((undefined8 *)param_1[1] == (undefined8 *)0x0) goto LAB_18008d3cc;
    lVar7 = 2;
    puVar4 = (undefined8 *)((((longlong)param_2 - (longlong)puVar6) / 0x104) * 0x104 + *param_1);
    puVar5 = (undefined8 *)param_1[1];
    do {
      uVar2 = puVar4[1];
      puVar6 = puVar5 + 0x10;
      puVar1 = puVar4 + 0x10;
      *puVar5 = *puVar4;
      puVar5[1] = uVar2;
      uVar2 = puVar4[3];
      puVar5[2] = puVar4[2];
      puVar5[3] = uVar2;
      uVar2 = puVar4[5];
      puVar5[4] = puVar4[4];
      puVar5[5] = uVar2;
      uVar2 = puVar4[7];
      puVar5[6] = puVar4[6];
      puVar5[7] = uVar2;
      uVar2 = puVar4[9];
      puVar5[8] = puVar4[8];
      puVar5[9] = uVar2;
      uVar2 = puVar4[0xb];
      puVar5[10] = puVar4[10];
      puVar5[0xb] = uVar2;
      uVar2 = puVar4[0xd];
      puVar5[0xc] = puVar4[0xc];
      puVar5[0xd] = uVar2;
      uVar2 = puVar4[0xf];
      puVar5[0xe] = puVar4[0xe];
      puVar5[0xf] = uVar2;
      lVar7 = lVar7 + -1;
      puVar4 = puVar1;
      puVar5 = puVar6;
    } while (lVar7 != 0);
    uVar3 = *(undefined4 *)puVar1;
  }
  else {
    if (puVar4 == (undefined8 *)param_1[2]) {
      FUN_18008d660(param_1);
    }
    if ((undefined8 *)param_1[1] == (undefined8 *)0x0) goto LAB_18008d3cc;
    lVar7 = 2;
    puVar4 = (undefined8 *)param_1[1];
    do {
      uVar2 = param_2[1];
      puVar6 = puVar4 + 0x10;
      puVar5 = param_2 + 0x10;
      *puVar4 = *param_2;
      puVar4[1] = uVar2;
      uVar2 = param_2[3];
      puVar4[2] = param_2[2];
      puVar4[3] = uVar2;
      uVar2 = param_2[5];
      puVar4[4] = param_2[4];
      puVar4[5] = uVar2;
      uVar2 = param_2[7];
      puVar4[6] = param_2[6];
      puVar4[7] = uVar2;
      uVar2 = param_2[9];
      puVar4[8] = param_2[8];
      puVar4[9] = uVar2;
      uVar2 = param_2[0xb];
      puVar4[10] = param_2[10];
      puVar4[0xb] = uVar2;
      uVar2 = param_2[0xd];
      puVar4[0xc] = param_2[0xc];
      puVar4[0xd] = uVar2;
      uVar2 = param_2[0xf];
      puVar4[0xe] = param_2[0xe];
      puVar4[0xf] = uVar2;
      lVar7 = lVar7 + -1;
      puVar4 = puVar6;
      param_2 = puVar5;
    } while (lVar7 != 0);
    uVar3 = *(undefined4 *)puVar5;
  }
  *(undefined4 *)puVar6 = uVar3;
LAB_18008d3cc:
  param_1[1] = param_1[1] + 0x104;
  return;
}

