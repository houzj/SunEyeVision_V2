
longlong FUN_1806e81e0(longlong param_1,longlong *param_2,longlong param_3,longlong *param_4)

{
  int iVar1;
  int iVar2;
  int *piVar3;
  undefined8 *puVar4;
  char cVar5;
  longlong lVar6;
  undefined8 uVar7;
  longlong *plVar8;
  longlong *plVar9;
  undefined4 uVar10;
  
  uVar10 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_1806ebf50(*(longlong *)(param_1 + 8),param_3,&UNK_180768ef0,&UNK_180768940,0);
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768ef0,&UNK_1807689c8,uVar10);
  }
  if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 10) {
    FUN_1806ec040(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768ef0,10);
  }
  if (param_4 == (longlong *)0x0) {
    param_4 = *(longlong **)(param_1 + 0x50);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    lVar6 = FUN_18072bf00((longlong)*(int *)(param_1 + 0x34) + (longlong)param_2,param_3,param_4);
    return lVar6;
  }
  cVar5 = func_0x0001806e3890(param_3);
  if (cVar5 == '\0') {
    plVar8 = (longlong *)func_0x0001806e6830(param_1,param_2,param_3);
  }
  else {
    uVar7 = func_0x0001806e6830(param_1,param_2,param_3);
    plVar8 = (longlong *)FUN_1806fcda0(uVar7);
  }
  piVar3 = (int *)plVar8[2];
  if (piVar3 != (int *)0x0) {
    iVar1 = (int)plVar8[1];
    if (iVar1 < *piVar3) {
      lVar6 = *(longlong *)(piVar3 + (longlong)iVar1 * 2 + 2);
      *(int *)(plVar8 + 1) = iVar1 + 1;
      if (lVar6 != 0) {
        return lVar6;
      }
    }
  }
  if ((int)plVar8[1] == 0) {
    plVar9 = (longlong *)(**(code **)(*param_4 + 8))(param_4,*(undefined8 *)(param_3 + 0x68));
  }
  else {
    plVar9 = *(longlong **)(piVar3 + 2);
  }
  lVar6 = *plVar9;
  uVar7 = (**(code **)(*param_2 + 0x20))(param_2);
  lVar6 = (**(code **)(lVar6 + 0x10))(plVar9,uVar7);
  piVar3 = (int *)plVar8[2];
  if (piVar3 == (int *)0x0) {
code_r0x0001806e836d:
    func_0x0001806f5760(plVar8,*(int *)((longlong)plVar8 + 0xc) + 1);
  }
  else {
    iVar1 = (int)plVar8[1];
    if (iVar1 == *(int *)((longlong)plVar8 + 0xc)) goto code_r0x0001806e836d;
    iVar2 = *piVar3;
    if (iVar2 == *(int *)((longlong)plVar8 + 0xc)) {
      if ((*plVar8 == 0) &&
         (puVar4 = *(undefined8 **)(piVar3 + (longlong)iVar1 * 2 + 2), puVar4 != (undefined8 *)0x0))
      {
        (**(code **)*puVar4)(puVar4,1);
      }
      goto code_r0x0001806e8380;
    }
    if (iVar2 <= iVar1) {
      *piVar3 = iVar2 + 1;
      goto code_r0x0001806e8380;
    }
    *(undefined8 *)(piVar3 + (longlong)iVar2 * 2 + 2) =
         *(undefined8 *)(piVar3 + (longlong)iVar1 * 2 + 2);
  }
  *(int *)plVar8[2] = *(int *)plVar8[2] + 1;
code_r0x0001806e8380:
  *(longlong *)(plVar8[2] + 8 + (longlong)(int)plVar8[1] * 8) = lVar6;
  *(int *)(plVar8 + 1) = (int)plVar8[1] + 1;
  return lVar6;
}

