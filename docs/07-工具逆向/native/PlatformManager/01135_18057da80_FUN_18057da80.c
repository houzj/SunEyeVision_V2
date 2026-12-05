
/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18057da80(undefined8 param_1,undefined8 *param_2,longlong param_3,undefined8 param_4,
                  ulonglong param_5,longlong param_6,ulonglong param_7)

{
  undefined4 uVar1;
  undefined4 uVar2;
  ulonglong uVar3;
  char cVar4;
  uint uVar5;
  int iVar6;
  undefined4 uVar7;
  undefined8 *puVar8;
  undefined8 uVar9;
  longlong lVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  ulonglong uVar13;
  ulonglong uVar14;
  undefined1 auStack_128 [32];
  undefined4 uStack_108;
  undefined8 uStack_100;
  undefined4 uStack_f8;
  undefined8 uStack_f0;
  undefined4 uStack_e8;
  undefined4 uStack_e0;
  undefined4 uStack_d8;
  undefined4 uStack_d0;
  undefined4 uStack_c8;
  undefined4 uStack_c0;
  ulonglong uStack_b8;
  undefined4 uStack_b0;
  undefined4 uStack_a8;
  undefined4 uStack_a0;
  undefined4 uStack_98;
  uint uStack_88;
  undefined4 uStack_84;
  int aiStack_80 [4];
  undefined8 *puStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined4 uStack_40;
  ulonglong uStack_38;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_128;
  if ((param_3 == 0) || (param_6 == 0)) goto code_r0x00018057dfc6;
  uVar14 = 0;
  uStack_84 = 0;
  uStack_60 = 0;
  uStack_58 = 0;
  uStack_50 = 0;
  uStack_48 = 0;
  uStack_40 = 0;
  puVar8 = (undefined8 *)func_0x000180745d3c(0x40000,0x180878bb9);
  puStack_70 = puVar8;
  if (puVar8 == (undefined8 *)0x0) goto code_r0x00018057dfc6;
  if (param_5 == 0) {
    uStack_98 = 1;
    uStack_a0 = 0x800;
    uStack_a8 = 0x24;
    uStack_b0 = 0;
    uStack_b8 = 0;
    uStack_c0 = 0;
    uStack_c8 = 8;
    uStack_d0 = 0xfffffff1;
    uStack_d8 = 0;
    uStack_e0 = 0;
    uStack_e8 = 8;
    uStack_f0 = 0;
    uStack_f8 = 0;
    uStack_100 = 0;
    uStack_108 = 0;
    uVar5 = FUN_1807392c0(*param_2,param_3,&uStack_60,0);
    param_5 = (ulonglong)uVar5;
    uVar3 = param_7;
    if (uVar5 != 0) {
      uStack_88 = uVar5;
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar9 = FUN_18057a310();
        uStack_100 = CONCAT44(uStack_100._4_4_,uVar5);
        uStack_108 = 0xa77;
        FUN_18057a4b0(uVar9,4,&UNK_1807c9660,&UNK_1807c97a8);
      }
      uStack_88 = 0xe0000201;
      aiStack_80[2] = 0xe0000201;
      func_0x0001807464e2(aiStack_80 + 2,&UNK_18084e2c8);
      goto code_r0x00018057dc1c;
    }
  }
  else {
code_r0x00018057dc1c:
    lVar10 = -1;
    do {
      lVar10 = lVar10 + 1;
    } while (*(char *)(param_5 + lVar10) != '\0');
    if (lVar10 == 0) {
      uStack_98 = 1;
      uStack_a0 = 0x800;
      uStack_a8 = 0x24;
      uStack_b0 = 0;
      uStack_b8 = 0;
      uStack_c0 = 0;
      uStack_c8 = 8;
      uStack_d0 = 0xfffffff1;
      uStack_d8 = 0;
      uStack_e0 = 0;
      uStack_e8 = 8;
      uStack_f0 = 0;
      uStack_f8 = 0;
      uStack_100 = 0;
      uStack_108 = 0;
      uVar5 = FUN_1807392c0(*param_2,param_3,&uStack_60,0);
      param_5 = (ulonglong)uVar5;
      uVar3 = param_7;
      if (uVar5 == 0) goto code_r0x00018057dea0;
      uStack_88 = uVar5;
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar9 = FUN_18057a310();
        uStack_100 = CONCAT44(uStack_100._4_4_,uVar5);
        uStack_108 = 0xa84;
        FUN_18057a4b0(uVar9,4,&UNK_1807c9660,&UNK_1807c97a8);
      }
      uStack_88 = 0xe0000201;
      aiStack_80[3] = 0xe0000201;
      func_0x0001807464e2(aiStack_80 + 3,&UNK_18084e2c8);
    }
    iVar6 = FUN_18057e300(param_6,&param_7,puVar8,&uStack_84);
    uStack_88 = iVar6;
    if (iVar6 != 0) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar9 = FUN_18057a310();
        uStack_100 = CONCAT44(uStack_100._4_4_,iVar6);
        uStack_108 = 0xa8e;
        FUN_18057a4b0(uVar9,4,&UNK_1807c97d0,&UNK_1807c97a8);
      }
      aiStack_80[0] = iVar6;
      func_0x0001807464e2(aiStack_80,&UNK_18084e2c8);
    }
    uStack_98 = 1;
    uStack_a0 = 0x800;
    uStack_a8 = 0x24;
    uStack_b0 = uStack_84;
    uStack_c0 = 0;
    uStack_c8 = 8;
    uStack_d0 = 0xfffffff1;
    uStack_d8 = 0;
    uStack_e0 = 0;
    uStack_e8 = 8;
    uStack_f0 = 0;
    uStack_f8 = 0;
    uStack_100 = 0;
    uStack_108 = 0;
    uStack_b8 = param_5;
    uVar5 = FUN_1807392c0(*param_2,param_3,&uStack_60,0);
    uVar3 = param_7;
    if (uVar5 != 0) {
      uStack_88 = uVar5;
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar9 = FUN_18057a310();
        uStack_100 = CONCAT44(uStack_100._4_4_,uVar5);
        uStack_108 = 0xa96;
        FUN_18057a4b0(uVar9,4,&UNK_1807c9660,&UNK_1807c97a8);
      }
      uStack_88 = 0xe0000201;
      aiStack_80[1] = 0xe0000201;
      func_0x0001807464e2(aiStack_80 + 1,&UNK_18084e2c8);
      uVar5 = uStack_88;
      uVar3 = param_7;
    }
  }
code_r0x00018057dea0:
  while( true ) {
    uStack_88 = uVar5;
    uVar13 = uVar3 - uVar14;
    if (uVar13 < 0x40001) {
      func_0x000180746604(puVar8,param_6 + uVar14,uVar13);
    }
    else {
      puVar11 = (undefined8 *)(param_6 + uVar14);
      lVar10 = 0x800;
      puVar12 = puVar8;
      do {
        uVar9 = puVar11[1];
        *puVar12 = *puVar11;
        puVar12[1] = uVar9;
        uVar9 = puVar11[3];
        puVar12[2] = puVar11[2];
        puVar12[3] = uVar9;
        uVar9 = puVar11[5];
        puVar12[4] = puVar11[4];
        puVar12[5] = uVar9;
        uVar9 = puVar11[7];
        puVar12[6] = puVar11[6];
        puVar12[7] = uVar9;
        uVar9 = puVar11[9];
        puVar12[8] = puVar11[8];
        puVar12[9] = uVar9;
        uVar9 = puVar11[0xb];
        puVar12[10] = puVar11[10];
        puVar12[0xb] = uVar9;
        uVar7 = *(undefined4 *)((longlong)puVar11 + 100);
        uVar1 = *(undefined4 *)(puVar11 + 0xd);
        uVar2 = *(undefined4 *)((longlong)puVar11 + 0x6c);
        *(undefined4 *)(puVar12 + 0xc) = *(undefined4 *)(puVar11 + 0xc);
        *(undefined4 *)((longlong)puVar12 + 100) = uVar7;
        *(undefined4 *)(puVar12 + 0xd) = uVar1;
        *(undefined4 *)((longlong)puVar12 + 0x6c) = uVar2;
        uVar9 = puVar11[0xf];
        puVar12[0xe] = puVar11[0xe];
        puVar12[0xf] = uVar9;
        puVar11 = puVar11 + 0x10;
        lVar10 = lVar10 + -1;
        puVar12 = puVar12 + 0x10;
      } while (lVar10 != 0);
      uVar13 = 0x40000;
    }
    uStack_88 = FUN_180739850(*param_2,puVar8,uVar13 & 0xffffffff);
    if (uStack_88 != 0) break;
    uVar14 = uVar14 + (uVar13 & 0xffffffff);
    uStack_88 = 0;
    if ((uVar3 <= uVar14) || (uVar5 = 0, (int)uVar13 == 0)) goto code_r0x00018057df9c;
  }
  uVar7 = FUN_180581400();
  uStack_88 = uVar7;
  cVar4 = FUN_18057a5b0(4);
  if (cVar4 != '\0') {
    uVar9 = FUN_18057a310();
    uStack_100 = CONCAT44(uStack_100._4_4_,uVar7);
    uStack_108 = 0xaaf;
    FUN_18057a4b0(uVar9,4,&UNK_1807c9808,&UNK_1807c97a8);
  }
code_r0x00018057df9c:
  func_0x000180738c00(*param_2);
  if (puVar8 != (undefined8 *)0x0) {
    ___V_YAXPEAX_Z(puVar8);
  }
code_r0x00018057dfc6:
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_128);
  return;
}

