
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806bd660(int *param_1,int param_2)

{
  int iVar1;
  longlong *plVar2;
  undefined8 *puVar3;
  int *piVar4;
  undefined8 uVar5;
  longlong *plVar6;
  int *piVar7;
  undefined8 *puVar8;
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
    plVar2 = *(longlong **)(param_1 + 2);
    if (plVar2 != (longlong *)0x0) {
      lVar9 = *plVar2;
    }
    iStack_84 = param_1[1] * 2;
    piVar7 = aiStack_80;
    if (param_2 <= iStack_84) {
      piVar7 = &iStack_84;
    }
    piVar4 = (int *)&UNK_1807610b8;
    if (4 < *piVar7) {
      piVar4 = piVar7;
    }
    iVar1 = *piVar4;
    uVar10 = (ulonglong)iVar1;
    if (0x1ffffffffffffffe < uVar10) {
      auStack_88[0] = 0;
      uVar5 = func_0x0001806e5510(auStack_70,3,&UNK_180762b80,0x4f2);
      iStack_84 = 1;
      uVar5 = FUN_1806e5700(uVar5,&UNK_1807c5920);
      uVar5 = FUN_1806e5700(uVar5,&UNK_1807c59a0);
      func_0x0001806e5630(auStack_88,uVar5);
      FUN_1806e55d0(auStack_70);
    }
    if (lVar9 == 0) {
      plVar6 = (longlong *)func_0x000180745af4(uVar10 * 8 + 8);
    }
    else {
      plVar6 = (longlong *)FUN_180579270(lVar9,uVar10 * 8 + 8);
    }
    *(longlong **)(param_1 + 2) = plVar6;
    *plVar6 = lVar9;
    param_1[1] = iVar1;
    puVar3 = *(undefined8 **)(param_1 + 2);
    puVar8 = puVar3 + uVar10 + 1;
    while (puVar3 = puVar3 + 1, puVar3 < puVar8) {
      if (puVar3 != (undefined8 *)0x0) {
        *puVar3 = 0;
      }
    }
    if (0 < *param_1) {
      memmove(*(longlong *)(param_1 + 2) + 8,plVar2 + 1,(longlong)*param_1 << 3);
    }
    if ((plVar2 != (longlong *)0x0) && (*plVar2 == 0)) {
      func_0x000180745ca0(plVar2);
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_a8);
  return;
}

