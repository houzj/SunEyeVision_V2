
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18000d2b8(uint *param_1,uint *param_2,undefined4 param_3)

{
  uint uVar1;
  uint uVar2;
  int iVar3;
  longlong lVar4;
  uint uVar5;
  ulonglong uVar6;
  longlong *plVar7;
  uint *puVar8;
  int iVar9;
  int iVar10;
  ulonglong uVar11;
  longlong *plVar12;
  ulonglong *puVar13;
  uint *puVar14;
  ulonglong auStackX_8 [2];
  undefined *puStack_40;
  
  puStack_40 = &UNK_18000d2d2;
  lVar4 = FUN_180746640();
  lVar4 = -lVar4;
  *(ulonglong *)(&stack0x00001008 + lVar4) =
       _DAT_1808559e0 ^ (ulonglong)(&stack0xffffffffffffffc8 + lVar4);
  uVar1 = *param_1;
  uVar5 = *param_2;
  iVar10 = 0;
  *(undefined4 *)(&stack0xffffffffffffffe8 + lVar4) = param_3;
  *(uint **)(&stack0xfffffffffffffff8 + lVar4) = param_1;
  if ((int)param_1[1] < (int)(uVar5 + 1)) {
    *(undefined **)((longlong)&puStack_40 + lVar4) = &UNK_18000d30a;
    iVar3 = FUN_18000f0e4();
    if (iVar3 != 0) goto code_r0x00018000d470;
  }
  puVar14 = *(uint **)(param_1 + 4);
  puVar13 = (ulonglong *)((longlong)auStackX_8 + lVar4);
  uVar5 = 0;
  if (0 < (int)*param_1) {
    uVar5 = *param_1;
    uVar11 = (ulonglong)uVar5;
    puVar8 = puVar14;
    do {
      uVar2 = *puVar8;
      puVar8 = puVar8 + 1;
      *puVar13 = (ulonglong)uVar2;
      puVar13 = puVar13 + 1;
      uVar11 = uVar11 - 1;
    } while (uVar11 != 0);
  }
  uVar2 = *param_2;
  iVar3 = uVar2 * 2 + 1;
  if ((int)uVar5 < iVar3) {
    *(undefined **)((longlong)&puStack_40 + lVar4) = &UNK_18000d35b;
    func_0x000180746610(puVar13,0,(ulonglong)(iVar3 - uVar5) << 3);
  }
  uVar5 = 0;
  if (0 < (int)uVar2) {
    iVar9 = *(int *)(&stack0xffffffffffffffe8 + lVar4);
    puVar13 = (ulonglong *)((longlong)auStackX_8 + lVar4);
    *(ulonglong *)(&stack0xfffffffffffffff0 + lVar4) = (ulonglong)uVar2;
    plVar7 = (longlong *)((longlong)auStackX_8 + lVar4);
    do {
      uVar11 = *puVar13;
      puVar8 = *(uint **)(param_2 + 4);
      if (0 < (int)uVar2) {
        uVar6 = (ulonglong)uVar2;
        plVar12 = plVar7;
        do {
          uVar5 = *puVar8;
          puVar8 = puVar8 + 1;
          *plVar12 = *plVar12 + (ulonglong)uVar5 * (ulonglong)((int)uVar11 * iVar9 & 0xfffffff);
          plVar12 = plVar12 + 1;
          uVar6 = uVar6 - 1;
        } while (uVar6 != 0);
      }
      uVar11 = *puVar13;
      plVar7 = plVar7 + 1;
      puVar13 = puVar13 + 1;
      *puVar13 = *puVar13 + (uVar11 >> 0x1c);
      plVar12 = (longlong *)(&stack0xfffffffffffffff0 + lVar4);
      *plVar12 = *plVar12 + -1;
    } while (*plVar12 != 0);
    param_1 = *(uint **)(&stack0xfffffffffffffff8 + lVar4);
    uVar5 = uVar2;
  }
  iVar9 = uVar5 + 1;
  puVar13 = (ulonglong *)((longlong)auStackX_8 + (longlong)(int)uVar5 * 8 + lVar4);
  plVar7 = (longlong *)((longlong)auStackX_8 + (longlong)iVar9 * 8 + lVar4);
  if (iVar9 <= iVar3) {
    uVar11 = (ulonglong)((iVar3 - iVar9) + 1);
    do {
      uVar6 = *puVar13;
      puVar13 = puVar13 + 1;
      *plVar7 = *plVar7 + (uVar6 >> 0x1c);
      plVar7 = plVar7 + 1;
      uVar11 = uVar11 - 1;
    } while (uVar11 != 0);
  }
  puVar8 = (uint *)((longlong)auStackX_8 + (longlong)(int)uVar2 * 8 + lVar4);
  if (0 < (int)(uVar2 + 1)) {
    do {
      uVar5 = *puVar8;
      iVar10 = iVar10 + 1;
      puVar8 = puVar8 + 2;
      *puVar14 = uVar5 & 0xfffffff;
      puVar14 = puVar14 + 1;
    } while (iVar10 < (int)(*param_2 + 1));
  }
  if (iVar10 < (int)uVar1) {
    *(undefined **)((longlong)&puStack_40 + lVar4) = &UNK_18000d440;
    func_0x000180746610(puVar14,0,(ulonglong)(uVar1 - iVar10) << 2);
  }
  *param_1 = *param_2 + 1;
  *(undefined **)((longlong)&puStack_40 + lVar4) = &UNK_18000d44e;
  func_0x00018000db28(param_1);
  *(undefined **)((longlong)&puStack_40 + lVar4) = &UNK_18000d459;
  iVar10 = func_0x00018000dc30(param_1,param_2);
  if (iVar10 != -1) {
    *(undefined **)((longlong)&puStack_40 + lVar4) = &UNK_18000d46c;
    FUN_180012a44(param_1,param_2,param_1);
  }
code_r0x00018000d470:
  *(undefined **)((longlong)&puStack_40 + lVar4) = &UNK_18000d480;
  FUN_180745b60(*(ulonglong *)(&stack0x00001008 + lVar4) ^
                (ulonglong)(&stack0xffffffffffffffc8 + lVar4));
  return;
}

