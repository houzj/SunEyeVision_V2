
undefined8 * FUN_1806ff4f0(longlong *param_1,undefined8 *param_2,int *param_3)

{
  undefined8 *puVar1;
  longlong *plVar2;
  undefined8 uVar3;
  longlong *plVar4;
  int *piVar5;
  ulonglong uVar6;
  longlong *plVar7;
  undefined8 *puVar8;
  undefined1 auStack_f8 [4];
  undefined4 uStack_f4;
  int iStack_e8;
  int iStack_e4;
  undefined8 uStack_e0;
  int iStack_d8;
  int iStack_d4;
  int iStack_d0;
  int iStack_cc;
  undefined8 uStack_c8;
  undefined8 *puStack_c0;
  int iStack_b8;
  int iStack_b4;
  int iStack_b0;
  int iStack_ac;
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  int iStack_98;
  int iStack_94;
  int iStack_90;
  int iStack_8c;
  int iStack_88;
  int iStack_84;
  int iStack_80;
  int iStack_7c;
  undefined8 uStack_78;
  int aiStack_70 [2];
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_f4 = 0;
  if (*param_1 == 0) {
    if (*param_3 == 1) {
      puVar8 = *(undefined8 **)(*(longlong *)(param_3 + 10) + 0x20);
    }
    else {
      puVar8 = *(undefined8 **)(*(longlong *)(param_3 + 2) + 0x10);
    }
    if (puVar8 != (undefined8 *)0x0) {
      if ((*(int *)(puVar8 + 1) == 9) &&
         (puVar1 = (undefined8 *)*puVar8, puVar1 != (undefined8 *)0x0)) {
        if (0xf < (ulonglong)puVar1[3]) {
          func_0x000180745cac(*puVar1);
        }
        puVar1[3] = 0xf;
        puVar1[2] = 0;
        *(undefined1 *)puVar1 = 0;
        func_0x000180745cac(puVar1);
      }
      func_0x000180745cac(puVar8);
    }
  }
  if (*param_3 == 1) {
    puStack_c0 = *(undefined8 **)(param_3 + 10);
    *(undefined8 *)(param_3 + 10) = *puStack_c0;
    iStack_e8 = 1;
    uStack_e0 = 0;
    uStack_c8 = 0;
    piVar5 = &iStack_e8;
  }
  else {
    iStack_b8 = param_3[2];
    iStack_b4 = param_3[3];
    iStack_b0 = param_3[4];
    iStack_ac = param_3[5];
    iStack_e8 = param_3[6];
    iStack_e4 = param_3[7];
    uStack_e0 = *(undefined8 *)(param_3 + 8);
    FUN_1806fa360();
    aiStack_70[0] = 2;
    uStack_68 = CONCAT44(iStack_b4,iStack_b8);
    uStack_60 = CONCAT44(iStack_ac,iStack_b0);
    uStack_58 = CONCAT44(iStack_e4,iStack_e8);
    uStack_50 = uStack_e0;
    uStack_48 = 0;
    piVar5 = aiStack_70;
  }
  uStack_a0 = *(undefined8 *)(piVar5 + 2);
  uStack_a8 = *(undefined8 *)piVar5;
  uVar3 = uStack_a0;
  iStack_d8 = piVar5[6];
  iStack_d4 = piVar5[7];
  iStack_98 = piVar5[4];
  iStack_94 = piVar5[5];
  iStack_90 = iStack_d8;
  iStack_8c = iStack_d4;
  iStack_d0 = piVar5[8];
  iStack_cc = piVar5[9];
  iStack_80 = piVar5[10];
  iStack_7c = piVar5[0xb];
  plVar4 = *(longlong **)(piVar5 + 10);
  iStack_88 = iStack_d0;
  iStack_84 = iStack_cc;
  if (*(char *)((longlong)param_1 + 0xc) == '\0') {
    uStack_a0._4_4_ = (undefined4)((ulonglong)uStack_a0 >> 0x20);
    iStack_e8 = (int)uStack_a0;
    iStack_e4 = uStack_a0._4_4_;
    uStack_e0 = *(undefined8 *)(piVar5 + 4);
    uStack_a0 = uVar3;
    FUN_1806ffbe0(param_1[2],&iStack_e8);
  }
  else {
    plVar2 = (longlong *)param_1[2];
    uVar6 = FUN_1806fa5a0(auStack_f8,plVar4 + 2);
    uVar6 = uVar6 & plVar2[7];
    if ((ulonglong)plVar2[8] <= uVar6) {
      uVar6 = uVar6 + (-1 - ((ulonglong)plVar2[7] >> 1));
    }
    plVar7 = (longlong *)(plVar2[3] + uVar6 * 0x10);
    if ((longlong *)plVar7[1] == plVar4) {
      if ((longlong *)*plVar7 == plVar4) {
        *plVar7 = *plVar2;
        *(longlong *)(plVar2[3] + 8 + uVar6 * 0x10) = *plVar2;
      }
      else {
        plVar7[1] = plVar4[1];
      }
    }
    else if ((longlong *)*plVar7 == plVar4) {
      *plVar7 = *plVar4;
    }
    *(longlong *)plVar4[1] = *plVar4;
    *(longlong *)(*plVar4 + 8) = plVar4[1];
    plVar2[1] = plVar2[1] + -1;
    if (((int)plVar4[3] == 9) && (puVar8 = (undefined8 *)plVar4[2], puVar8 != (undefined8 *)0x0)) {
      if (0xf < (ulonglong)puVar8[3]) {
        func_0x000180745cac(*puVar8);
      }
      puVar8[3] = 0xf;
      puVar8[2] = 0;
      *(undefined1 *)puVar8 = 0;
      func_0x000180745cac(puVar8);
    }
    if (plVar2[2] == 0) {
      free(plVar4);
    }
  }
  uVar3 = *(undefined8 *)(param_3 + 2);
  *param_2 = *(undefined8 *)param_3;
  param_2[1] = uVar3;
  uVar3 = *(undefined8 *)(param_3 + 6);
  param_2[2] = *(undefined8 *)(param_3 + 4);
  param_2[3] = uVar3;
  uVar3 = *(undefined8 *)(param_3 + 10);
  param_2[4] = *(undefined8 *)(param_3 + 8);
  param_2[5] = uVar3;
  return param_2;
}

