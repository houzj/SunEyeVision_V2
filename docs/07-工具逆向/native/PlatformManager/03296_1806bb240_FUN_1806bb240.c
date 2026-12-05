
void FUN_1806bb240(longlong *param_1,undefined8 param_2,undefined8 param_3)

{
  int iVar1;
  longlong lVar2;
  int *piVar3;
  longlong lVar4;
  undefined8 uVar5;
  longlong *plVar6;
  longlong *plVar7;
  undefined8 unaff_RDI;
  undefined1 uStackX_8;
  
  plVar6 = (longlong *)(**(code **)(*param_1 + 0x88))(param_1,param_3);
  (**(code **)(*param_1 + 0x90))(param_1,param_3,plVar6);
  plVar7 = (longlong *)FUN_1806fcda0(param_2);
  lVar4 = (**(code **)(*plVar6 + 0x28))(plVar6,plVar6,uStackX_8);
  lVar2 = *plVar7;
  if ((lVar2 == lVar4) && (piVar3 = (int *)plVar7[2], piVar3 != (int *)0x0)) {
    iVar1 = *piVar3;
    if (iVar1 < *(int *)((longlong)plVar7 + 0xc)) {
      if ((int)plVar7[1] < iVar1) {
        *(undefined8 *)(piVar3 + (longlong)iVar1 * 2 + 2) =
             *(undefined8 *)(piVar3 + (longlong)(int)plVar7[1] * 2 + 2);
      }
      *(longlong **)(piVar3 + (longlong)(int)plVar7[1] * 2 + 2) = plVar6;
      *(int *)(plVar7 + 1) = (int)plVar7[1] + 1;
      *(int *)plVar7[2] = *(int *)plVar7[2] + 1;
      return;
    }
  }
  uVar5 = (**(code **)(*plVar6 + 0x20))(plVar6);
  FUN_1806e6270(plVar7,plVar6,uVar5,lVar2,unaff_RDI);
  return;
}

