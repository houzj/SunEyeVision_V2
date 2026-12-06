
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806fde10(longlong param_1)

{
  int iVar1;
  longlong lVar2;
  undefined1 uVar3;
  undefined1 uVar4;
  undefined4 uVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  ulonglong uVar8;
  longlong lVar9;
  undefined8 *puVar10;
  undefined8 uVar11;
  undefined8 uVar12;
  longlong *plVar13;
  int *piVar14;
  longlong lVar15;
  undefined8 *puVar16;
  bool bVar17;
  undefined1 auStack_1d8 [32];
  undefined1 auStack_1b8 [8];
  ulonglong uStack_1b0;
  int aiStack_1a8 [2];
  longlong alStack_1a0 [4];
  undefined8 *puStack_180;
  undefined8 uStack_178;
  undefined8 uStack_170;
  undefined8 uStack_168;
  undefined8 uStack_160;
  undefined8 uStack_158;
  int aiStack_150 [2];
  undefined8 uStack_148;
  undefined8 uStack_130;
  undefined8 uStack_128;
  undefined1 auStack_120 [16];
  undefined1 auStack_110 [24];
  undefined8 uStack_f8;
  undefined8 uStack_f0;
  int iStack_d8;
  int iStack_d4;
  int iStack_d0;
  int iStack_cc;
  int iStack_c8;
  int iStack_c4;
  int iStack_c0;
  int iStack_bc;
  undefined1 uStack_b0;
  undefined7 uStack_af;
  undefined8 uStack_a0;
  ulonglong uStack_98;
  undefined1 uStack_90;
  undefined7 uStack_8f;
  undefined8 uStack_80;
  ulonglong uStack_78;
  int aiStack_70 [2];
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  ulonglong uStack_38;
  
  uStack_158 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_1d8;
  puVar16 = (undefined8 *)0x0;
  uStack_1b0 = uStack_1b0 & 0xffffffff00000000;
  plVar6 = (longlong *)(**(code **)(**(longlong **)(param_1 + 0x50) + 0xa8))();
  uStack_78 = 0xf;
  uStack_80 = 0;
  uStack_90 = 0;
  FUN_180577de0(&uStack_90,&UNK_180762170,3);
  puVar7 = (undefined8 *)
           (**(code **)(**(longlong **)(param_1 + 0x50) + 0xb0))
                     (*(longlong **)(param_1 + 0x50),auStack_110);
  uVar8 = FUN_1806d5a70(*puVar7,&uStack_90);
  uStack_1b0 = uVar8;
  if (0xf < uStack_78) {
    func_0x000180745cac(CONCAT71(uStack_8f,uStack_90));
  }
  uStack_78 = 0xf;
  uStack_80 = 0;
  uStack_90 = 0;
  uStack_98 = 0xf;
  uStack_a0 = 0;
  uStack_b0 = 0;
  FUN_180577de0(&uStack_b0,&UNK_1807e7858,5);
  puVar7 = (undefined8 *)
           (**(code **)(**(longlong **)(param_1 + 0x50) + 0xb0))
                     (*(longlong **)(param_1 + 0x50),auStack_120);
  lVar9 = FUN_1806d5a70(*puVar7,&uStack_b0);
  if (0xf < uStack_98) {
    func_0x000180745cac(CONCAT71(uStack_af,uStack_b0));
  }
  uStack_98 = 0xf;
  uStack_a0 = 0;
  uStack_b0 = 0;
  if (*(longlong *)(param_1 + 0x10) == 0) {
    if (*(longlong *)(param_1 + 8) == 0) {
      puVar10 = (undefined8 *)func_0x000180745d1e(0x18);
      puVar7 = puVar16;
      if (puVar10 != (undefined8 *)0x0) {
        *puVar10 = 0;
        puVar10[1] = 0;
        puVar10[2] = 0;
        puVar7 = puVar10;
      }
    }
    else {
      puVar7 = (undefined8 *)FUN_1806f9020(*(longlong *)(param_1 + 8),0);
    }
    *(undefined8 **)(param_1 + 0x10) = puVar7;
  }
  lVar15 = *(longlong *)(param_1 + 0x10);
  iVar1 = *(int *)(lVar15 + 8);
  if (0 < iVar1) {
    lVar2 = *(longlong *)(lVar15 + 0x10);
    do {
      (**(code **)(**(longlong **)(lVar2 + 8 + (longlong)puVar16 * 8) + 0x30))();
      puVar16 = (undefined8 *)((longlong)puVar16 + 1);
    } while ((longlong)puVar16 < (longlong)iVar1);
    *(undefined4 *)(lVar15 + 8) = 0;
    uVar8 = uStack_1b0;
  }
  FUN_1806feec0(param_1 + 0x38,aiStack_1a8);
  uVar3 = auStack_1b8[0];
  do {
    if (*(char *)(param_1 + 0x44) == '\0') {
      uStack_178 = 0;
      uStack_170 = uStack_f8;
      uStack_168 = uStack_f0;
      uStack_160 = 0;
      aiStack_70[0] = 2;
      uStack_68 = 0;
      uStack_60 = uStack_f8;
      uStack_58 = uStack_f0;
      uStack_50 = 0;
      uStack_48 = 0;
      piVar14 = aiStack_70;
    }
    else {
      aiStack_150[0] = 1;
      uStack_148 = 0;
      uStack_130 = 0;
      uStack_128 = **(undefined8 **)(param_1 + 0x48);
      piVar14 = aiStack_150;
    }
    iStack_d8 = (int)*(longlong *)(piVar14 + 2);
    iStack_d4 = piVar14[3];
    iStack_d0 = piVar14[4];
    iStack_cc = piVar14[5];
    iStack_c8 = piVar14[6];
    iStack_c4 = piVar14[7];
    iStack_c0 = piVar14[8];
    iStack_bc = piVar14[9];
    if (aiStack_1a8[0] == *piVar14) {
      if (aiStack_1a8[0] == 0) {
code_r0x0001806fe3aa:
        FUN_180745b60(uStack_38 ^ (ulonglong)auStack_1d8);
        return;
      }
      if (aiStack_1a8[0] == 1) {
        bVar17 = puStack_180 == *(undefined8 **)(piVar14 + 10);
      }
      else {
        bVar17 = alStack_1a0[0] == *(longlong *)(piVar14 + 2);
      }
      if (bVar17) goto code_r0x0001806fe3aa;
    }
    uVar11 = (**(code **)(**(longlong **)(param_1 + 0x50) + 0x18))();
    FUN_1806b9ae0(*(undefined8 *)(param_1 + 0x10),uVar11,uVar3);
    if (aiStack_1a8[0] == 1) {
      uVar12 = puStack_180[4];
    }
    else {
      uVar12 = *(undefined8 *)(alStack_1a0[0] + 0x10);
    }
    switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(uVar8 + 0x3c) * 4)) {
    case 1:
      lVar15 = *plVar6;
      uVar5 = FUN_1806fb670();
      (**(code **)(lVar15 + 0xe0))(plVar6,uVar11,uStack_1b0,uVar5);
      break;
    case 2:
      lVar15 = *plVar6;
      uVar12 = FUN_1806fb8d0();
      (**(code **)(lVar15 + 0xe8))(plVar6,uVar11,uStack_1b0,uVar12);
      break;
    case 3:
      lVar15 = *plVar6;
      uVar5 = FUN_1806fbf80();
      (**(code **)(lVar15 + 0xf0))(plVar6,uVar11,uStack_1b0,uVar5);
      break;
    case 4:
      lVar15 = *plVar6;
      uVar12 = FUN_1806fc1e0();
      (**(code **)(lVar15 + 0xf8))(plVar6,uVar11,uStack_1b0,uVar12);
      break;
    case 5:
    case 6:
    case 8:
    case 10:
      auStack_1b8[0] = 0;
      uVar12 = func_0x0001806e5510(aiStack_70,3,&UNK_18076af80,0x134);
      uVar12 = FUN_1806e5700(uVar12,&UNK_180768590);
      func_0x0001806e5630(auStack_1b8,uVar12);
      FUN_1806e55d0(aiStack_70);
      break;
    case 7:
      lVar15 = *plVar6;
      uVar4 = FUN_1806fb080();
      (**(code **)(lVar15 + 0x110))(plVar6,uVar11,uStack_1b0,uVar4);
      break;
    case 9:
      lVar15 = *plVar6;
      uVar12 = FUN_1806fbd20(uVar12);
      (**(code **)(lVar15 + 0x118))(plVar6,uVar11,uStack_1b0,uVar12);
    }
    if (aiStack_1a8[0] == 1) {
      lVar15 = puStack_180[4];
    }
    else {
      lVar15 = *(longlong *)(alStack_1a0[0] + 0x10);
    }
    switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar9 + 0x3c) * 4)) {
    case 1:
      lVar15 = *plVar6;
      FUN_1806fb7a0();
      (**(code **)(lVar15 + 0xe0))(plVar6,uVar11,lVar9);
      break;
    case 2:
      lVar15 = *plVar6;
      FUN_1806fba00();
      (**(code **)(lVar15 + 0xe8))(plVar6,uVar11,lVar9);
      break;
    case 3:
      lVar15 = *plVar6;
      FUN_1806fc0b0();
      (**(code **)(lVar15 + 0xf0))(plVar6,uVar11,lVar9);
      break;
    case 4:
      lVar15 = *plVar6;
      FUN_1806fc310();
      (**(code **)(lVar15 + 0xf8))(plVar6,uVar11,lVar9);
      break;
    case 5:
      lVar15 = *plVar6;
      uVar5 = FUN_1806fb2e0();
      (**(code **)(lVar15 + 0x108))(plVar6,uVar11,lVar9,uVar5);
      break;
    case 6:
      lVar15 = *plVar6;
      uVar5 = FUN_1806fb540();
      (**(code **)(lVar15 + 0x100))(plVar6,uVar11,lVar9,uVar5);
      break;
    case 7:
      lVar15 = *plVar6;
      FUN_1806fb1b0();
      (**(code **)(lVar15 + 0x110))(plVar6,uVar11,lVar9);
      break;
    case 8:
      lVar15 = *plVar6;
      FUN_1806fb410();
      (**(code **)(lVar15 + 0x128))(plVar6,uVar11,lVar9);
      break;
    case 9:
      lVar15 = *plVar6;
      FUN_1806fbe50();
      (**(code **)(lVar15 + 0x118))(plVar6,uVar11,lVar9);
      break;
    case 10:
      uVar12 = FUN_1806fbb90(lVar15 + 0x10);
      plVar13 = (longlong *)(**(code **)(*plVar6 + 0x130))(plVar6,uVar11,lVar9,0);
      (**(code **)(*plVar13 + 0x80))(plVar13,uVar12);
    }
    if (aiStack_1a8[0] == 1) {
      puStack_180 = (undefined8 *)*puStack_180;
      uVar8 = uStack_1b0;
    }
    else {
      FUN_1806fa360(alStack_1a0);
      uVar8 = uStack_1b0;
    }
  } while( true );
}

