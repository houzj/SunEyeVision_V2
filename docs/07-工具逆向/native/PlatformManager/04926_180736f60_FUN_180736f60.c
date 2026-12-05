
undefined8 * FUN_180736f60(undefined8 param_1,undefined8 *param_2,undefined4 param_3)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  int iVar7;
  ulonglong uVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  int iVar12;
  longlong lVar13;
  uint uStackX_20;
  undefined4 uStackX_24;
  int iStack_168;
  int aiStack_164 [3];
  undefined8 uStack_158;
  undefined8 uStack_150;
  undefined8 uStack_148;
  undefined8 uStack_140;
  undefined8 uStack_138;
  code *pcStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  undefined4 uStack_118;
  undefined4 uStack_114;
  undefined8 uStack_110;
  undefined8 uStack_108;
  undefined4 uStack_100;
  longlong lStack_f8;
  ulonglong uStack_f0;
  undefined4 auStack_e8 [2];
  longlong lStack_e0;
  ulonglong uStack_c0;
  ulonglong uStack_b8;
  ulonglong auStack_b0 [13];
  undefined8 uStack_48;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  
  iVar12 = 0;
  uStack_108 = 0;
  uStack_110 = 0;
  if (param_2 == (undefined8 *)0x0) {
    func_0x00018073b9b0(&uStack_158);
  }
  else {
    uStack_158 = *param_2;
    uStack_150 = param_2[1];
    uStack_148 = param_2[2];
    uStack_140 = param_2[3];
    uStack_138 = param_2[4];
    pcStack_130 = (code *)param_2[5];
    uStack_128 = param_2[6];
    uStack_120 = param_2[7];
    uStack_118 = *(undefined4 *)(param_2 + 8);
    uStack_114 = *(undefined4 *)((longlong)param_2 + 0x44);
    uStack_110 = param_2[9];
    uStack_108 = param_2[10];
  }
  uStack_100 = param_3;
  lStack_f8 = func_0x00018073b8d0(&uStack_158,param_1,5);
  puVar9 = (undefined8 *)0x0;
  if (lStack_f8 != 0) {
    uVar8 = FUN_180736420(&uStack_158,lStack_f8);
    if (uVar8 == 0) {
      uVar8 = FUN_1807362a0(&uStack_158,lStack_f8);
      if (uVar8 == 0) {
        iVar12 = -1;
      }
      uStack_3c = 0;
      iVar7 = func_0x00018073b8f0(&uStack_158,lStack_f8,uVar8,0);
      if (iVar7 != 0) {
        iVar12 = -1;
      }
      iVar7 = FUN_180736640(&uStack_158,lStack_f8,&uStackX_20);
      if (iVar7 != 0) {
        iVar12 = -1;
      }
      iVar7 = FUN_180736890(&uStack_158,lStack_f8,&iStack_168);
      if (iVar7 != 0) {
        iVar12 = -1;
      }
      iVar7 = FUN_180736890(&uStack_158,lStack_f8,aiStack_164);
      if (iVar7 != 0) {
        iVar12 = -1;
      }
      iVar7 = FUN_180736890(&uStack_158,lStack_f8,&uStackX_20);
      uStack_f0 = (ulonglong)uStackX_20;
      if (iVar7 != 0) {
        iVar12 = -1;
      }
      iVar7 = FUN_180736890(&uStack_158,lStack_f8,&uStackX_20);
      if (iVar7 != 0) {
        iVar12 = -1;
      }
      if (((uStackX_20 != uStack_f0) || (aiStack_164[0] != 0)) || (iStack_168 != 0)) {
        iVar12 = -0x67;
      }
      iVar7 = FUN_180736640(&uStack_158,lStack_f8,&uStackX_20);
      uStack_b8 = (ulonglong)uStackX_20;
      if (iVar7 != 0) {
        iVar12 = -1;
      }
      iVar7 = FUN_180736640(&uStack_158,lStack_f8,&uStackX_20);
      auStack_b0[0] = (ulonglong)uStackX_20;
      if (iVar7 != 0) {
        iVar12 = -1;
      }
      iVar7 = FUN_180736890(&uStack_158,lStack_f8,auStack_e8);
    }
    else {
      uStack_3c = 1;
      iVar7 = func_0x00018073b8f0(&uStack_158,lStack_f8,uVar8,0);
      if (iVar7 != 0) {
        iVar12 = -1;
      }
      iVar7 = FUN_180736640(&uStack_158,lStack_f8,&uStackX_20);
      if (iVar7 != 0) {
        iVar12 = -1;
      }
      iVar7 = FUN_180736710(&uStack_158,lStack_f8,&uStackX_20);
      if (iVar7 != 0) {
        iVar12 = -1;
      }
      iVar7 = FUN_180736890(&uStack_158,lStack_f8,&uStackX_20);
      if (iVar7 != 0) {
        iVar12 = -1;
      }
      iVar7 = FUN_180736890(&uStack_158,lStack_f8,&uStackX_20);
      if (iVar7 != 0) {
        iVar12 = -1;
      }
      iVar7 = FUN_180736640(&uStack_158,lStack_f8,&iStack_168);
      if (iVar7 != 0) {
        iVar12 = -1;
      }
      iVar7 = FUN_180736640(&uStack_158,lStack_f8,aiStack_164);
      if (iVar7 != 0) {
        iVar12 = -1;
      }
      iVar7 = FUN_180736710(&uStack_158,lStack_f8,&uStack_f0);
      if (iVar7 != 0) {
        iVar12 = -1;
      }
      iVar7 = FUN_180736710(&uStack_158,lStack_f8,&uStackX_20);
      if (iVar7 != 0) {
        iVar12 = -1;
      }
      if (((CONCAT44(uStackX_24,uStackX_20) != uStack_f0) || (aiStack_164[0] != 0)) ||
         (iStack_168 != 0)) {
        iVar12 = -0x67;
      }
      iVar7 = FUN_180736710(&uStack_158,lStack_f8,&uStack_b8);
      if (iVar7 != 0) {
        iVar12 = -1;
      }
      iVar7 = FUN_180736710(&uStack_158,lStack_f8,auStack_b0);
      auStack_e8[0] = 0;
    }
    if (iVar7 != 0) {
      iVar12 = -1;
    }
    if ((uVar8 < auStack_b0[0] + uStack_b8) || (iVar12 != 0)) {
      (*pcStack_130)(uStack_120,lStack_f8);
      puVar9 = (undefined8 *)0x0;
    }
    else {
      uStack_48 = 0;
      uStack_40 = 0;
      lStack_e0 = (uVar8 - auStack_b0[0]) - uStack_b8;
      uStack_c0 = uVar8;
      puVar9 = (undefined8 *)malloc(0x138);
      if (puVar9 != (undefined8 *)0x0) {
        lVar13 = 2;
        puVar5 = &uStack_158;
        puVar6 = puVar9;
        do {
          puVar11 = puVar6;
          puVar10 = puVar5;
          uVar4 = puVar10[1];
          *puVar11 = *puVar10;
          puVar11[1] = uVar4;
          uVar4 = puVar10[3];
          puVar11[2] = puVar10[2];
          puVar11[3] = uVar4;
          uVar4 = puVar10[5];
          puVar11[4] = puVar10[4];
          puVar11[5] = uVar4;
          uVar4 = puVar10[7];
          puVar11[6] = puVar10[6];
          puVar11[7] = uVar4;
          uVar4 = puVar10[9];
          puVar11[8] = puVar10[8];
          puVar11[9] = uVar4;
          uVar4 = puVar10[0xb];
          puVar11[10] = puVar10[10];
          puVar11[0xb] = uVar4;
          uVar4 = puVar10[0xd];
          puVar11[0xc] = puVar10[0xc];
          puVar11[0xd] = uVar4;
          uVar4 = puVar10[0xf];
          puVar11[0xe] = puVar10[0xe];
          puVar11[0xf] = uVar4;
          lVar13 = lVar13 + -1;
          puVar5 = puVar10 + 0x10;
          puVar6 = puVar11 + 0x10;
        } while (lVar13 != 0);
        uVar4 = puVar10[0x11];
        puVar11[0x10] = puVar10[0x10];
        puVar11[0x11] = uVar4;
        uVar1 = *(undefined4 *)((longlong)puVar10 + 0x94);
        uVar2 = *(undefined4 *)(puVar10 + 0x13);
        uVar3 = *(undefined4 *)((longlong)puVar10 + 0x9c);
        *(undefined4 *)(puVar11 + 0x12) = *(undefined4 *)(puVar10 + 0x12);
        *(undefined4 *)((longlong)puVar11 + 0x94) = uVar1;
        *(undefined4 *)(puVar11 + 0x13) = uVar2;
        *(undefined4 *)((longlong)puVar11 + 0x9c) = uVar3;
        uVar1 = *(undefined4 *)((longlong)puVar10 + 0xa4);
        uVar2 = *(undefined4 *)(puVar10 + 0x15);
        uVar3 = *(undefined4 *)((longlong)puVar10 + 0xac);
        *(undefined4 *)(puVar11 + 0x14) = *(undefined4 *)(puVar10 + 0x14);
        *(undefined4 *)((longlong)puVar11 + 0xa4) = uVar1;
        *(undefined4 *)(puVar11 + 0x15) = uVar2;
        *(undefined4 *)((longlong)puVar11 + 0xac) = uVar3;
        puVar11[0x16] = puVar10[0x16];
        FUN_180736a90(puVar9);
      }
    }
  }
  return puVar9;
}

