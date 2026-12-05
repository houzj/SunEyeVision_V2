
void FUN_1806bb1d0(longlong *param_1,longlong *param_2,undefined8 param_3)

{
  int iVar1;
  longlong lVar2;
  int *piVar3;
  longlong lVar4;
  undefined8 uVar5;
  longlong *plVar6;
  undefined8 unaff_RDI;
  undefined1 uStackX_8;
  
  plVar6 = (longlong *)(**(code **)(*param_1 + 0x88))(param_1,param_3);
  (**(code **)(*param_1 + 0x90))(param_1,param_3,plVar6);
  lVar4 = (**(code **)(*plVar6 + 0x28))(plVar6,plVar6,uStackX_8);
  lVar2 = *param_2;
  if ((lVar2 == lVar4) && (piVar3 = (int *)param_2[2], piVar3 != (int *)0x0)) {
    iVar1 = *piVar3;
    if (iVar1 < *(int *)((longlong)param_2 + 0xc)) {
      if ((int)param_2[1] < iVar1) {
        *(undefined8 *)(piVar3 + (longlong)iVar1 * 2 + 2) =
             *(undefined8 *)(piVar3 + (longlong)(int)param_2[1] * 2 + 2);
      }
      *(longlong **)(piVar3 + (longlong)(int)param_2[1] * 2 + 2) = plVar6;
      *(int *)(param_2 + 1) = (int)param_2[1] + 1;
      *(int *)param_2[2] = *(int *)param_2[2] + 1;
      return;
    }
  }
  uVar5 = (**(code **)(*plVar6 + 0x20))(plVar6);
  FUN_1806e6270(param_2,plVar6,uVar5,lVar2,unaff_RDI);
  return;
}

