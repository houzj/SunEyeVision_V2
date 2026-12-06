
int FUN_180085400(longlong param_1,int param_2,int param_3,undefined8 param_4,int param_5)

{
  int iVar1;
  longlong lVar2;
  longlong lVar3;
  int iVar4;
  int iVar5;
  
  iVar4 = 0;
  if (0 < param_2) {
    do {
      if (*(int *)(iVar4 + param_1) == param_3) break;
      iVar4 = iVar4 + 8 + *(int *)((longlong)iVar4 + 4 + param_1);
    } while (iVar4 < param_2);
    if (iVar4 < param_2) {
      lVar3 = (longlong)param_5;
      lVar2 = (longlong)iVar4;
      iVar1 = *(int *)(lVar2 + 4 + param_1);
      *(int *)(lVar2 + 4 + param_1) = param_5;
      iVar5 = param_2 - iVar1;
      func_0x000180745b80(lVar3 + lVar2 + 8 + param_1,iVar1 + lVar2 + 8 + param_1,
                          (longlong)((iVar5 - iVar4) + -8));
      func_0x000180746604(lVar2 + 8 + param_1,param_4,lVar3);
      if (param_5 < iVar1) {
        func_0x000180746610(((longlong)param_2 - (longlong)iVar1) + lVar3 + param_1,0,
                            (longlong)(iVar1 - param_5));
      }
      goto code_r0x0001800854e6;
    }
  }
  lVar2 = (longlong)iVar4;
  *(int *)(lVar2 + param_1) = param_3;
  *(int *)(lVar2 + 4 + param_1) = param_5;
  func_0x000180746604(lVar2 + 8 + param_1,param_4,(longlong)param_5);
  iVar5 = param_2 + 8;
code_r0x0001800854e6:
  return iVar5 + param_5;
}

