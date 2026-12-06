
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806439f0(longlong param_1)

{
  ulonglong uVar1;
  undefined8 *puVar2;
  longlong lVar3;
  bool bVar4;
  undefined8 *puVar5;
  longlong lVar6;
  ulonglong uVar7;
  char cVar8;
  uint uVar9;
  int iVar10;
  int iVar11;
  undefined8 *puVar12;
  undefined8 uVar13;
  undefined8 uVar14;
  undefined2 *puVar15;
  longlong *plVar16;
  undefined8 *puVar17;
  undefined8 *puVar18;
  ulonglong uVar19;
  ulonglong uVar20;
  undefined1 auStack_118 [32];
  longlong lStack_f8;
  int iStack_f0;
  int iStack_e8;
  undefined8 *puStack_d8;
  undefined8 *puStack_d0;
  undefined8 uStack_c8;
  longlong lStack_c0;
  undefined8 uStack_b8;
  undefined8 uStack_b0;
  ulonglong uStack_a0;
  ulonglong uStack_98;
  undefined2 uStack_90;
  undefined6 uStack_8e;
  undefined8 uStack_80;
  ulonglong uStack_78;
  undefined2 uStack_70;
  undefined6 uStack_6e;
  undefined8 uStack_60;
  ulonglong uStack_58;
  undefined8 auStack_50 [3];
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_b8 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_118;
  lStack_c0 = param_1;
  if (*(longlong *)(param_1 + 0x28) == 0) goto code_r0x0001806443bd;
  puStack_d0 = (undefined8 *)0x0;
  uStack_c8 = 0;
  puStack_d0 = (undefined8 *)FUN_1805a1d90();
  uStack_98 = 0xf;
  uStack_a0 = 0;
  uStack_b0._0_1_ = 0;
  FUN_180577de0(&uStack_b0,&UNK_1807e40c8,0xc);
  uVar20 = uStack_98;
  uVar7 = uStack_a0;
  puVar5 = puStack_d0;
  puVar2 = (undefined8 *)CONCAT62(uStack_b0._2_6_,CONCAT11(uStack_b0._1_1_,(undefined1)uStack_b0));
  cVar8 = *(char *)((longlong)puStack_d0[1] + 0x19);
  puVar12 = (undefined8 *)puStack_d0[1];
  puVar18 = puStack_d0;
  while (puVar17 = puVar12, cVar8 == '\0') {
    plVar16 = puVar17 + 4;
    puVar12 = &uStack_b0;
    if (0xf < uVar20) {
      puVar12 = puVar2;
    }
    uVar1 = puVar17[6];
    if (0xf < (ulonglong)puVar17[7]) {
      plVar16 = (longlong *)*plVar16;
    }
    uVar19 = uVar7;
    if (uVar1 < uVar7) {
      uVar19 = uVar1;
    }
    if (uVar19 == 0) {
      uVar9 = 0;
    }
    else {
      uVar9 = func_0x00018074660a(plVar16,puVar12);
    }
    if (uVar9 == 0) {
      if (uVar1 < uVar7) {
        uVar9 = 0xffffffff;
      }
      else {
        uVar9 = (uint)(uVar1 != uVar7);
      }
    }
    if ((int)uVar9 < 0) {
      puVar12 = (undefined8 *)puVar17[2];
      puVar17 = puVar18;
    }
    else {
      puVar12 = (undefined8 *)*puVar17;
    }
    cVar8 = *(char *)((longlong)puVar12 + 0x19);
    puVar18 = puVar17;
  }
  uVar9 = 0;
  if (puVar18 == puVar5) {
code_r0x000180643b4f:
    puStack_d8 = &uStack_b0;
    lStack_f8 = FUN_1806494f0(&puStack_d0);
    FUN_180649540(&puStack_d0,&puStack_d8,puVar18,lStack_f8 + 0x20);
    puVar18 = puStack_d8;
  }
  else {
    plVar16 = puVar18 + 4;
    uVar1 = puVar18[6];
    if (0xf < (ulonglong)puVar18[7]) {
      plVar16 = (longlong *)*plVar16;
    }
    puVar12 = &uStack_b0;
    if (0xf < uVar20) {
      puVar12 = puVar2;
    }
    uVar20 = uVar1;
    if (uVar7 < uVar1) {
      uVar20 = uVar7;
    }
    if (uVar20 != 0) {
      uVar9 = func_0x00018074660a(puVar12,plVar16);
    }
    if (uVar9 == 0) {
      if (uVar7 < uVar1) {
        uVar9 = 0xffffffff;
      }
      else {
        uVar9 = (uint)(uVar7 != uVar1);
      }
    }
    if ((int)uVar9 < 0) goto code_r0x000180643b4f;
  }
  *(undefined4 *)(puVar18 + 8) = 0;
  if (0xf < uStack_98) {
    __3_YAXPEAX_Z(CONCAT62(uStack_b0._2_6_,CONCAT11(uStack_b0._1_1_,(undefined1)uStack_b0)));
  }
  uStack_98 = 0xf;
  uStack_a0 = 0;
  uStack_b0._0_1_ = 0;
  FUN_180577de0(&uStack_b0,&UNK_1807e40d8,0xc);
  uVar20 = uStack_98;
  uVar7 = uStack_a0;
  puVar5 = puStack_d0;
  puVar2 = (undefined8 *)CONCAT62(uStack_b0._2_6_,CONCAT11(uStack_b0._1_1_,(undefined1)uStack_b0));
  cVar8 = *(char *)((longlong)puStack_d0[1] + 0x19);
  puVar12 = (undefined8 *)puStack_d0[1];
  puVar18 = puStack_d0;
  while (puVar17 = puVar12, cVar8 == '\0') {
    plVar16 = puVar17 + 4;
    puVar12 = &uStack_b0;
    if (0xf < uVar20) {
      puVar12 = puVar2;
    }
    uVar1 = puVar17[6];
    if (0xf < (ulonglong)puVar17[7]) {
      plVar16 = (longlong *)*plVar16;
    }
    uVar19 = uVar7;
    if (uVar1 < uVar7) {
      uVar19 = uVar1;
    }
    if (uVar19 == 0) {
      uVar9 = 0;
    }
    else {
      uVar9 = func_0x00018074660a(plVar16,puVar12);
    }
    if (uVar9 == 0) {
      if (uVar1 < uVar7) {
        uVar9 = 0xffffffff;
      }
      else {
        uVar9 = (uint)(uVar1 != uVar7);
      }
    }
    if ((int)uVar9 < 0) {
      puVar12 = (undefined8 *)puVar17[2];
      puVar17 = puVar18;
    }
    else {
      puVar12 = (undefined8 *)*puVar17;
    }
    cVar8 = *(char *)((longlong)puVar12 + 0x19);
    puVar18 = puVar17;
  }
  if (puVar18 == puVar5) {
code_r0x000180643c9f:
    puStack_d8 = &uStack_b0;
    lStack_f8 = FUN_1806494f0(&puStack_d0);
    FUN_180649540(&puStack_d0,&puStack_d8,puVar18,lStack_f8 + 0x20);
    puVar18 = puStack_d8;
  }
  else {
    plVar16 = puVar18 + 4;
    uVar1 = puVar18[6];
    if (0xf < (ulonglong)puVar18[7]) {
      plVar16 = (longlong *)*plVar16;
    }
    puVar12 = &uStack_b0;
    if (0xf < uVar20) {
      puVar12 = puVar2;
    }
    uVar20 = uVar1;
    if (uVar7 < uVar1) {
      uVar20 = uVar7;
    }
    if (uVar20 == 0) {
      uVar9 = 0;
    }
    else {
      uVar9 = func_0x00018074660a(puVar12,plVar16);
    }
    if (uVar9 == 0) {
      if (uVar7 < uVar1) {
        uVar9 = 0xffffffff;
      }
      else {
        uVar9 = (uint)(uVar7 != uVar1);
      }
    }
    if ((int)uVar9 < 0) goto code_r0x000180643c9f;
  }
  *(undefined4 *)(puVar18 + 8) = 1;
  if (0xf < uStack_98) {
    __3_YAXPEAX_Z(CONCAT62(uStack_b0._2_6_,CONCAT11(uStack_b0._1_1_,(undefined1)uStack_b0)));
  }
  uStack_98 = 0xf;
  uStack_a0 = 0;
  uStack_b0._0_1_ = 0;
  FUN_180577de0(&uStack_b0,&UNK_1807e40e8,0xc);
  uVar20 = uStack_98;
  uVar7 = uStack_a0;
  puVar5 = puStack_d0;
  puVar2 = (undefined8 *)CONCAT62(uStack_b0._2_6_,CONCAT11(uStack_b0._1_1_,(undefined1)uStack_b0));
  cVar8 = *(char *)((longlong)puStack_d0[1] + 0x19);
  puVar12 = (undefined8 *)puStack_d0[1];
  puVar18 = puStack_d0;
  while (puVar17 = puVar12, cVar8 == '\0') {
    plVar16 = puVar17 + 4;
    puVar12 = &uStack_b0;
    if (0xf < uVar20) {
      puVar12 = puVar2;
    }
    uVar1 = puVar17[6];
    if (0xf < (ulonglong)puVar17[7]) {
      plVar16 = (longlong *)*plVar16;
    }
    uVar19 = uVar7;
    if (uVar1 < uVar7) {
      uVar19 = uVar1;
    }
    if (uVar19 == 0) {
      uVar9 = 0;
    }
    else {
      uVar9 = func_0x00018074660a(plVar16,puVar12);
    }
    if (uVar9 == 0) {
      if (uVar1 < uVar7) {
        uVar9 = 0xffffffff;
      }
      else {
        uVar9 = (uint)(uVar1 != uVar7);
      }
    }
    if ((int)uVar9 < 0) {
      puVar12 = (undefined8 *)puVar17[2];
      puVar17 = puVar18;
    }
    else {
      puVar12 = (undefined8 *)*puVar17;
    }
    cVar8 = *(char *)((longlong)puVar12 + 0x19);
    puVar18 = puVar17;
  }
  if (puVar18 == puVar5) {
code_r0x000180643def:
    puStack_d8 = &uStack_b0;
    lStack_f8 = FUN_1806494f0(&puStack_d0);
    FUN_180649540(&puStack_d0,&puStack_d8,puVar18,lStack_f8 + 0x20);
    puVar18 = puStack_d8;
  }
  else {
    plVar16 = puVar18 + 4;
    uVar1 = puVar18[6];
    if (0xf < (ulonglong)puVar18[7]) {
      plVar16 = (longlong *)*plVar16;
    }
    puVar12 = &uStack_b0;
    if (0xf < uVar20) {
      puVar12 = puVar2;
    }
    uVar20 = uVar1;
    if (uVar7 < uVar1) {
      uVar20 = uVar7;
    }
    if (uVar20 == 0) {
      uVar9 = 0;
    }
    else {
      uVar9 = func_0x00018074660a(puVar12,plVar16);
    }
    if (uVar9 == 0) {
      if (uVar7 < uVar1) {
        uVar9 = 0xffffffff;
      }
      else {
        uVar9 = (uint)(uVar7 != uVar1);
      }
    }
    if ((int)uVar9 < 0) goto code_r0x000180643def;
  }
  *(undefined4 *)(puVar18 + 8) = 2;
  if (0xf < uStack_98) {
    __3_YAXPEAX_Z(CONCAT62(uStack_b0._2_6_,CONCAT11(uStack_b0._1_1_,(undefined1)uStack_b0)));
  }
  uStack_98 = 0xf;
  uStack_a0 = 0;
  uStack_b0._0_1_ = 0;
  FUN_180577de0(&uStack_b0,&UNK_1807e4050,0xc);
  uVar20 = uStack_98;
  uVar7 = uStack_a0;
  puVar5 = puStack_d0;
  puVar2 = (undefined8 *)CONCAT62(uStack_b0._2_6_,CONCAT11(uStack_b0._1_1_,(undefined1)uStack_b0));
  cVar8 = *(char *)((longlong)puStack_d0[1] + 0x19);
  puVar12 = (undefined8 *)puStack_d0[1];
  puVar18 = puStack_d0;
  while (puVar17 = puVar12, cVar8 == '\0') {
    plVar16 = puVar17 + 4;
    puVar12 = &uStack_b0;
    if (0xf < uVar20) {
      puVar12 = puVar2;
    }
    uVar1 = puVar17[6];
    if (0xf < (ulonglong)puVar17[7]) {
      plVar16 = (longlong *)*plVar16;
    }
    uVar19 = uVar7;
    if (uVar1 < uVar7) {
      uVar19 = uVar1;
    }
    if (uVar19 == 0) {
      uVar9 = 0;
    }
    else {
      uVar9 = func_0x00018074660a(plVar16,puVar12);
    }
    if (uVar9 == 0) {
      if (uVar1 < uVar7) {
        uVar9 = 0xffffffff;
      }
      else {
        uVar9 = (uint)(uVar1 != uVar7);
      }
    }
    if ((int)uVar9 < 0) {
      puVar12 = (undefined8 *)puVar17[2];
      puVar17 = puVar18;
    }
    else {
      puVar12 = (undefined8 *)*puVar17;
    }
    cVar8 = *(char *)((longlong)puVar12 + 0x19);
    puVar18 = puVar17;
  }
  if (puVar18 == puVar5) {
code_r0x000180643f3f:
    puStack_d8 = &uStack_b0;
    lStack_f8 = FUN_1806494f0(&puStack_d0);
    FUN_180649540(&puStack_d0,&puStack_d8,puVar18,lStack_f8 + 0x20);
    puVar18 = puStack_d8;
  }
  else {
    plVar16 = puVar18 + 4;
    uVar1 = puVar18[6];
    if (0xf < (ulonglong)puVar18[7]) {
      plVar16 = (longlong *)*plVar16;
    }
    puVar12 = &uStack_b0;
    if (0xf < uVar20) {
      puVar12 = puVar2;
    }
    uVar20 = uVar1;
    if (uVar7 < uVar1) {
      uVar20 = uVar7;
    }
    if (uVar20 == 0) {
      uVar9 = 0;
    }
    else {
      uVar9 = func_0x00018074660a(puVar12,plVar16);
    }
    if (uVar9 == 0) {
      if (uVar7 < uVar1) {
        uVar9 = 0xffffffff;
      }
      else {
        uVar9 = (uint)(uVar7 != uVar1);
      }
    }
    if ((int)uVar9 < 0) goto code_r0x000180643f3f;
  }
  *(undefined4 *)(puVar18 + 8) = 3;
  if (0xf < uStack_98) {
    __3_YAXPEAX_Z(CONCAT62(uStack_b0._2_6_,CONCAT11(uStack_b0._1_1_,(undefined1)uStack_b0)));
  }
  uStack_98 = 0xf;
  uStack_a0 = 0;
  uStack_b0._0_1_ = 0;
  FUN_180577de0(&uStack_b0,&UNK_1807e4060,0xc);
  uVar20 = uStack_98;
  uVar7 = uStack_a0;
  puVar5 = puStack_d0;
  puVar2 = (undefined8 *)CONCAT62(uStack_b0._2_6_,CONCAT11(uStack_b0._1_1_,(undefined1)uStack_b0));
  cVar8 = *(char *)((longlong)puStack_d0[1] + 0x19);
  puVar12 = (undefined8 *)puStack_d0[1];
  puVar18 = puStack_d0;
  while (puVar17 = puVar12, cVar8 == '\0') {
    plVar16 = puVar17 + 4;
    puVar12 = &uStack_b0;
    if (0xf < uVar20) {
      puVar12 = puVar2;
    }
    uVar1 = puVar17[6];
    if (0xf < (ulonglong)puVar17[7]) {
      plVar16 = (longlong *)*plVar16;
    }
    uVar19 = uVar7;
    if (uVar1 < uVar7) {
      uVar19 = uVar1;
    }
    if (uVar19 == 0) {
      uVar9 = 0;
    }
    else {
      uVar9 = func_0x00018074660a(plVar16,puVar12);
    }
    if (uVar9 == 0) {
      if (uVar1 < uVar7) {
        uVar9 = 0xffffffff;
      }
      else {
        uVar9 = (uint)(uVar1 != uVar7);
      }
    }
    if ((int)uVar9 < 0) {
      puVar12 = (undefined8 *)puVar17[2];
      puVar17 = puVar18;
    }
    else {
      puVar12 = (undefined8 *)*puVar17;
    }
    cVar8 = *(char *)((longlong)puVar12 + 0x19);
    puVar18 = puVar17;
  }
  if (puVar18 == puVar5) {
code_r0x00018064408f:
    puStack_d8 = &uStack_b0;
    lStack_f8 = FUN_1806494f0(&puStack_d0);
    FUN_180649540(&puStack_d0,&puStack_d8,puVar18,lStack_f8 + 0x20);
    puVar18 = puStack_d8;
  }
  else {
    plVar16 = puVar18 + 4;
    uVar1 = puVar18[6];
    if (0xf < (ulonglong)puVar18[7]) {
      plVar16 = (longlong *)*plVar16;
    }
    puVar12 = &uStack_b0;
    if (0xf < uVar20) {
      puVar12 = puVar2;
    }
    uVar20 = uVar1;
    if (uVar7 < uVar1) {
      uVar20 = uVar7;
    }
    if (uVar20 == 0) {
      uVar9 = 0;
    }
    else {
      uVar9 = func_0x00018074660a(puVar12,plVar16);
    }
    if (uVar9 == 0) {
      if (uVar7 < uVar1) {
        uVar9 = 0xffffffff;
      }
      else {
        uVar9 = (uint)(uVar7 != uVar1);
      }
    }
    if ((int)uVar9 < 0) goto code_r0x00018064408f;
  }
  *(undefined4 *)(puVar18 + 8) = 4;
  if (0xf < uStack_98) {
    __3_YAXPEAX_Z(CONCAT62(uStack_b0._2_6_,CONCAT11(uStack_b0._1_1_,(undefined1)uStack_b0)));
  }
  uStack_98 = 0xf;
  uStack_a0 = 0;
  uStack_b0._0_1_ = 0;
  FUN_180577de0(&uStack_b0,&UNK_1807e4070,0xc);
  puVar12 = (undefined8 *)FUN_1805b2d70(&puStack_d0,&uStack_b0);
  if ((puVar12 == puStack_d0) || (iVar10 = FUN_1805b2b90(&uStack_b0,puVar12 + 4), iVar10 < 0)) {
    puStack_d8 = &uStack_b0;
    lStack_f8 = FUN_1806494f0(&puStack_d0);
    FUN_180649540(&puStack_d0,&puStack_d8,puVar12,lStack_f8 + 0x20);
    puVar12 = puStack_d8;
  }
  *(undefined4 *)(puVar12 + 8) = 6;
  if (0xf < uStack_98) {
    __3_YAXPEAX_Z(CONCAT62(uStack_b0._2_6_,CONCAT11(uStack_b0._1_1_,(undefined1)uStack_b0)));
  }
  uStack_78 = 7;
  uStack_80 = 0;
  uStack_90 = 0;
  FUN_180582c10(&uStack_90,&UNK_1807c92c0,0);
  lVar6 = lStack_c0;
  bVar4 = true;
  do {
    iVar10 = 2;
    puVar12 = (undefined8 *)*puStack_d0;
    if (puVar12 != puStack_d0) {
      do {
        plVar16 = puVar12 + 4;
        if (0xf < (ulonglong)puVar12[7]) {
          plVar16 = (longlong *)*plVar16;
        }
        uVar13 = FUN_1806ab460(auStack_50,plVar16);
        uVar14 = FUN_180583420(&uStack_70,lVar6,&UNK_1807c92bc);
        puVar15 = (undefined2 *)FUN_180583580(&uStack_b0,uVar14,uVar13);
        if (&uStack_90 != puVar15) {
          if (7 < uStack_78) {
            __3_YAXPEAX_Z(CONCAT62(uStack_8e,uStack_90));
          }
          uStack_78 = 7;
          uStack_80 = 0;
          uStack_90 = 0;
          FUN_180582320(&uStack_90,puVar15);
        }
        if (7 < uStack_98) {
          __3_YAXPEAX_Z(CONCAT62(uStack_b0._2_6_,CONCAT11(uStack_b0._1_1_,(undefined1)uStack_b0)));
        }
        uStack_98 = 7;
        uStack_a0 = 0;
        uStack_b0._0_1_ = 0;
        uStack_b0._1_1_ = 0;
        if (7 < uStack_58) {
          __3_YAXPEAX_Z(CONCAT62(uStack_6e,uStack_70));
        }
        uStack_58 = 7;
        uStack_60 = 0;
        uStack_70 = 0;
        if (7 < uStack_38) {
          __3_YAXPEAX_Z(auStack_50[0]);
        }
        puVar15 = &uStack_90;
        if (7 < uStack_78) {
          puVar15 = (undefined2 *)CONCAT62(uStack_8e,uStack_90);
        }
        iVar11 = _waccess(puVar15,0);
        if (iVar11 != -1) {
          iVar10 = *(int *)(puVar12 + 8);
          break;
        }
        if (*(char *)((longlong)puVar12 + 0x19) == '\0') {
          puVar2 = (undefined8 *)puVar12[2];
          if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
            cVar8 = *(char *)((longlong)*puVar2 + 0x19);
            puVar12 = puVar2;
            puVar2 = (undefined8 *)*puVar2;
            while (cVar8 == '\0') {
              cVar8 = *(char *)((longlong)*puVar2 + 0x19);
              puVar12 = puVar2;
              puVar2 = (undefined8 *)*puVar2;
            }
          }
          else {
            cVar8 = *(char *)((longlong)puVar12[1] + 0x19);
            puVar18 = (undefined8 *)puVar12[1];
            puVar2 = puVar12;
            while ((puVar12 = puVar18, cVar8 == '\0' && (puVar2 == (undefined8 *)puVar12[2]))) {
              cVar8 = *(char *)((longlong)puVar12[1] + 0x19);
              puVar18 = (undefined8 *)puVar12[1];
              puVar2 = puVar12;
            }
          }
        }
      } while (puVar12 != puStack_d0);
    }
    iVar11 = FUN_1806431c0();
    if (iVar10 != iVar11) {
      cVar8 = FUN_18057a5b0(4);
      if (cVar8 != '\0') {
        uVar13 = FUN_18057a310();
        lStack_f8 = CONCAT44(lStack_f8._4_4_,0xcb);
        iStack_f0 = iVar11;
        iStack_e8 = iVar10;
        FUN_18057a4b0(uVar13,4,&UNK_1807e4178,&UNK_1807e4080);
      }
      FUN_180643160(iVar10);
    }
    if (bVar4) {
      FUN_180644a50();
      bVar4 = false;
    }
    lVar3 = *(longlong *)(lVar6 + 0x28);
  } while ((lVar3 == 0) || (iVar10 = WaitForSingleObject(lVar3,60000), iVar10 != 0));
  if (7 < uStack_78) {
    __3_YAXPEAX_Z(CONCAT62(uStack_8e,uStack_90));
  }
  uStack_78 = 7;
  uStack_80 = 0;
  uStack_90 = 0;
  FUN_180639430(&puStack_d0,&lStack_c0,*puStack_d0,puStack_d0);
  __3_YAXPEAX_Z(puStack_d0);
code_r0x0001806443bd:
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_118);
  return;
}

