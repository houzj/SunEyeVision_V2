
void FUN_1806e7980(longlong param_1,longlong param_2,longlong param_3,undefined8 param_4)

{
  int iVar1;
  longlong lVar2;
  int *piVar3;
  char cVar4;
  longlong lVar5;
  undefined8 uVar6;
  longlong *plVar7;
  undefined8 unaff_RDI;
  undefined1 uStackY_38;
  
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_1806ebf50(*(longlong *)(param_1 + 8),param_3,&UNK_180768f00,&UNK_180768940);
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768f00,&UNK_1807689c8);
  }
  if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 10) {
    FUN_1806ec040(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768f00,10);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    FUN_18072bea0(*(int *)(param_1 + 0x34) + param_2,param_3,param_4);
    return;
  }
  cVar4 = func_0x0001806e3890(param_3);
  if (cVar4 == '\0') {
    plVar7 = (longlong *)func_0x0001806e6830(param_1,param_2,param_3);
  }
  else {
    uVar6 = func_0x0001806e6830(param_1,param_2,param_3);
    plVar7 = (longlong *)FUN_1806fcda0(uVar6);
  }
  lVar5 = func_0x0001806bb920(param_4,param_4,uStackY_38);
  lVar2 = *plVar7;
  if ((lVar2 == lVar5) && (piVar3 = (int *)plVar7[2], piVar3 != (int *)0x0)) {
    iVar1 = *piVar3;
    if (iVar1 < *(int *)((longlong)plVar7 + 0xc)) {
      if ((int)plVar7[1] < iVar1) {
        *(undefined8 *)(piVar3 + (longlong)iVar1 * 2 + 2) =
             *(undefined8 *)(piVar3 + (longlong)(int)plVar7[1] * 2 + 2);
      }
      *(undefined8 *)(piVar3 + (longlong)(int)plVar7[1] * 2 + 2) = param_4;
      *(int *)(plVar7 + 1) = (int)plVar7[1] + 1;
      *(int *)plVar7[2] = *(int *)plVar7[2] + 1;
      return;
    }
  }
  uVar6 = func_0x0001806bb880(param_4);
  FUN_1806e6270(plVar7,param_4,uVar6,lVar2,unaff_RDI);
  return;
}

