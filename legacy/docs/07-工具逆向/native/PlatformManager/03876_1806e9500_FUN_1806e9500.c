
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806e9500(longlong *param_1,undefined8 param_2,longlong param_3)

{
  longlong lVar1;
  longlong lVar2;
  undefined8 *puVar3;
  int iVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  longlong lVar7;
  undefined8 *puVar8;
  undefined8 uVar9;
  undefined8 uVar10;
  ulonglong uVar11;
  undefined8 *puVar12;
  longlong *plVar13;
  undefined8 *puVar14;
  ulonglong uVar15;
  undefined1 auStack_d8 [32];
  longlong lStack_b8;
  undefined8 uStack_b0;
  undefined8 uStack_a8;
  int iStack_a0;
  undefined4 uStack_9c;
  ulonglong uStack_90;
  uint uStack_88;
  undefined4 uStack_84;
  int iStack_80;
  undefined4 uStack_7c;
  undefined8 *puStack_78;
  ulonglong uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_40;
  
  iVar4 = (**(code **)(*param_1 + 200))();
  puVar3 = *(undefined8 **)(param_3 + 0x70);
  lVar7 = *(longlong *)(puVar3[2] + 0x98);
  uStack_b0 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  uVar15 = (longlong)puVar3 * 0xffff + (longlong)iVar4;
  uVar11 = *(ulonglong *)(lVar7 + 0x128) & uVar15;
  if (*(ulonglong *)(lVar7 + 0x130) <= uVar11) {
    uVar11 = uVar11 + (-1 - (*(ulonglong *)(lVar7 + 0x128) >> 1));
  }
  lVar1 = *(longlong *)(lVar7 + 0x110);
  puVar14 = *(undefined8 **)(lVar1 + uVar11 * 0x10);
  puVar8 = *(undefined8 **)(lVar7 + 0x100);
  while( true ) {
    puVar12 = puVar8;
    if (*(undefined8 **)(lVar1 + uVar11 * 0x10) != puVar8) {
      puVar12 = (undefined8 *)**(undefined8 **)(lVar1 + uVar11 * 0x10 + 8);
    }
    puVar5 = puVar8;
    if (puVar14 == puVar12) goto code_r0x0001806d541c;
    if (((undefined8 *)puVar14[2] == puVar3) && (*(int *)(puVar14 + 3) == iVar4)) break;
    puVar14 = (undefined8 *)*puVar14;
  }
  if ((puVar3 != (undefined8 *)puVar14[2]) ||
     (puVar5 = puVar14, uStack_a8 = puVar14, iVar4 != *(int *)(puVar14 + 3))) {
    puVar5 = puVar8;
    uStack_a8 = puVar8;
  }
code_r0x0001806d541c:
  if ((puVar5 == puVar8) || (puVar5[4] == 0)) {
    lVar1 = lVar7 + 0x1c8;
    func_0x0001806e5a40(lVar1);
    puVar14 = (undefined8 *)(lVar7 + 0x140);
    uVar11 = *(ulonglong *)(lVar7 + 0x168) & uVar15;
    if (*(ulonglong *)(lVar7 + 0x170) <= uVar11) {
      uVar11 = uVar11 + (-1 - (*(ulonglong *)(lVar7 + 0x168) >> 1));
    }
    lVar2 = *(longlong *)(lVar7 + 0x150);
    puVar8 = *(undefined8 **)(lVar2 + uVar11 * 0x10);
    puVar12 = (undefined8 *)*puVar14;
    while( true ) {
      puVar5 = puVar12;
      if (*(undefined8 **)(lVar2 + uVar11 * 0x10) != puVar12) {
        puVar5 = (undefined8 *)**(undefined8 **)(lVar2 + uVar11 * 0x10 + 8);
      }
      puVar6 = puVar12;
      if (puVar8 == puVar5) goto code_r0x0001806d54c9;
      if (((undefined8 *)puVar8[2] == puVar3) && (*(int *)(puVar8 + 3) == iVar4)) break;
      puVar8 = (undefined8 *)*puVar8;
    }
    if ((puVar3 != (undefined8 *)puVar8[2]) ||
       (puVar6 = puVar8, uStack_a8 = puVar8, iVar4 != *(int *)(puVar8 + 3))) {
      puVar6 = puVar12;
      uStack_a8 = puVar12;
    }
code_r0x0001806d54c9:
    if ((puVar6 == puVar12) || (puVar6[4] == 0)) {
      func_0x0001806e5b40(lVar1);
      lStack_b8 = lVar1;
      func_0x0001806e5a40(lVar1);
      uVar15 = *(ulonglong *)(lVar7 + 0x168) & uVar15;
      if (*(ulonglong *)(lVar7 + 0x170) <= uVar15) {
        uVar15 = uVar15 + (-1 - (*(ulonglong *)(lVar7 + 0x168) >> 1));
      }
      lVar7 = *(longlong *)(lVar7 + 0x150);
      puVar8 = *(undefined8 **)(lVar7 + uVar15 * 0x10);
      puVar12 = (undefined8 *)*puVar14;
      while( true ) {
        puVar5 = puVar12;
        if (*(undefined8 **)(lVar7 + uVar15 * 0x10) != puVar12) {
          puVar5 = (undefined8 *)**(undefined8 **)(lVar7 + uVar15 * 0x10 + 8);
        }
        puVar6 = puVar12;
        if (puVar8 == puVar5) goto code_r0x0001806d557c;
        if (((undefined8 *)puVar8[2] == puVar3) && (*(int *)(puVar8 + 3) == iVar4)) break;
        puVar8 = (undefined8 *)*puVar8;
      }
      if ((puVar3 != (undefined8 *)puVar8[2]) ||
         (puVar6 = puVar8, uStack_a8 = puVar8, iVar4 != *(int *)(puVar8 + 3))) {
        puVar6 = puVar12;
        uStack_a8 = puVar12;
      }
code_r0x0001806d557c:
      if ((puVar6 == puVar12) || (puVar6[4] == 0)) {
        plVar13 = (longlong *)*puVar3;
        if (0xf < (ulonglong)plVar13[3]) {
          plVar13 = (longlong *)*plVar13;
        }
        FUN_18072b6f0(&uStack_68,&UNK_1807656e8,plVar13,iVar4);
        lVar7 = FUN_1806e3830();
        uVar10 = *(undefined8 *)(lVar7 + 0x20);
        puVar8 = (undefined8 *)FUN_1806ca010(uVar10,0x28);
        uVar9 = FUN_1806ca240(uVar10,&uStack_68);
        *puVar8 = uVar9;
        uVar9 = FUN_180583670(&uStack_a8,puVar3[1],&UNK_1807cfcb0);
        uVar9 = FUN_1806c0350(&uStack_88,uVar9,&uStack_68);
        uVar10 = FUN_1806ca240(uVar10,uVar9);
        puVar8[1] = uVar10;
        if (0xf < uStack_70) {
          func_0x000180745cac(CONCAT44(uStack_84,uStack_88));
        }
        uStack_70 = 0xf;
        puStack_78 = (undefined8 *)0x0;
        uStack_88 = uStack_88 & 0xffffff00;
        if (0xf < uStack_90) {
          func_0x000180745cac(uStack_a8);
        }
        *(int *)(puVar8 + 2) = iVar4;
        puVar8[3] = puVar3;
        uVar10 = FUN_180718a10();
        puVar8[4] = uVar10;
        uStack_a8._0_4_ = (uint)puVar3;
        uStack_a8._4_4_ = (undefined4)((ulonglong)puVar3 >> 0x20);
        uStack_88 = (uint)uStack_a8;
        uStack_84 = uStack_a8._4_4_;
        uStack_7c = uStack_9c;
        uStack_a8 = puVar3;
        iStack_a0 = iVar4;
        iStack_80 = iVar4;
        puStack_78 = puVar8;
        FUN_1806c3690(puVar14,&uStack_a8,&uStack_88,uRam000000018085cdcc);
        if (0xf < uStack_50) {
          func_0x000180745cac(CONCAT71(uStack_67,uStack_68));
        }
        uStack_50 = 0xf;
        uStack_58 = 0;
        uStack_68 = 0;
      }
      func_0x0001806e5b40(lVar1);
    }
    else {
      func_0x0001806e5b40(lVar1);
    }
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_d8);
  return;
}

