
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d5340(longlong param_1,undefined8 *param_2,int param_3)

{
  longlong lVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  longlong lVar4;
  undefined8 *puVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  ulonglong uVar8;
  undefined8 *puVar9;
  longlong *plVar10;
  undefined8 *puVar11;
  ulonglong uVar12;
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
  
  uStack_b0 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  uVar12 = (longlong)param_2 * 0xffff + (longlong)param_3;
  uVar8 = *(ulonglong *)(param_1 + 0x128) & uVar12;
  if (*(ulonglong *)(param_1 + 0x130) <= uVar8) {
    uVar8 = uVar8 + (-1 - (*(ulonglong *)(param_1 + 0x128) >> 1));
  }
  lVar1 = *(longlong *)(param_1 + 0x110);
  puVar11 = *(undefined8 **)(lVar1 + uVar8 * 0x10);
  puVar5 = *(undefined8 **)(param_1 + 0x100);
  while( true ) {
    puVar9 = puVar5;
    if (*(undefined8 **)(lVar1 + uVar8 * 0x10) != puVar5) {
      puVar9 = (undefined8 *)**(undefined8 **)(lVar1 + uVar8 * 0x10 + 8);
    }
    puVar2 = puVar5;
    if (puVar11 == puVar9) goto code_r0x0001806d541c;
    if (((undefined8 *)puVar11[2] == param_2) && (*(int *)(puVar11 + 3) == param_3)) break;
    puVar11 = (undefined8 *)*puVar11;
  }
  if ((param_2 != (undefined8 *)puVar11[2]) ||
     (puVar2 = puVar11, uStack_a8 = puVar11, param_3 != *(int *)(puVar11 + 3))) {
    puVar2 = puVar5;
    uStack_a8 = puVar5;
  }
code_r0x0001806d541c:
  if ((puVar2 == puVar5) || (puVar2[4] == 0)) {
    lVar1 = param_1 + 0x1c8;
    func_0x0001806e5a40(lVar1);
    puVar11 = (undefined8 *)(param_1 + 0x140);
    uVar8 = *(ulonglong *)(param_1 + 0x168) & uVar12;
    if (*(ulonglong *)(param_1 + 0x170) <= uVar8) {
      uVar8 = uVar8 + (-1 - (*(ulonglong *)(param_1 + 0x168) >> 1));
    }
    lVar4 = *(longlong *)(param_1 + 0x150);
    puVar5 = *(undefined8 **)(lVar4 + uVar8 * 0x10);
    puVar9 = (undefined8 *)*puVar11;
    while( true ) {
      puVar2 = puVar9;
      if (*(undefined8 **)(lVar4 + uVar8 * 0x10) != puVar9) {
        puVar2 = (undefined8 *)**(undefined8 **)(lVar4 + uVar8 * 0x10 + 8);
      }
      puVar3 = puVar9;
      if (puVar5 == puVar2) goto code_r0x0001806d54c9;
      if (((undefined8 *)puVar5[2] == param_2) && (*(int *)(puVar5 + 3) == param_3)) break;
      puVar5 = (undefined8 *)*puVar5;
    }
    if ((param_2 != (undefined8 *)puVar5[2]) ||
       (puVar3 = puVar5, uStack_a8 = puVar5, param_3 != *(int *)(puVar5 + 3))) {
      puVar3 = puVar9;
      uStack_a8 = puVar9;
    }
code_r0x0001806d54c9:
    if ((puVar3 == puVar9) || (puVar3[4] == 0)) {
      func_0x0001806e5b40(lVar1);
      lStack_b8 = lVar1;
      func_0x0001806e5a40(lVar1);
      uVar12 = *(ulonglong *)(param_1 + 0x168) & uVar12;
      if (*(ulonglong *)(param_1 + 0x170) <= uVar12) {
        uVar12 = uVar12 + (-1 - (*(ulonglong *)(param_1 + 0x168) >> 1));
      }
      lVar4 = *(longlong *)(param_1 + 0x150);
      puVar5 = *(undefined8 **)(lVar4 + uVar12 * 0x10);
      puVar9 = (undefined8 *)*puVar11;
      while( true ) {
        puVar2 = puVar9;
        if (*(undefined8 **)(lVar4 + uVar12 * 0x10) != puVar9) {
          puVar2 = (undefined8 *)**(undefined8 **)(lVar4 + uVar12 * 0x10 + 8);
        }
        puVar3 = puVar9;
        if (puVar5 == puVar2) goto code_r0x0001806d557c;
        if (((undefined8 *)puVar5[2] == param_2) && (*(int *)(puVar5 + 3) == param_3)) break;
        puVar5 = (undefined8 *)*puVar5;
      }
      if ((param_2 != (undefined8 *)puVar5[2]) ||
         (puVar3 = puVar5, uStack_a8 = puVar5, param_3 != *(int *)(puVar5 + 3))) {
        puVar3 = puVar9;
        uStack_a8 = puVar9;
      }
code_r0x0001806d557c:
      if ((puVar3 == puVar9) || (puVar3[4] == 0)) {
        plVar10 = (longlong *)*param_2;
        if (0xf < (ulonglong)plVar10[3]) {
          plVar10 = (longlong *)*plVar10;
        }
        FUN_18072b6f0(&uStack_68,&UNK_1807656e8,plVar10,param_3);
        lVar4 = FUN_1806e3830();
        uVar7 = *(undefined8 *)(lVar4 + 0x20);
        puVar5 = (undefined8 *)FUN_1806ca010(uVar7,0x28);
        uVar6 = FUN_1806ca240(uVar7,&uStack_68);
        *puVar5 = uVar6;
        uVar6 = FUN_180583670(&uStack_a8,param_2[1],&UNK_1807cfcb0);
        uVar6 = FUN_1806c0350(&uStack_88,uVar6,&uStack_68);
        uVar7 = FUN_1806ca240(uVar7,uVar6);
        puVar5[1] = uVar7;
        if (0xf < uStack_70) {
          func_0x000180745cac(CONCAT44(uStack_84,uStack_88));
        }
        uStack_70 = 0xf;
        puStack_78 = (undefined8 *)0x0;
        uStack_88 = uStack_88 & 0xffffff00;
        if (0xf < uStack_90) {
          func_0x000180745cac(uStack_a8);
        }
        *(int *)(puVar5 + 2) = param_3;
        puVar5[3] = param_2;
        uVar7 = FUN_180718a10();
        puVar5[4] = uVar7;
        uStack_a8._0_4_ = (uint)param_2;
        uStack_a8._4_4_ = (undefined4)((ulonglong)param_2 >> 0x20);
        uStack_88 = (uint)uStack_a8;
        uStack_84 = uStack_a8._4_4_;
        uStack_7c = uStack_9c;
        uStack_a8 = param_2;
        iStack_a0 = param_3;
        iStack_80 = param_3;
        puStack_78 = puVar5;
        FUN_1806c3690(puVar11,&uStack_a8,&uStack_88,uRam000000018085cdcc);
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

