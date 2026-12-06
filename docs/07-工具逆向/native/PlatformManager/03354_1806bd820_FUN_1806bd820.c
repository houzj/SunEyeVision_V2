
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806bd820(int *param_1,int param_2)

{
  int iVar1;
  longlong *plVar2;
  int *piVar3;
  undefined8 uVar4;
  longlong *plVar5;
  undefined1 *puVar6;
  int *piVar7;
  longlong lVar8;
  ulonglong uVar9;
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
  iStack_84 = 0;
  if (param_1[1] < param_2) {
    plVar2 = *(longlong **)(param_1 + 2);
    lVar8 = 0;
    if (plVar2 != (longlong *)0x0) {
      lVar8 = *plVar2;
    }
    iStack_84 = param_1[1] * 2;
    piVar7 = aiStack_80;
    if (param_2 <= iStack_84) {
      piVar7 = &iStack_84;
    }
    piVar3 = (int *)&UNK_1807610b8;
    if (4 < *piVar7) {
      piVar3 = piVar7;
    }
    iVar1 = *piVar3;
    uVar9 = (ulonglong)iVar1;
    if (0xfffffffffffffff7 < uVar9) {
      auStack_88[0] = 0;
      uVar4 = func_0x0001806e5510(auStack_70,3,&UNK_180762b80,0x4f2);
      iStack_84 = 1;
      uVar4 = FUN_1806e5700(uVar4,&UNK_1807c5920);
      uVar4 = FUN_1806e5700(uVar4,&UNK_1807c59a0);
      func_0x0001806e5630(auStack_88,uVar4);
      FUN_1806e55d0(auStack_70);
    }
    if (lVar8 == 0) {
      plVar5 = (longlong *)func_0x000180745af4(uVar9 + 8);
    }
    else {
      plVar5 = (longlong *)FUN_180579270(lVar8,uVar9 + 8);
    }
    *(longlong **)(param_1 + 2) = plVar5;
    *plVar5 = lVar8;
    param_1[1] = iVar1;
    lVar8 = *(longlong *)(param_1 + 2);
    for (puVar6 = (undefined1 *)(lVar8 + 8); puVar6 < (undefined1 *)(lVar8 + 8 + uVar9);
        puVar6 = puVar6 + 1) {
      if (puVar6 != (undefined1 *)0x0) {
        *puVar6 = 0;
      }
    }
    if (0 < *param_1) {
      func_0x000180746604(*(longlong *)(param_1 + 2) + 8,plVar2 + 1,(longlong)*param_1);
    }
    if ((plVar2 != (longlong *)0x0) && (*plVar2 == 0)) {
      func_0x000180745ca0(plVar2);
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_a8);
  return;
}

