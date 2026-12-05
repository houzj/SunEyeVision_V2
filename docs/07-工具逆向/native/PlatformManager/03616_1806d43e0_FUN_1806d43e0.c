
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d43e0(undefined8 param_1,longlong param_2,longlong param_3)

{
  char cVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  uint uVar4;
  undefined8 uVar5;
  longlong **pplVar6;
  longlong *plVar7;
  longlong *plVar8;
  longlong *plVar9;
  int iVar10;
  longlong lVar11;
  undefined8 *puVar12;
  longlong lVar13;
  ulonglong uVar14;
  longlong *plVar15;
  longlong *plVar16;
  longlong *plVar17;
  undefined1 auStack_118 [32];
  longlong lStack_f8;
  int iStack_e8;
  longlong *plStack_e0;
  longlong *plStack_d8;
  longlong lStack_d0;
  undefined8 *puStack_c8;
  longlong *plStack_c0;
  undefined8 uStack_b8;
  longlong *plStack_b0;
  longlong *plStack_a8;
  longlong *plStack_a0;
  undefined8 uStack_98;
  longlong lStack_90;
  longlong *plStack_88;
  char cStack_80;
  undefined8 uStack_78;
  undefined1 uStack_70;
  undefined7 uStack_6f;
  undefined8 uStack_60;
  ulonglong uStack_58;
  undefined8 auStack_50 [3];
  ulonglong uStack_38;
  ulonglong uStack_28;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_118;
  iStack_e8 = 0;
  plStack_c0 = (longlong *)0x0;
  uStack_b8 = 0;
  lStack_d0 = param_2;
  uStack_98 = param_1;
  lStack_90 = param_3;
  plStack_e0 = (longlong *)FUN_1806de840(&plStack_c0);
  iVar10 = 0;
  plStack_c0 = plStack_e0;
  if (0 < *(int *)(lStack_d0 + 0x48)) {
    lVar11 = 0;
    do {
      plStack_d8 = (longlong *)((longlong)iVar10 * 0xa8);
      puVar12 = (undefined8 *)(*(longlong *)(lStack_d0 + 0x50) + (longlong)plStack_d8);
      puStack_c8 = puVar12;
      uVar5 = FUN_1806c6d60(auStack_50,*puVar12,&puStack_c8);
      lStack_f8 = FUN_1806c2760(&plStack_c0,uVar5);
      FUN_1806c5830(&plStack_c0,&plStack_88,0,lStack_f8 + 0x20);
      if (0xf < uStack_38) {
        func_0x000180745cac(auStack_50[0]);
      }
      lVar13 = lStack_d0;
      if ((cStack_80 == '\0') &&
         ((*(char *)(*(longlong *)(plStack_88[8] + 0x20) + 0x4b) != '\0' ||
          (*(char *)(puVar12[4] + 0x4b) != '\0')))) {
        uVar5 = FUN_1805fb7b0(auStack_50,&UNK_180766e08,*puVar12);
        lStack_f8 = FUN_180583260(&uStack_70,uVar5,&UNK_180766dd0);
        lVar13 = lStack_d0;
        FUN_1806c8710(uStack_98,*(undefined8 *)(lStack_d0 + 8),lStack_90,0);
        if (0xf < uStack_58) {
          func_0x000180745cac(CONCAT71(uStack_6f,uStack_70));
        }
        uStack_58 = 0xf;
        uStack_60 = 0;
        uStack_70 = 0;
        if (0xf < uStack_38) {
          func_0x000180745cac(auStack_50[0]);
        }
      }
      FUN_1806d43e0(uStack_98,(longlong)plStack_d8 + *(longlong *)(lVar13 + 0x50),
                    *(undefined8 *)(lVar11 + 8 + *(longlong *)(lStack_90 + 0x60)));
      iVar10 = iVar10 + 1;
      lVar11 = lVar11 + 8;
    } while (iVar10 < *(int *)(lStack_d0 + 0x48));
  }
  iStack_e8 = 0;
  plStack_e0 = plStack_c0;
  if (0 < *(int *)(lStack_d0 + 0x2c)) {
    puStack_c8 = (undefined8 *)0x0;
    do {
      plStack_d8 = plStack_e0;
      plVar15 = *(longlong **)((longlong)puStack_c8 + *(longlong *)(lStack_d0 + 0x30));
      plStack_b0 = plVar15;
      if (*(char *)(plStack_e0[1] + 0x19) == '\0') {
        plVar17 = (longlong *)plVar15[3];
        plStack_a8 = plVar17;
        uVar2 = plVar15[2];
        plVar9 = (longlong *)plStack_e0[1];
        plVar16 = plStack_e0;
        do {
          plVar7 = plVar9 + 4;
          plVar8 = plVar15;
          if ((longlong *)0xf < plVar17) {
            plVar8 = (longlong *)*plVar15;
          }
          uVar3 = plVar9[6];
          if (0xf < (ulonglong)plVar9[7]) {
            plVar7 = (longlong *)*plVar7;
          }
          uVar14 = uVar2;
          if (uVar3 < uVar2) {
            uVar14 = uVar3;
          }
          if (uVar14 == 0) {
            uVar4 = 0;
          }
          else {
            uVar4 = func_0x00018074660a(plVar7,plVar8);
            plVar15 = plStack_b0;
            plVar16 = plStack_d8;
            plVar17 = plStack_a8;
          }
          if (uVar4 == 0) {
            if (uVar3 < uVar2) {
              uVar4 = 0xffffffff;
            }
            else {
              uVar4 = (uint)(uVar3 != uVar2);
            }
          }
          if ((int)uVar4 < 0) {
            plVar7 = (longlong *)plVar9[2];
          }
          else {
            plVar7 = (longlong *)*plVar9;
            plVar16 = plVar9;
            plStack_d8 = plVar9;
          }
          plVar9 = plVar7;
        } while (*(char *)((longlong)plVar7 + 0x19) == '\0');
        if (plVar16 == plStack_e0) goto code_r0x0001806d46c8;
        plVar9 = plVar16 + 4;
        uVar2 = plVar16[6];
        if (0xf < (ulonglong)plVar16[7]) {
          plVar9 = (longlong *)*plVar9;
        }
        uVar3 = plVar15[2];
        if ((longlong *)0xf < plVar17) {
          plVar15 = (longlong *)*plVar15;
        }
        uVar14 = uVar2;
        if (uVar3 < uVar2) {
          uVar14 = uVar3;
        }
        if (uVar14 == 0) {
          uVar4 = 0;
        }
        else {
          uVar4 = func_0x00018074660a(plVar15,plVar9);
          plVar16 = plStack_d8;
        }
        if (uVar4 == 0) {
          if (uVar3 < uVar2) {
            uVar4 = 0xffffffff;
          }
          else {
            uVar4 = (uint)(uVar3 != uVar2);
          }
        }
        if ((int)uVar4 < 0) goto code_r0x0001806d46c8;
        plStack_a0 = plVar16;
        pplVar6 = &plStack_a0;
      }
      else {
code_r0x0001806d46c8:
        plStack_88 = plStack_e0;
        pplVar6 = &plStack_88;
      }
      if ((*pplVar6 != plStack_e0) &&
         (puVar12 = (undefined8 *)(*pplVar6)[8], *(char *)(puVar12[4] + 0x4b) != '\0')) {
        uVar5 = FUN_1805fb7b0(auStack_50,&UNK_180766e08,*puVar12);
        lStack_f8 = FUN_180583260(&uStack_70,uVar5,&UNK_180766e28);
        FUN_1806c8710(uStack_98,*(undefined8 *)(lStack_d0 + 8),lStack_90,0);
        if (0xf < uStack_58) {
          func_0x000180745cac(CONCAT71(uStack_6f,uStack_70));
        }
        uStack_58 = 0xf;
        uStack_60 = 0;
        uStack_70 = 0;
        if (0xf < uStack_38) {
          func_0x000180745cac(auStack_50[0]);
        }
        plStack_e0 = plStack_c0;
      }
      iStack_e8 = iStack_e8 + 1;
      puStack_c8 = puStack_c8 + 0x12;
    } while (iStack_e8 < *(int *)(lStack_d0 + 0x2c));
  }
  iStack_e8 = 0;
  if (0 < *(int *)(lStack_d0 + 0x58)) {
    puStack_c8 = (undefined8 *)0x0;
    do {
      plStack_d8 = plStack_e0;
      plVar15 = *(longlong **)((longlong)puStack_c8 + *(longlong *)(lStack_d0 + 0x60));
      plStack_88 = plVar15;
      if (*(char *)(plStack_e0[1] + 0x19) == '\0') {
        plVar17 = (longlong *)plVar15[3];
        plStack_a0 = plVar17;
        uVar2 = plVar15[2];
        plVar9 = (longlong *)plStack_e0[1];
        plVar16 = plStack_e0;
        do {
          plVar7 = plVar9 + 4;
          plVar8 = plVar15;
          if ((longlong *)0xf < plVar17) {
            plVar8 = (longlong *)*plVar15;
          }
          uVar3 = plVar9[6];
          if (0xf < (ulonglong)plVar9[7]) {
            plVar7 = (longlong *)*plVar7;
          }
          uVar14 = uVar2;
          if (uVar3 < uVar2) {
            uVar14 = uVar3;
          }
          if (uVar14 == 0) {
            uVar4 = 0;
          }
          else {
            uVar4 = func_0x00018074660a(plVar7,plVar8);
            plVar15 = plStack_88;
            plVar16 = plStack_d8;
            plVar17 = plStack_a0;
          }
          if (uVar4 == 0) {
            if (uVar3 < uVar2) {
              uVar4 = 0xffffffff;
            }
            else {
              uVar4 = (uint)(uVar3 != uVar2);
            }
          }
          if ((int)uVar4 < 0) {
            plVar7 = (longlong *)plVar9[2];
          }
          else {
            plVar7 = (longlong *)*plVar9;
            plVar16 = plVar9;
            plStack_d8 = plVar9;
          }
          plVar9 = plVar7;
        } while (*(char *)((longlong)plVar7 + 0x19) == '\0');
        if (plVar16 == plStack_e0) goto code_r0x0001806d48d8;
        plVar9 = plVar16 + 4;
        uVar2 = plVar16[6];
        if (0xf < (ulonglong)plVar16[7]) {
          plVar9 = (longlong *)*plVar9;
        }
        uVar3 = plVar15[2];
        if ((longlong *)0xf < plVar17) {
          plVar15 = (longlong *)*plVar15;
        }
        uVar14 = uVar2;
        if (uVar3 < uVar2) {
          uVar14 = uVar3;
        }
        if (uVar14 == 0) {
          uVar4 = 0;
        }
        else {
          uVar4 = func_0x00018074660a(plVar15,plVar9);
          plVar16 = plStack_d8;
        }
        if (uVar4 == 0) {
          if (uVar3 < uVar2) {
            uVar4 = 0xffffffff;
          }
          else {
            uVar4 = (uint)(uVar3 != uVar2);
          }
        }
        if ((int)uVar4 < 0) goto code_r0x0001806d48d8;
        plStack_a8 = plVar16;
        pplVar6 = &plStack_a8;
      }
      else {
code_r0x0001806d48d8:
        plStack_b0 = plStack_e0;
        pplVar6 = &plStack_b0;
      }
      if ((*pplVar6 != plStack_e0) &&
         (puVar12 = (undefined8 *)(*pplVar6)[8], *(char *)(puVar12[4] + 0x4b) != '\0')) {
        uVar5 = FUN_1805fb7b0(auStack_50,&UNK_180766e08,*puVar12);
        lStack_f8 = FUN_180583260(&uStack_70,uVar5,&UNK_180766e50);
        FUN_1806c8710(uStack_98,*(undefined8 *)(lStack_d0 + 8),lStack_90,0);
        if (0xf < uStack_58) {
          func_0x000180745cac(CONCAT71(uStack_6f,uStack_70));
        }
        uStack_58 = 0xf;
        uStack_60 = 0;
        uStack_70 = 0;
        if (0xf < uStack_38) {
          func_0x000180745cac(auStack_50[0]);
        }
        plStack_e0 = plStack_c0;
      }
      iStack_e8 = iStack_e8 + 1;
      puStack_c8 = puStack_c8 + 7;
    } while (iStack_e8 < *(int *)(lStack_d0 + 0x58));
  }
  iStack_e8 = 0;
  if (0 < *(int *)(lStack_d0 + 0x38)) {
    puStack_c8 = (undefined8 *)0x0;
    do {
      plStack_d8 = plStack_e0;
      plVar15 = *(longlong **)((longlong)puStack_c8 + *(longlong *)(lStack_d0 + 0x40));
      plStack_88 = plVar15;
      if (*(char *)(plStack_e0[1] + 0x19) == '\0') {
        plVar17 = (longlong *)plVar15[3];
        plStack_a0 = plVar17;
        uVar2 = plVar15[2];
        plVar9 = (longlong *)plStack_e0[1];
        plVar16 = plStack_e0;
        do {
          plVar7 = plVar9 + 4;
          plVar8 = plVar15;
          if ((longlong *)0xf < plVar17) {
            plVar8 = (longlong *)*plVar15;
          }
          uVar3 = plVar9[6];
          if (0xf < (ulonglong)plVar9[7]) {
            plVar7 = (longlong *)*plVar7;
          }
          uVar14 = uVar2;
          if (uVar3 < uVar2) {
            uVar14 = uVar3;
          }
          if (uVar14 == 0) {
            uVar4 = 0;
          }
          else {
            uVar4 = func_0x00018074660a(plVar7,plVar8);
            plVar15 = plStack_88;
            plVar16 = plStack_d8;
            plVar17 = plStack_a0;
          }
          if (uVar4 == 0) {
            if (uVar3 < uVar2) {
              uVar4 = 0xffffffff;
            }
            else {
              uVar4 = (uint)(uVar3 != uVar2);
            }
          }
          if ((int)uVar4 < 0) {
            plVar7 = (longlong *)plVar9[2];
          }
          else {
            plVar7 = (longlong *)*plVar9;
            plVar16 = plVar9;
            plStack_d8 = plVar9;
          }
          plVar9 = plVar7;
        } while (*(char *)((longlong)plVar7 + 0x19) == '\0');
        if (plVar16 == plStack_e0) goto code_r0x0001806d4ae8;
        plVar9 = plVar16 + 4;
        uVar2 = plVar16[6];
        if (0xf < (ulonglong)plVar16[7]) {
          plVar9 = (longlong *)*plVar9;
        }
        uVar3 = plVar15[2];
        if ((longlong *)0xf < plVar17) {
          plVar15 = (longlong *)*plVar15;
        }
        uVar14 = uVar2;
        if (uVar3 < uVar2) {
          uVar14 = uVar3;
        }
        if (uVar14 == 0) {
          uVar4 = 0;
        }
        else {
          uVar4 = func_0x00018074660a(plVar15,plVar9);
          plVar16 = plStack_d8;
        }
        if (uVar4 == 0) {
          if (uVar3 < uVar2) {
            uVar4 = 0xffffffff;
          }
          else {
            uVar4 = (uint)(uVar3 != uVar2);
          }
        }
        if ((int)uVar4 < 0) goto code_r0x0001806d4ae8;
        plStack_a8 = plVar16;
        pplVar6 = &plStack_a8;
      }
      else {
code_r0x0001806d4ae8:
        plStack_b0 = plStack_e0;
        pplVar6 = &plStack_b0;
      }
      if ((*pplVar6 != plStack_e0) &&
         (puVar12 = (undefined8 *)(*pplVar6)[8], *(char *)(puVar12[4] + 0x4b) != '\0')) {
        uVar5 = FUN_1805fb7b0(auStack_50,&UNK_180766e08,*puVar12);
        lStack_f8 = FUN_180583260(&uStack_70,uVar5,&UNK_180766e78);
        FUN_1806c8710(uStack_98,*(undefined8 *)(lStack_d0 + 8),lStack_90,0);
        if (0xf < uStack_58) {
          func_0x000180745cac(CONCAT71(uStack_6f,uStack_70));
        }
        uStack_58 = 0xf;
        uStack_60 = 0;
        uStack_70 = 0;
        if (0xf < uStack_38) {
          func_0x000180745cac(auStack_50[0]);
        }
        plStack_e0 = plStack_c0;
      }
      iStack_e8 = iStack_e8 + 1;
      puStack_c8 = puStack_c8 + 6;
    } while (iStack_e8 < *(int *)(lStack_d0 + 0x38));
  }
  cVar1 = *(char *)(plStack_e0[1] + 0x19);
  plVar15 = (longlong *)plStack_e0[1];
  plVar17 = plStack_e0;
  while (cVar1 == '\0') {
    FUN_1806df680(&plStack_c0,plVar15[2]);
    plVar17 = (longlong *)*plVar15;
    if (0xf < (ulonglong)plVar15[7]) {
      func_0x000180745cac(plVar15[4]);
    }
    plVar15[7] = 0xf;
    plVar15[6] = 0;
    *(undefined1 *)(plVar15 + 4) = 0;
    func_0x000180745cac(plVar15);
    cVar1 = *(char *)((longlong)plVar17 + 0x19);
    plVar15 = plVar17;
    plVar17 = plStack_c0;
  }
  plVar17[1] = (longlong)plVar17;
  *plStack_c0 = (longlong)plStack_c0;
  plStack_c0[2] = (longlong)plStack_c0;
  uStack_b8 = 0;
  func_0x000180745cac(plStack_c0);
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_118);
  return;
}

