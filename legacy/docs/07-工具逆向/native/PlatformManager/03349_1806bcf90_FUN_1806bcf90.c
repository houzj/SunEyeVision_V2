
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806bcf90(int *param_1,int param_2)

{
  longlong lVar1;
  int iVar2;
  longlong *plVar3;
  int *piVar4;
  undefined8 uVar5;
  longlong *plVar6;
  undefined4 *puVar7;
  int *piVar8;
  longlong lVar9;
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
    plVar3 = *(longlong **)(param_1 + 2);
    lVar9 = 0;
    if (plVar3 != (longlong *)0x0) {
      lVar9 = *plVar3;
    }
    iStack_84 = param_1[1] * 2;
    piVar8 = aiStack_80;
    if (param_2 <= iStack_84) {
      piVar8 = &iStack_84;
    }
    piVar4 = (int *)&UNK_1807610b8;
    if (4 < *piVar8) {
      piVar4 = piVar8;
    }
    iVar2 = *piVar4;
    if (0x3ffffffffffffffd < (ulonglong)(longlong)iVar2) {
      auStack_88[0] = 0;
      uVar5 = func_0x0001806e5510(auStack_70,3,&UNK_180762b80,0x4f2);
      iStack_84 = 1;
      uVar5 = FUN_1806e5700(uVar5,&UNK_1807c5920);
      uVar5 = FUN_1806e5700(uVar5,&UNK_1807c59a0);
      func_0x0001806e5630(auStack_88,uVar5);
      FUN_1806e55d0(auStack_70);
    }
    lVar1 = (longlong)iVar2 * 4 + 8;
    if (lVar9 == 0) {
      plVar6 = (longlong *)func_0x000180745af4(lVar1);
    }
    else {
      plVar6 = (longlong *)FUN_180579270(lVar9,lVar1);
    }
    *(longlong **)(param_1 + 2) = plVar6;
    *plVar6 = lVar9;
    param_1[1] = iVar2;
    lVar9 = *(longlong *)(param_1 + 2);
    for (puVar7 = (undefined4 *)(lVar9 + 8); puVar7 < (undefined4 *)(lVar1 + lVar9);
        puVar7 = puVar7 + 1) {
      if (puVar7 != (undefined4 *)0x0) {
        *puVar7 = 0;
      }
    }
    if (0 < *param_1) {
      func_0x000180746604(*(longlong *)(param_1 + 2) + 8,plVar3 + 1,(longlong)*param_1 << 2);
    }
    if ((plVar3 != (longlong *)0x0) && (*plVar3 == 0)) {
      func_0x000180745ca0(plVar3);
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_a8);
  return;
}

