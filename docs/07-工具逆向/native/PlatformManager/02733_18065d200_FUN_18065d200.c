
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18065d200(undefined8 param_1,ulonglong param_2,longlong *param_3,longlong *param_4,
                  undefined8 *param_5)

{
  char cVar1;
  longlong *plVar2;
  code *pcVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong lVar6;
  longlong *plVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  int iVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  int iVar13;
  longlong lVar14;
  longlong lVar15;
  int *piVar16;
  uint uVar17;
  longlong lVar18;
  longlong lVar19;
  undefined1 auStack_e8 [32];
  longlong lStack_c8;
  undefined4 uStack_b8;
  int iStack_b4;
  int aiStack_b0 [2];
  int *piStack_a8;
  ulonglong uStack_a0;
  longlong *plStack_98;
  undefined8 *puStack_90;
  longlong *plStack_88;
  longlong lStack_80;
  undefined8 *puStack_78;
  longlong lStack_70;
  undefined8 *puStack_68;
  longlong lStack_60;
  undefined8 *puStack_58;
  undefined8 uStack_50;
  ulonglong uStack_48;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  puStack_58 = param_5;
  uStack_b8 = 0;
  iStack_b4 = 0;
  uStack_a0 = param_2;
  plStack_98 = param_4;
  plStack_88 = param_3;
  if (0 < *(int *)(param_2 + 0x38)) {
    piStack_a8 = (int *)0x0;
    do {
      piVar16 = piStack_a8;
      lVar14 = *(longlong *)(*(longlong *)(uStack_a0 + 0x40) + 8 + (longlong)piStack_a8);
      aiStack_b0[0] = *(int *)(lVar14 + 0x38);
      lVar18 = 0;
      lStack_70 = 0;
      puVar4 = (undefined8 *)FUN_1805a18b0();
      puStack_68 = (undefined8 *)0x0;
      lVar19 = 0;
      lStack_60 = 0;
      puStack_78 = puVar4;
      puVar5 = (undefined8 *)FUN_1805a18b0();
      iVar13 = 0;
      puStack_68 = puVar5;
      if (0 < *(int *)(lVar14 + 0x18)) {
        lVar15 = 8;
        do {
          uStack_b8 = *(undefined4 *)(lVar15 + *(longlong *)(lVar14 + 0x20));
          lVar6 = FUN_1805a2b50(uStack_b8,puVar4,puVar4[1],&uStack_b8);
          if (lVar18 == 0xaaaaaaaaaaaaaa9) {
            __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
            pcVar3 = (code *)swi(3);
            (*pcVar3)();
            return;
          }
          lVar18 = lVar18 + 1;
          puVar4[1] = lVar6;
          **(longlong **)(lVar6 + 8) = lVar6;
          iVar13 = iVar13 + 1;
          lVar15 = lVar15 + 4;
          piVar16 = piStack_a8;
          lStack_70 = lVar18;
        } while (iVar13 < *(int *)(lVar14 + 0x18));
      }
      param_2 = 0;
      if (0 < *(int *)(lVar14 + 0x28)) {
        lVar18 = 8;
        do {
          uStack_b8 = *(undefined4 *)(lVar18 + *(longlong *)(lVar14 + 0x30));
          lVar15 = FUN_1805a2b50(uStack_b8,puVar5,puVar5[1],&uStack_b8);
          if (lVar19 == 0xaaaaaaaaaaaaaa9) {
            __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
            goto code_r0x00018065d4c9;
          }
          lVar19 = lVar19 + 1;
          puVar5[1] = lVar15;
          **(longlong **)(lVar15 + 8) = lVar15;
          uVar17 = (int)param_2 + 1;
          param_2 = (ulonglong)uVar17;
          lVar18 = lVar18 + 4;
          lStack_60 = lVar19;
        } while ((int)uVar17 < *(int *)(lVar14 + 0x28));
      }
      plVar7 = plStack_88;
      puVar12 = (undefined8 *)*plStack_88;
      cVar1 = *(char *)((longlong)puVar12[1] + 0x19);
      puVar11 = puVar12;
      puVar9 = (undefined8 *)puVar12[1];
      while (cVar1 == '\0') {
        if (*(int *)(puVar9 + 4) < aiStack_b0[0]) {
          puVar8 = (undefined8 *)puVar9[2];
          puVar9 = puVar11;
        }
        else {
          puVar8 = (undefined8 *)*puVar9;
        }
        puVar11 = puVar9;
        puVar9 = puVar8;
        cVar1 = *(char *)((longlong)puVar8 + 0x19);
      }
      if ((puVar11 == puVar12) || (aiStack_b0[0] < *(int *)(puVar11 + 4))) {
        piStack_a8 = aiStack_b0;
        lStack_c8 = FUN_1805a30b0(plStack_88,aiStack_b0[0],&piStack_a8);
        FUN_1805a3150(plVar7,&puStack_90,puVar11,lStack_c8 + 0x20);
        puVar11 = puStack_90;
      }
      if ((undefined8 **)(puVar11 + 5) != &puStack_78) {
        FUN_1805a2030(puVar11 + 5);
      }
      if ((undefined8 **)(puVar11 + 7) != &puStack_68) {
        FUN_1805a2030();
      }
      puVar12 = (undefined8 *)*puVar5;
      *puVar5 = puVar5;
      puVar5[1] = puVar5;
      while (puVar12 != puVar5) {
        puVar12 = (undefined8 *)*puVar12;
        __3_YAXPEAX_Z();
      }
      __3_YAXPEAX_Z(puVar5);
      puVar5 = (undefined8 *)*puVar4;
      *puVar4 = puVar4;
      puVar4[1] = puVar4;
      while (puVar5 != puVar4) {
        puVar5 = (undefined8 *)*puVar5;
        __3_YAXPEAX_Z();
      }
      __3_YAXPEAX_Z(puVar4);
      iStack_b4 = iStack_b4 + 1;
      piStack_a8 = piVar16 + 2;
      param_2 = uStack_a0;
    } while (iStack_b4 < *(int *)(uStack_a0 + 0x38));
  }
code_r0x00018065d4c9:
  plVar7 = plStack_98;
  iVar13 = 0;
  if (0 < *(int *)(param_2 + 0x50)) {
    lVar14 = 0;
    do {
      lVar18 = *(longlong *)(lVar14 + 8 + *(longlong *)(param_2 + 0x58));
      iVar10 = 0;
      if (0 < *(int *)(lVar18 + 0x20)) {
        lVar19 = 0;
        do {
          lVar15 = *plVar7;
          lVar6 = FUN_1805a2d50(plVar7,lVar15,*(undefined8 *)(lVar15 + 8),
                                *(undefined8 *)(*(longlong *)(lVar18 + 0x28) + 8 + lVar19));
          if (plVar7[1] == 0x555555555555554) {
            __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
            pcVar3 = (code *)swi(3);
            (*pcVar3)();
            return;
          }
          plVar7[1] = plVar7[1] + 1;
          *(longlong *)(lVar15 + 8) = lVar6;
          **(longlong **)(lVar6 + 8) = lVar6;
          iVar10 = iVar10 + 1;
          lVar19 = lVar19 + 8;
        } while (iVar10 < *(int *)(lVar18 + 0x20));
      }
      iVar13 = iVar13 + 1;
      lVar14 = lVar14 + 8;
      param_2 = uStack_a0;
    } while (iVar13 < *(int *)(uStack_a0 + 0x50));
  }
  iVar13 = 0;
  if (0 < *(int *)(param_2 + 0x68)) {
    lVar14 = 0;
    do {
      lVar18 = *(longlong *)(lVar14 + 8 + *(longlong *)(param_2 + 0x70));
      iStack_b4 = *(int *)(lVar18 + 0x28);
      lVar19 = 0;
      lStack_80 = 0;
      plVar7 = (longlong *)FUN_1805a18b0();
      iVar10 = 0;
      plStack_88 = plVar7;
      if (0 < *(int *)(lVar18 + 0x18)) {
        lVar15 = 8;
        do {
          uStack_b8 = *(undefined4 *)(lVar15 + *(longlong *)(lVar18 + 0x20));
          lVar6 = FUN_1805a2b50(uStack_b8,plVar7,plVar7[1],&uStack_b8);
          if (lVar19 == 0xaaaaaaaaaaaaaa9) {
            __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
            goto code_r0x00018065d6eb;
          }
          lVar19 = lVar19 + 1;
          plVar7[1] = lVar6;
          **(longlong **)(lVar6 + 8) = lVar6;
          iVar10 = iVar10 + 1;
          lVar15 = lVar15 + 4;
          param_2 = uStack_a0;
          lStack_80 = lVar19;
        } while (iVar10 < *(int *)(lVar18 + 0x18));
      }
      puVar11 = puStack_58;
      puVar4 = (undefined8 *)*puStack_58;
      cVar1 = *(char *)((longlong)puVar4[1] + 0x19);
      puVar5 = puVar4;
      puVar12 = (undefined8 *)puVar4[1];
      while (cVar1 == '\0') {
        if (*(int *)(puVar12 + 4) < iStack_b4) {
          puVar9 = (undefined8 *)puVar12[2];
          puVar12 = puVar5;
        }
        else {
          puVar9 = (undefined8 *)*puVar12;
        }
        puVar5 = puVar12;
        puVar12 = puVar9;
        cVar1 = *(char *)((longlong)puVar9 + 0x19);
      }
      if ((puVar5 == puVar4) || (iStack_b4 < *(int *)(puVar5 + 4))) {
        plStack_98 = (longlong *)&iStack_b4;
        lStack_c8 = FUN_1805a33a0(puStack_58,iStack_b4,&plStack_98);
        FUN_1805a3420(puVar11,&puStack_90,puVar5,lStack_c8 + 0x20);
        puVar5 = puStack_90;
      }
      if ((longlong **)(puVar5 + 5) != &plStack_88) {
        FUN_1805a2030();
      }
      plVar2 = (longlong *)*plVar7;
      *plVar7 = (longlong)plVar7;
      plVar7[1] = (longlong)plVar7;
      lStack_80 = 0;
      while (plVar2 != plVar7) {
        plVar2 = (longlong *)*plVar2;
        __3_YAXPEAX_Z();
      }
      __3_YAXPEAX_Z(plVar7);
      iVar13 = iVar13 + 1;
      lVar14 = lVar14 + 8;
    } while (iVar13 < *(int *)(param_2 + 0x68));
  }
code_r0x00018065d6eb:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_e8);
  return;
}

