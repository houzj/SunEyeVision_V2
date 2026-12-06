
undefined8 FUN_180104250(longlong *param_1,undefined8 *param_2)

{
  longlong lVar1;
  longlong lVar2;
  int iVar3;
  longlong *plVar4;
  longlong lVar5;
  char *pcVar6;
  char *pcVar7;
  
  plVar4 = (longlong *)(**(code **)*param_2)(param_2);
  if (plVar4 != (longlong *)0x0) {
    lVar5 = (**(code **)(*param_1 + 0x30))(param_1);
    pcVar6 = (char *)0x0;
    pcVar7 = pcVar6;
    if (lVar5 == 0) {
      pcVar7 = (char *)FUN_1801022b0(param_1 + 3);
    }
    lVar5 = (**(code **)(*plVar4 + 0x30))(plVar4);
    if (lVar5 == 0) {
      pcVar6 = (char *)FUN_1801022b0(plVar4 + 3);
    }
    if ((pcVar6 == pcVar7) || (iVar3 = strncmp(pcVar6,pcVar7,0x7fffffff), iVar3 == 0)) {
      lVar5 = param_1[0xe];
      for (lVar1 = plVar4[0xe]; (lVar2 = lVar1, lVar5 != 0 && (lVar2 = lVar5, lVar1 != 0));
          lVar1 = *(longlong *)(lVar1 + 0x40)) {
        pcVar7 = (char *)FUN_1801022b0(lVar1 + 0x20);
        pcVar6 = (char *)FUN_1801022b0(lVar5 + 0x20);
        if ((pcVar6 != pcVar7) && (iVar3 = strncmp(pcVar6,pcVar7,0x7fffffff), iVar3 != 0)) {
          return 0;
        }
        lVar5 = *(longlong *)(lVar5 + 0x40);
      }
      if (lVar2 == 0) {
        return 1;
      }
    }
  }
  return 0;
}

