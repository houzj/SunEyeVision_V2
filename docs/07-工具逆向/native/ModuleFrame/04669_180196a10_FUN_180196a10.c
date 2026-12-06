
longlong FUN_180196a10(longlong param_1,longlong *param_2,longlong param_3,longlong *param_4)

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
    FUN_18019a780(*(longlong *)(param_1 + 8),param_3,"AddMessage",
                  "Field does not match message type.",0);
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,"AddMessage",
                  "Field is singular; the method requires a repeated field.",uVar10);
  }
  if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 10) {
    FUN_18019a870(*(undefined8 *)(param_1 + 8),param_3,"AddMessage",10);
  }
  if (param_4 == (longlong *)0x0) {
    param_4 = *(longlong **)(param_1 + 0x50);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    lVar6 = FUN_1801da240((longlong)*(int *)(param_1 + 0x34) + (longlong)param_2,param_3,param_4);
    return lVar6;
  }
  cVar5 = FUN_180191e60(param_3);
  if (cVar5 == '\0') {
    plVar8 = (longlong *)FUN_180194e30(param_1,param_2,param_3);
  }
  else {
    uVar7 = FUN_180194e30(param_1,param_2,param_3);
    plVar8 = (longlong *)FUN_1801ab400(uVar7);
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
LAB_180196b9d:
    FUN_1801a3ee0(plVar8,*(int *)((longlong)plVar8 + 0xc) + 1);
  }
  else {
    iVar1 = (int)plVar8[1];
    if (iVar1 == *(int *)((longlong)plVar8 + 0xc)) goto LAB_180196b9d;
    iVar2 = *piVar3;
    if (iVar2 == *(int *)((longlong)plVar8 + 0xc)) {
      if ((*plVar8 == 0) &&
         (puVar4 = *(undefined8 **)(piVar3 + (longlong)iVar1 * 2 + 2), puVar4 != (undefined8 *)0x0))
      {
        (**(code **)*puVar4)(puVar4,1);
      }
      goto LAB_180196bb0;
    }
    if (iVar2 <= iVar1) {
      *piVar3 = iVar2 + 1;
      goto LAB_180196bb0;
    }
    *(undefined8 *)(piVar3 + (longlong)iVar2 * 2 + 2) =
         *(undefined8 *)(piVar3 + (longlong)iVar1 * 2 + 2);
  }
  *(int *)plVar8[2] = *(int *)plVar8[2] + 1;
LAB_180196bb0:
  *(longlong *)(plVar8[2] + 8 + (longlong)(int)plVar8[1] * 8) = lVar6;
  *(int *)(plVar8 + 1) = (int)plVar8[1] + 1;
  return lVar6;
}

