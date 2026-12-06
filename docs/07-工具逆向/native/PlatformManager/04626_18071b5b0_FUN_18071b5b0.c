
undefined8 * FUN_18071b5b0(longlong param_1,longlong param_2)

{
  undefined1 auVar1 [16];
  int iVar2;
  longlong lVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  undefined8 uVar6;
  int *piVar7;
  longlong lVar8;
  undefined8 *puVar9;
  undefined8 **ppuVar10;
  int **ppiVar11;
  int iVar12;
  uint uVar13;
  int iVar14;
  uint uVar15;
  undefined8 *puVar16;
  ulonglong uVar17;
  undefined8 *puVar18;
  int *piVar19;
  ulonglong uVar20;
  longlong lStackX_10;
  undefined8 *puStackX_18;
  int *piStackX_20;
  undefined8 in_stack_ffffffffffffff68;
  undefined4 uVar21;
  undefined8 in_stack_ffffffffffffff70;
  undefined8 in_stack_ffffffffffffff78;
  undefined4 uVar22;
  uint *puStack_68;
  undefined8 *puStack_60;
  
  lStackX_10 = param_2;
  if ((*(char *)(param_1 + 0x10) != '\0') &&
     (lVar8 = *(longlong *)(*(longlong *)(param_2 + 0x10) + 0x10), lVar3 = FUN_1806e3830(),
     lVar8 == lVar3)) {
    plVar4 = (longlong *)FUN_1806bfab0();
    puVar5 = (undefined8 *)(**(code **)(*plVar4 + 8))(plVar4,lStackX_10);
    return puVar5;
  }
  plVar4 = (longlong *)FUN_18071af60(*(undefined8 *)(param_1 + 0x18),&lStackX_10);
  if (*plVar4 != 0) {
    return *(undefined8 **)(*plVar4 + 0x40);
  }
  puStack_68 = (uint *)func_0x000180745d1e(0x50);
  puVar5 = (undefined8 *)0x0;
  if (puStack_68 == (uint *)0x0) {
    puStack_68 = (uint *)0x0;
  }
  else {
    puStack_68[0xc] = 0;
    puStack_68[0xd] = 0;
    puStack_68[0xe] = 0;
    puStack_68[0xf] = 0;
    puStack_68[0x10] = 0;
    puStack_68[0x11] = 0;
    puStack_68[0x12] = 0;
    puStack_68[0x13] = 0;
  }
  *plVar4 = (longlong)puStack_68;
  *(longlong *)(puStack_68 + 10) = lStackX_10;
  lVar8 = *(longlong *)(param_1 + 8);
  if (lVar8 == 0) {
    lVar8 = *(longlong *)(*(longlong *)(lStackX_10 + 0x10) + 0x10);
  }
  *(longlong *)(puStack_68 + 8) = lVar8;
  *(longlong *)(puStack_68 + 6) = param_1;
  auVar1._8_8_ = 0;
  auVar1._0_8_ = (longlong)(*(int *)(lStackX_10 + 0x2c) + *(int *)(lStackX_10 + 0x38));
  uVar6 = SUB168(ZEXT816(4) * auVar1,0);
  if (SUB168(ZEXT816(4) * auVar1,8) != 0) {
    uVar6 = 0xffffffffffffffff;
  }
  piVar7 = (int *)func_0x000180745af4(uVar6);
  piStackX_20 = piVar7;
  if (piVar7 != *(int **)(puStack_68 + 0xc)) {
    func_0x000180745ca0();
    *(int **)(puStack_68 + 0xc) = piVar7;
  }
  uVar21 = (undefined4)((ulonglong)in_stack_ffffffffffffff70 >> 0x20);
  uVar22 = (undefined4)((ulonglong)in_stack_ffffffffffffff78 >> 0x20);
  uVar13 = 0x18;
  if (*(int *)(*(longlong *)(lStackX_10 + 0x10) + 0x7c) == 3) {
    puStack_68[1] = 0xffffffff;
  }
  else {
    puStack_68[1] = 0x18;
    iVar2 = *(int *)(lStackX_10 + 0x2c) + 0x1f;
    iVar2 = ((int)(iVar2 + (iVar2 >> 0x1f & 0x1fU)) >> 5) * 4 + 0x1f;
    uVar13 = (iVar2 >> 0x1f & 7U) + iVar2 & 0xfffffff8;
  }
  if (*(int *)(*(longlong *)(lStackX_10 + 0x10) + 0x7c) == 3) {
    puStack_68[5] = uVar13;
    uVar13 = ((int)(uVar13 + 8) >> 0x1f & 7U) + uVar13 + 8 & 0xfffffff8;
  }
  else {
    puStack_68[5] = 0xffffffff;
  }
  if (0 < *(int *)(lStackX_10 + 0x38)) {
    puStack_68[2] = uVar13;
    iVar2 = *(int *)(lStackX_10 + 0x38) * 4 + 7 + uVar13;
    uVar13 = (iVar2 >> 0x1f & 7U) + iVar2 & 0xfffffff8;
  }
  if (*(int *)(lStackX_10 + 0x68) < 1) {
    puStack_68[4] = 0xffffffff;
  }
  else {
    puStack_68[4] = uVar13;
    uVar13 = ((int)(uVar13 + 0x1f) >> 0x1f & 7U) + uVar13 + 0x1f & 0xfffffff8;
  }
  lVar8 = lStackX_10;
  puVar9 = puVar5;
  puVar16 = puVar5;
  piVar19 = piVar7;
  if (0 < *(int *)(lStackX_10 + 0x2c)) {
    do {
      if (*(longlong *)(*(longlong *)(lVar8 + 0x30) + 0x58 + (longlong)puVar16) == 0) {
        iVar2 = FUN_18071b3d0((longlong)(int)puVar9 * 0x90 + *(longlong *)(lVar8 + 0x30));
        puStackX_18 = (undefined8 *)CONCAT44(puStackX_18._4_4_,iVar2);
        ppuVar10 = &puStackX_18;
        if (7 < iVar2) {
          ppuVar10 = (undefined8 **)&UNK_18076f6b0;
        }
        iVar14 = *(int *)ppuVar10;
        iVar14 = ((int)(iVar14 + -1 + uVar13) / iVar14) * iVar14;
        *piVar7 = iVar14;
        uVar13 = iVar14 + iVar2;
        lVar8 = lStackX_10;
      }
      uVar21 = (undefined4)((ulonglong)in_stack_ffffffffffffff70 >> 0x20);
      uVar22 = (undefined4)((ulonglong)in_stack_ffffffffffffff78 >> 0x20);
      uVar15 = (int)puVar9 + 1;
      piVar7 = piVar7 + 1;
      puVar9 = (undefined8 *)(ulonglong)uVar15;
      puVar16 = puVar16 + 0x12;
      piVar19 = piStackX_20;
    } while ((int)uVar15 < *(int *)(lVar8 + 0x2c));
  }
  puVar9 = puVar5;
  puVar16 = puVar5;
  if (0 < *(int *)(lVar8 + 0x38)) {
    do {
      uVar13 = ((int)(uVar13 + 7) >> 0x1f & 7U) + uVar13 + 7 & 0xfffffff8;
      piVar19[(longlong)*(int *)(lVar8 + 0x2c) + (longlong)puVar9] = uVar13;
      uVar13 = uVar13 + 8;
      uVar15 = (int)puVar16 + 1;
      lVar8 = lStackX_10;
      puVar9 = (undefined8 *)((longlong)puVar9 + 1);
      puVar16 = (undefined8 *)(ulonglong)uVar15;
    } while ((int)uVar15 < *(int *)(lStackX_10 + 0x38));
  }
  uVar13 = uVar13 + 7 + ((int)(uVar13 + 7) >> 0x1f & 7U) & 0xfffffff8;
  puStack_68[3] = uVar13;
  iVar2 = uVar13 + 0xf;
  uVar13 = iVar2 + (iVar2 >> 0x1f & 7U) & 0xfffffff8;
  *puStack_68 = uVar13;
  puStack_60 = (undefined8 *)func_0x000180745d1e((longlong)(int)uVar13);
  puStackX_18 = puStack_60;
  func_0x000180746610(puStack_60,0,(longlong)(int)uVar13);
  *(undefined8 **)(puStack_68 + 0x10) = puStack_60;
  if (puStack_60 == (undefined8 *)0x0) {
    puStack_60 = (undefined8 *)0x0;
  }
  else {
    *puStack_60 = &UNK_18076f9d0;
    puStack_60[1] = puStack_68;
    *(undefined4 *)(puStack_60 + 2) = 0;
    FUN_18071bce0(puStack_60);
  }
  piVar7 = piStackX_20;
  if (*(int *)(lStackX_10 + 0x38) < 1) {
    lVar8 = func_0x000180745d1e(0x58);
    puVar9 = puVar5;
    if (lVar8 != 0) {
      puVar9 = (undefined8 *)
               FUN_1806e7810(lVar8,*(undefined8 *)(puStack_68 + 10),
                             *(undefined8 *)(puStack_68 + 0x10),*(undefined8 *)(puStack_68 + 0xc),
                             puStack_68[1],puStack_68[3],puStack_68[4],
                             *(undefined8 *)(puStack_68 + 8),param_1,CONCAT44(uVar21,*puStack_68),
                             CONCAT44(uVar22,0xffffffff),puStack_68[5]);
    }
    puVar5 = *(undefined8 **)(puStack_68 + 0xe);
    if (puVar9 == puVar5) goto code_r0x00018071bb0b;
    if (puVar5 != (undefined8 *)0x0) {
      (**(code **)*puVar5)(puVar5,1);
    }
  }
  else {
    puStackX_18 = (undefined8 *)((ulonglong)puStackX_18 & 0xffffffff00000000);
    lVar8 = lStackX_10;
    puVar16 = puVar5;
    puVar18 = puVar5;
    do {
      iVar2 = (int)puVar16;
      uVar17 = 0;
      lVar3 = *(longlong *)(lVar8 + 0x40) + (longlong)puVar18;
      uVar20 = uVar17;
      if (0 < *(int *)(lVar3 + 0x1c)) {
        do {
          lVar8 = *(longlong *)(uVar20 + *(longlong *)(lVar3 + 0x20));
          iVar2 = FUN_18071bbf0(lVar8);
          piStackX_20 = (int *)CONCAT44(piStackX_20._4_4_,iVar2);
          ppiVar11 = &piStackX_20;
          if (7 < iVar2) {
            ppiVar11 = (int **)&UNK_18076f6b0;
          }
          iVar14 = *(int *)ppiVar11;
          iVar14 = (((int)puVar5 + -1 + iVar14) / iVar14) * iVar14;
          if (*(char *)(lVar8 + 0x44) == '\0') {
            iVar12 = (int)((lVar8 - *(longlong *)(*(longlong *)(lVar8 + 0x50) + 0x30)) / 0x90);
          }
          else {
            if (*(longlong *)(lVar8 + 0x60) == 0) {
              lVar3 = *(longlong *)(*(longlong *)(lVar8 + 0x30) + 0x88);
            }
            else {
              lVar3 = *(longlong *)(*(longlong *)(lVar8 + 0x60) + 0x80);
            }
            iVar12 = (int)((lVar8 - lVar3) / 0x90);
          }
          piVar7[iVar12] = iVar14;
          puVar5 = (undefined8 *)(ulonglong)(uint)(iVar14 + iVar2);
          uVar13 = (int)uVar17 + 1;
          uVar17 = (ulonglong)uVar13;
          lVar3 = *(longlong *)(lStackX_10 + 0x40) + (longlong)puVar18;
          uVar20 = uVar20 + 8;
        } while ((int)uVar13 < *(int *)(lVar3 + 0x1c));
        iVar2 = (int)puStackX_18;
        lVar8 = lStackX_10;
      }
      uVar21 = (undefined4)((ulonglong)in_stack_ffffffffffffff68 >> 0x20);
      puVar9 = (undefined8 *)0x0;
      uVar13 = iVar2 + 1;
      puVar16 = (undefined8 *)(ulonglong)uVar13;
      puStackX_18 = (undefined8 *)CONCAT44(puStackX_18._4_4_,uVar13);
      puVar18 = puVar18 + 6;
    } while ((int)uVar13 < *(int *)(lVar8 + 0x38));
    uVar6 = func_0x000180745d1e((longlong)(int)puVar5);
    *(undefined8 *)(puStack_68 + 0x12) = uVar6;
    FUN_18071b090(*(undefined8 *)(puStack_68 + 10),*(undefined8 *)(puStack_68 + 0xc),uVar6);
    lVar8 = func_0x000180745d1e(0x58);
    if (lVar8 != 0) {
      puVar9 = (undefined8 *)
               FUN_1806e78a0(lVar8,*(undefined8 *)(puStack_68 + 10),
                             *(undefined8 *)(puStack_68 + 0x10),*(undefined8 *)(puStack_68 + 0xc),
                             puStack_68[1],puStack_68[3],puStack_68[4],
                             *(undefined8 *)(puStack_68 + 0x12),CONCAT44(uVar21,puStack_68[2]),
                             *(undefined8 *)(puStack_68 + 8),param_1,*puStack_68,0xffffffff,
                             puStack_68[5]);
    }
    puVar5 = *(undefined8 **)(puStack_68 + 0xe);
    if (puVar9 == puVar5) goto code_r0x00018071bb0b;
    if (puVar5 != (undefined8 *)0x0) {
      (**(code **)*puVar5)(puVar5,1);
    }
  }
  *(undefined8 **)(puStack_68 + 0xe) = puVar9;
code_r0x00018071bb0b:
  FUN_18071b260(puStack_60);
  return puStack_60;
}

