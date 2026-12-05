
void FUN_1806fd090(longlong param_1,undefined8 *param_2)

{
  int iVar1;
  longlong lVar2;
  int *piVar3;
  longlong lVar4;
  undefined8 uVar5;
  bool bVar6;
  int aiStack_e8 [6];
  undefined8 uStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  undefined4 uStack_b8;
  int aiStack_b0 [2];
  undefined8 uStack_a8;
  undefined8 uStack_90;
  undefined8 uStack_88;
  longlong lStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  int iStack_48;
  int iStack_44;
  int iStack_40;
  int iStack_3c;
  int iStack_38;
  int iStack_34;
  int iStack_30;
  int iStack_2c;
  
  uStack_b8 = 0;
  piVar3 = (int *)*param_2;
  iVar1 = *piVar3;
  lVar2 = *(longlong *)(piVar3 + 2);
  uStack_70 = *(undefined8 *)(piVar3 + 4);
  uStack_68 = *(undefined8 *)(piVar3 + 6);
  uStack_60 = *(undefined8 *)(piVar3 + 8);
  lVar4 = *(longlong *)(piVar3 + 10);
  if (*(char *)(param_1 + 0x44) == '\0') {
    aiStack_e8[0] = 0;
    aiStack_e8[1] = 0;
    uStack_d0 = 0;
    aiStack_b0[0] = 2;
    uStack_a8 = 0;
    uStack_88 = 0;
    piVar3 = aiStack_b0;
    uStack_90 = 0;
  }
  else {
    aiStack_e8[0] = 1;
    aiStack_e8[2] = 0;
    aiStack_e8[3] = 0;
    uStack_c8 = 0;
    piVar3 = aiStack_e8;
    uStack_c0 = **(undefined8 **)(param_1 + 0x48);
  }
  iStack_48 = (int)*(longlong *)(piVar3 + 2);
  iStack_44 = piVar3[3];
  iStack_40 = piVar3[4];
  iStack_3c = piVar3[5];
  iStack_38 = piVar3[6];
  iStack_34 = piVar3[7];
  iStack_30 = piVar3[8];
  iStack_2c = piVar3[9];
  if (iVar1 == *piVar3) {
    if (iVar1 == 0) {
      return;
    }
    if (iVar1 == 1) {
      bVar6 = lVar4 == *(longlong *)(piVar3 + 10);
    }
    else {
      bVar6 = lVar2 == *(longlong *)(piVar3 + 2);
    }
    if (bVar6) {
      return;
    }
  }
  if (iVar1 == 1) {
    uVar5 = *(undefined8 *)(lVar4 + 0x20);
  }
  else {
    uVar5 = *(undefined8 *)(lVar2 + 0x10);
  }
  lStack_78 = lVar2;
  FUN_1806fa900(param_2 + 2,uVar5);
  if (iVar1 == 1) {
    lVar4 = *(longlong *)(lVar4 + 0x20);
  }
  else {
    lVar4 = *(longlong *)(lVar2 + 0x10);
  }
  *(undefined4 *)(param_2 + 5) = *(undefined4 *)(lVar4 + 0x18);
  param_2[4] = *(undefined8 *)(lVar4 + 0x10);
  return;
}

