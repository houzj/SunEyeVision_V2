
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f55c0(longlong *param_1,int param_2)

{
  int iVar1;
  int *piVar2;
  longlong lVar3;
  int *piVar4;
  undefined8 uVar5;
  longlong lVar6;
  int *piVar7;
  ulonglong uVar8;
  undefined1 auStack_a8 [32];
  undefined1 auStack_88 [4];
  int iStack_84;
  int aiStack_80 [2];
  undefined8 uStack_78;
  undefined1 auStack_70 [56];
  ulonglong uStack_38;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  iStack_84 = 0;
  aiStack_80[0] = (int)param_1[1] + param_2;
  if (*(int *)((longlong)param_1 + 0xc) < aiStack_80[0]) {
    piVar2 = (int *)param_1[2];
    lVar3 = *param_1;
    iStack_84 = *(int *)((longlong)param_1 + 0xc) * 2;
    piVar7 = aiStack_80;
    if (aiStack_80[0] <= iStack_84) {
      piVar7 = &iStack_84;
    }
    piVar4 = (int *)&UNK_1807699cc;
    if (4 < *piVar7) {
      piVar4 = piVar7;
    }
    iVar1 = *piVar4;
    uVar8 = (ulonglong)iVar1;
    if (0x1ffffffffffffffe < uVar8) {
      auStack_88[0] = 0;
      uVar5 = func_0x0001806e5510(auStack_70,3,&UNK_180769a00,0x3b);
      iStack_84 = 1;
      uVar5 = FUN_1806e5700(uVar5,&UNK_180769a50);
      uVar5 = FUN_1806e5700(uVar5,&UNK_1807c59a0);
      func_0x0001806e5630(auStack_88,uVar5);
      FUN_1806e55d0(auStack_70);
    }
    if (lVar3 == 0) {
      lVar6 = func_0x000180745af4(uVar8 * 8 + 8);
    }
    else {
      lVar6 = FUN_180579270(lVar3,uVar8 * 8 + 8);
    }
    param_1[2] = lVar6;
    *(int *)((longlong)param_1 + 0xc) = iVar1;
    if ((piVar2 == (int *)0x0) || (*piVar2 < 1)) {
      *(undefined4 *)param_1[2] = 0;
    }
    else {
      func_0x000180746604(param_1[2] + 8,piVar2 + 2,(longlong)*piVar2 << 3);
      *(int *)param_1[2] = *piVar2;
    }
    if (lVar3 == 0) {
      func_0x000180745ca0(piVar2);
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_a8);
  return;
}

