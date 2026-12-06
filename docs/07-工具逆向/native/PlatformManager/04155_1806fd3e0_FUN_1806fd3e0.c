
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806fd3e0(longlong param_1)

{
  longlong lVar1;
  ulonglong *puVar2;
  undefined1 uVar3;
  char cVar4;
  undefined4 uVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  longlong lVar8;
  longlong lVar9;
  int *piVar10;
  undefined8 *puVar11;
  undefined8 uVar12;
  ulonglong uVar13;
  undefined8 **ppuVar14;
  longlong lVar15;
  longlong *plVar16;
  longlong *plVar17;
  longlong lVar18;
  undefined8 *puVar19;
  bool bVar20;
  undefined1 auStack_208 [32];
  undefined8 ***pppuStack_1e8;
  undefined1 *puStack_1e0;
  undefined8 *puStack_1d8;
  int iStack_1d0;
  undefined1 uStack_1c8;
  undefined1 auStack_1c7 [7];
  undefined8 *puStack_1c0;
  undefined8 **ppuStack_1b8;
  longlong lStack_1b0;
  undefined8 *puStack_1a8;
  longlong lStack_1a0;
  int aiStack_198 [2];
  longlong alStack_190 [4];
  undefined8 *puStack_170;
  longlong *aplStack_168 [2];
  int aiStack_158 [2];
  undefined8 uStack_150;
  undefined8 uStack_138;
  undefined8 uStack_130;
  undefined8 uStack_128;
  int aiStack_120 [2];
  undefined8 uStack_118;
  undefined8 uStack_108;
  undefined8 uStack_100;
  undefined8 uStack_f8;
  undefined1 auStack_f0 [16];
  undefined1 auStack_e0 [16];
  undefined8 *puStack_d0;
  int iStack_c8;
  undefined8 uStack_c0;
  ulonglong uStack_b8;
  undefined1 uStack_b0;
  undefined7 uStack_af;
  undefined8 uStack_a0;
  ulonglong uStack_98;
  undefined1 uStack_90;
  undefined7 uStack_8f;
  undefined8 uStack_80;
  ulonglong uStack_78;
  int iStack_70;
  int iStack_6c;
  int iStack_68;
  int iStack_64;
  int iStack_60;
  int iStack_5c;
  int iStack_58;
  int iStack_54;
  int iStack_50;
  int iStack_4c;
  int iStack_48;
  int iStack_44;
  ulonglong uStack_38;
  
  uStack_128 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_208;
  puVar19 = (undefined8 *)0x0;
  puStack_1c0 = (undefined8 *)((ulonglong)puStack_1c0 & 0xffffffff00000000);
  lVar1 = param_1 + 0x38;
  lStack_1a0 = param_1;
  plVar6 = (longlong *)(**(code **)(**(longlong **)(param_1 + 0x50) + 0xa8))();
  uStack_78 = 0xf;
  uStack_80 = 0;
  uStack_90 = 0;
  FUN_180577de0(&uStack_90,&UNK_180762170,3);
  puVar7 = (undefined8 *)
           (**(code **)(**(longlong **)(param_1 + 0x50) + 0xb0))
                     (*(longlong **)(param_1 + 0x50),auStack_f0);
  lVar8 = FUN_1806d5a70(*puVar7,&uStack_90);
  lStack_1b0 = lVar8;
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
                     (*(longlong **)(param_1 + 0x50),auStack_e0);
  lVar9 = FUN_1806d5a70(*puVar7,&uStack_b0);
  if (0xf < uStack_98) {
    func_0x000180745cac(CONCAT71(uStack_af,uStack_b0));
  }
  uStack_98 = 0xf;
  uStack_a0 = 0;
  uStack_b0 = 0;
  FUN_1806fedc0(lVar1,aiStack_198);
code_r0x0001806fd540:
  if (*(char *)(param_1 + 0x44) == '\0') {
    puStack_d0 = (undefined8 *)0x0;
    uStack_b8 = 0;
    aiStack_120[0] = 2;
    uStack_118 = 0;
    uStack_108 = uStack_c0;
    uStack_100 = 0;
    uStack_f8 = 0;
    piVar10 = aiStack_120;
  }
  else {
    aiStack_158[0] = 1;
    uStack_150 = 0;
    uStack_138 = 0;
    uStack_130 = **(undefined8 **)(param_1 + 0x48);
    piVar10 = aiStack_158;
  }
  iStack_70 = *piVar10;
  iStack_6c = piVar10[1];
  iStack_68 = (int)*(longlong *)(piVar10 + 2);
  iStack_64 = piVar10[3];
  iStack_60 = piVar10[4];
  iStack_5c = piVar10[5];
  iStack_58 = piVar10[6];
  iStack_54 = piVar10[7];
  iStack_50 = piVar10[8];
  iStack_4c = piVar10[9];
  iStack_48 = piVar10[10];
  iStack_44 = piVar10[0xb];
  if (aiStack_198[0] == iStack_70) {
    if (aiStack_198[0] == 0) goto code_r0x0001806fd61e;
    if (aiStack_198[0] == 1) {
      bVar20 = puStack_170 == *(undefined8 **)(piVar10 + 10);
    }
    else {
      bVar20 = alStack_190[0] == *(longlong *)(piVar10 + 2);
    }
    if (bVar20) goto code_r0x0001806fd61e;
  }
  if (aiStack_198[0] == 1) {
    lVar15 = puStack_170[4];
  }
  else {
    lVar15 = *(longlong *)(alStack_190[0] + 0x10);
  }
  FUN_1806fabd0(lVar15 + 0x10);
  if (aiStack_198[0] == 1) {
    puStack_170 = (undefined8 *)*puStack_170;
  }
  else {
    FUN_1806fa360(alStack_190);
  }
  goto code_r0x0001806fd540;
code_r0x0001806fd61e:
  FUN_1806feff0(lVar1);
  lVar15 = *(longlong *)(*(longlong *)(param_1 + 0x10) + 0x10);
  lVar18 = param_1;
  if (lVar15 != 0) {
    puVar19 = (undefined8 *)(lVar15 + 8);
  }
  do {
    lVar15 = *(longlong *)(*(longlong *)(lVar18 + 0x10) + 0x10);
    puVar7 = (undefined8 *)(lVar15 + 8);
    if (lVar15 == 0) {
      puVar7 = (undefined8 *)0x0;
    }
    if (puVar19 == puVar7 + *(int *)(*(longlong *)(lVar18 + 0x10) + 8)) goto code_r0x0001806fdd8a;
    iStack_1d0 = 0;
    puVar7 = puStack_1d8;
    switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar8 + 0x3c) * 4)) {
    case 1:
      uVar5 = (**(code **)(*plVar6 + 0x80))(plVar6,*puVar19,lVar8);
      puVar7 = puStack_1d8;
      if (iStack_1d0 != 1) {
        if ((iStack_1d0 == 9) && (puStack_1d8 != (undefined8 *)0x0)) {
          if (0xf < (ulonglong)puStack_1d8[3]) {
            func_0x000180745cac(*puStack_1d8);
          }
          puVar7[3] = 0xf;
          puVar7[2] = 0;
          *(undefined1 *)puVar7 = 0;
          func_0x000180745cac(puVar7);
        }
        iStack_1d0 = 1;
      }
      puStack_1d8 = (undefined8 *)CONCAT44(puStack_1d8._4_4_,uVar5);
      puVar7 = puStack_1d8;
      break;
    case 2:
      puVar7 = (undefined8 *)(**(code **)(*plVar6 + 0x88))(plVar6,*puVar19,lVar8);
      puVar11 = puStack_1d8;
      if (iStack_1d0 != 2) {
        if ((iStack_1d0 == 9) && (puStack_1d8 != (undefined8 *)0x0)) {
          if (0xf < (ulonglong)puStack_1d8[3]) {
            func_0x000180745cac(*puStack_1d8);
          }
          puVar11[3] = 0xf;
          puVar11[2] = 0;
          *(undefined1 *)puVar11 = 0;
          func_0x000180745cac(puVar11);
        }
        iStack_1d0 = 2;
      }
      break;
    case 3:
      uVar5 = (**(code **)(*plVar6 + 0x90))(plVar6,*puVar19,lVar8);
      puVar7 = puStack_1d8;
      if (iStack_1d0 != 3) {
        if ((iStack_1d0 == 9) && (puStack_1d8 != (undefined8 *)0x0)) {
          if (0xf < (ulonglong)puStack_1d8[3]) {
            func_0x000180745cac(*puStack_1d8);
          }
          puVar7[3] = 0xf;
          puVar7[2] = 0;
          *(undefined1 *)puVar7 = 0;
          func_0x000180745cac(puVar7);
        }
        iStack_1d0 = 3;
      }
      puStack_1d8 = (undefined8 *)CONCAT44(puStack_1d8._4_4_,uVar5);
      puVar7 = puStack_1d8;
      break;
    case 4:
      puVar7 = (undefined8 *)(**(code **)(*plVar6 + 0x98))(plVar6,*puVar19,lVar8);
      puVar11 = puStack_1d8;
      if (iStack_1d0 != 4) {
        if ((iStack_1d0 == 9) && (puStack_1d8 != (undefined8 *)0x0)) {
          if (0xf < (ulonglong)puStack_1d8[3]) {
            func_0x000180745cac(*puStack_1d8);
          }
          puVar11[3] = 0xf;
          puVar11[2] = 0;
          *(undefined1 *)puVar11 = 0;
          func_0x000180745cac(puVar11);
        }
        iStack_1d0 = 4;
      }
      break;
    case 5:
    case 6:
    case 8:
    case 10:
      auStack_1c7[0] = 0;
      uVar12 = func_0x0001806e5510(&iStack_70,3,&UNK_18076af80,0x186);
      uVar12 = FUN_1806e5700(uVar12,&UNK_180768590);
      func_0x0001806e5630(auStack_1c7,uVar12);
      FUN_1806e55d0(&iStack_70);
      puVar7 = puStack_1d8;
      break;
    case 7:
      uVar3 = (**(code **)(*plVar6 + 0xb0))(plVar6,*puVar19,lVar8);
      puVar7 = puStack_1d8;
      if (iStack_1d0 != 7) {
        if ((iStack_1d0 == 9) && (puStack_1d8 != (undefined8 *)0x0)) {
          if (0xf < (ulonglong)puStack_1d8[3]) {
            func_0x000180745cac(*puStack_1d8);
          }
          puVar7[3] = 0xf;
          puVar7[2] = 0;
          *(undefined1 *)puVar7 = 0;
          func_0x000180745cac(puVar7);
        }
        iStack_1d0 = 7;
      }
      puStack_1d8 = (undefined8 *)CONCAT71(puStack_1d8._1_7_,uVar3);
      puVar7 = puStack_1d8;
      break;
    case 9:
      puVar7 = (undefined8 *)(**(code **)(*plVar6 + 0xb8))(plVar6,&puStack_d0,*puVar19,lVar8);
      if (iStack_1d0 != 9) {
        iStack_1d0 = 9;
        puVar11 = (undefined8 *)func_0x000180745d1e(0x20);
        puStack_1d8 = (undefined8 *)0x0;
        if (puVar11 != (undefined8 *)0x0) {
          puVar11[3] = 0xf;
          puVar11[2] = 0;
          *(undefined1 *)puVar11 = 0;
          puStack_1d8 = puVar11;
        }
      }
      if (puStack_1d8 != puVar7) {
        FUN_180577f30(puStack_1d8,puVar7,0,0xffffffffffffffff);
      }
      puVar7 = puStack_1d8;
      if (0xf < uStack_b8) {
        func_0x000180745cac(puStack_d0);
        puVar7 = puStack_1d8;
      }
    }
    puStack_1d8 = puVar7;
    if (*(char *)(param_1 + 0x44) == '\0') {
      uVar12 = *(undefined8 *)(param_1 + 0x48);
      iStack_c8 = 0;
      FUN_1806fa900(&puStack_d0,&puStack_1d8);
      uStack_c0 = 0;
      plVar16 = (longlong *)FUN_1806ffeb0(uVar12,aiStack_158,&puStack_d0);
      puVar7 = puStack_d0;
      plVar16 = (longlong *)(*plVar16 + 0x10);
      if ((iStack_c8 == 9) && (puStack_d0 != (undefined8 *)0x0)) {
        if (0xf < (ulonglong)puStack_d0[3]) {
          func_0x000180745cac(*puStack_d0);
        }
        puVar7[3] = 0xf;
        puVar7[2] = 0;
        *(undefined1 *)puVar7 = 0;
        func_0x000180745cac(puVar7);
      }
    }
    else {
      puVar2 = *(ulonglong **)(param_1 + 0x48);
      uVar13 = FUN_1806fa5a0();
      uVar13 = uVar13 & puVar2[7];
      if (puVar2[8] <= uVar13) {
        uVar13 = uVar13 + (-1 - (puVar2[7] >> 1));
      }
      puVar7 = *(undefined8 **)(puVar2[3] + uVar13 * 0x10);
      while( true ) {
        puVar11 = (undefined8 *)*puVar2;
        if (*(undefined8 **)(puVar2[3] + uVar13 * 0x10) != puVar11) {
          puVar11 = (undefined8 *)**(undefined8 **)(puVar2[3] + 8 + uVar13 * 0x10);
        }
        if (puVar7 == puVar11) {
          plVar16 = (longlong *)*puVar2;
          goto code_r0x0001806fda14;
        }
        cVar4 = FUN_1806f9fe0(puVar7 + 2,&puStack_1d8);
        if (cVar4 != '\0') break;
        puVar7 = (undefined8 *)*puVar7;
      }
      cVar4 = FUN_1806f9fe0(&puStack_1d8,puVar7 + 2);
      if (cVar4 == '\0') {
        puStack_1c0 = (undefined8 *)*puVar2;
        ppuVar14 = &puStack_1c0;
      }
      else {
        puStack_1a8 = puVar7;
        ppuVar14 = &puStack_1a8;
      }
      plVar16 = *ppuVar14;
code_r0x0001806fda14:
      if (plVar16 == (longlong *)*puVar2) {
        ppuStack_1b8 = &puStack_1d8;
        lVar8 = *(longlong *)*puVar2;
        puStack_1e0 = &uStack_1c8;
        pppuStack_1e8 = &ppuStack_1b8;
        lVar15 = FUN_1806f91a0(puVar2,lVar8,*(undefined8 *)(lVar8 + 8),0x18085ce93);
        if (puVar2[1] == 0xfffffffffffffffe) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
code_r0x0001806fdd8a:
          FUN_180745b60(uStack_38 ^ (ulonglong)auStack_208);
          return;
        }
        puVar2[1] = puVar2[1] + 1;
        *(longlong *)(lVar8 + 8) = lVar15;
        **(longlong **)(lVar15 + 8) = lVar15;
        FUN_1806f93a0(puVar2,aplStack_168,*(longlong *)*puVar2 + 0x10);
        plVar16 = aplStack_168[0];
      }
      plVar16 = plVar16 + 4;
    }
    if (*plVar16 == 0) {
      lVar8 = FUN_1806fab10(lVar1,&puStack_1d8);
      *plVar16 = lVar8;
    }
    lVar8 = *plVar16;
    *(undefined4 *)(lVar8 + 0x18) =
         *(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar9 + 0x3c) * 4);
    switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar9 + 0x3c) * 4)) {
    case 1:
      plVar17 = (longlong *)func_0x000180745d1e(4);
      uVar5 = (**(code **)(*plVar6 + 0x80))(plVar6,*puVar19,lVar9);
      *(undefined4 *)plVar17 = uVar5;
      break;
    case 2:
      plVar17 = (longlong *)func_0x000180745d1e(8);
      lVar15 = (**(code **)(*plVar6 + 0x88))(plVar6,*puVar19,lVar9);
      *plVar17 = lVar15;
      break;
    case 3:
      plVar17 = (longlong *)func_0x000180745d1e(4);
      uVar5 = (**(code **)(*plVar6 + 0x90))(plVar6,*puVar19,lVar9);
      *(undefined4 *)plVar17 = uVar5;
      break;
    case 4:
      plVar17 = (longlong *)func_0x000180745d1e(8);
      lVar15 = (**(code **)(*plVar6 + 0x98))(plVar6,*puVar19,lVar9);
      *plVar17 = lVar15;
      break;
    case 5:
      plVar17 = (longlong *)func_0x000180745d1e(8);
      lVar15 = (**(code **)(*plVar6 + 0xa8))(plVar6,*puVar19,lVar9);
      *plVar17 = lVar15;
      break;
    case 6:
      plVar17 = (longlong *)func_0x000180745d1e(4);
      uVar5 = (**(code **)(*plVar6 + 0xa0))(plVar6,*puVar19,lVar9);
      *(undefined4 *)plVar17 = uVar5;
      break;
    case 7:
      plVar17 = (longlong *)func_0x000180745d1e(1);
      uVar3 = (**(code **)(*plVar6 + 0xb0))(plVar6,*puVar19,lVar9);
      *(undefined1 *)plVar17 = uVar3;
      break;
    case 8:
      plVar17 = (longlong *)func_0x000180745d1e(4);
      uVar5 = (**(code **)(*plVar6 + 200))(plVar6,*puVar19,lVar9);
      *(undefined4 *)plVar17 = uVar5;
      break;
    case 9:
      plVar17 = (longlong *)func_0x000180745d1e(0x20);
      if (plVar17 == (longlong *)0x0) {
        plVar17 = (longlong *)0x0;
      }
      else {
        plVar17[3] = 0xf;
        plVar17[2] = 0;
        *(undefined1 *)plVar17 = 0;
      }
      uVar12 = (**(code **)(*plVar6 + 0xb8))(plVar6,&puStack_d0,*puVar19);
      FUN_1805814e0(plVar17,uVar12);
      if (0xf < uStack_b8) {
        func_0x000180745cac(puStack_d0);
      }
      break;
    case 10:
      plVar16 = (longlong *)(**(code **)(*plVar6 + 0xd0))(plVar6,*puVar19,lVar9,0);
      plVar17 = (longlong *)(**(code **)(*plVar16 + 0x18))(plVar16);
      (**(code **)(*plVar17 + 0x80))(plVar17,plVar16);
      break;
    default:
      goto code_r0x0001806fdd2a;
    }
    *(longlong **)(lVar8 + 0x10) = plVar17;
code_r0x0001806fdd2a:
    puVar7 = puStack_1d8;
    if ((iStack_1d0 == 9) && (puStack_1d8 != (undefined8 *)0x0)) {
      if (0xf < (ulonglong)puStack_1d8[3]) {
        func_0x000180745cac(*puStack_1d8);
      }
      puVar7[3] = 0xf;
      puVar7[2] = 0;
      *(undefined1 *)puVar7 = 0;
      func_0x000180745cac(puVar7);
    }
    puVar19 = puVar19 + 1;
    lVar18 = lStack_1a0;
    lVar8 = lStack_1b0;
  } while( true );
}

