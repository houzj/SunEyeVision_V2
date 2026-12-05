
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806bd2f0(int *param_1,int param_2)

{
  undefined8 *puVar1;
  int iVar2;
  longlong *plVar3;
  undefined8 *puVar4;
  int *piVar5;
  undefined8 uVar6;
  longlong *plVar7;
  int *piVar8;
  longlong lVar9;
  ulonglong uVar10;
  undefined1 auStack_a8 [32];
  undefined1 auStack_88 [4];
  int iStack_84;
  int aiStack_80 [2];
  undefined8 uStack_78;
  undefined1 auStack_70 [56];
  ulonglong uStack_38;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  aiStack_80[0] = param_2;
  lVar9 = 0;
  iStack_84 = 0;
  if (param_1[1] < param_2) {
    plVar3 = *(longlong **)(param_1 + 2);
    if (plVar3 != (longlong *)0x0) {
      lVar9 = *plVar3;
    }
    iStack_84 = param_1[1] * 2;
    piVar8 = aiStack_80;
    if (param_2 <= iStack_84) {
      piVar8 = &iStack_84;
    }
    piVar5 = (int *)&UNK_1807610b8;
    if (4 < *piVar8) {
      piVar5 = piVar8;
    }
    iVar2 = *piVar5;
    uVar10 = (ulonglong)iVar2;
    if (0x1ffffffffffffffe < uVar10) {
      auStack_88[0] = 0;
      uVar6 = func_0x0001806e5510(auStack_70,3,&UNK_180762b80,0x4f2);
      iStack_84 = 1;
      uVar6 = FUN_1806e5700(uVar6,&UNK_1807c5920);
      uVar6 = FUN_1806e5700(uVar6,&UNK_1807c59a0);
      func_0x0001806e5630(auStack_88,uVar6);
      FUN_1806e55d0(auStack_70);
    }
    if (lVar9 == 0) {
      plVar7 = (longlong *)func_0x000180745af4(uVar10 * 8 + 8);
    }
    else {
      plVar7 = (longlong *)FUN_180579270(lVar9,uVar10 * 8 + 8);
    }
    *(longlong **)(param_1 + 2) = plVar7;
    *plVar7 = lVar9;
    param_1[1] = iVar2;
    puVar4 = *(undefined8 **)(param_1 + 2);
    puVar1 = puVar4 + uVar10 + 1;
    while (puVar4 = puVar4 + 1, puVar4 < puVar1) {
      if (puVar4 != (undefined8 *)0x0) {
        *puVar4 = 0;
      }
    }
    if (0 < *param_1) {
      func_0x000180746604(*(longlong *)(param_1 + 2) + 8,plVar3 + 1,(longlong)*param_1 << 3);
    }
    if ((plVar3 != (longlong *)0x0) && (*plVar3 == 0)) {
      func_0x000180745ca0(plVar3);
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_a8);
  return;
}

