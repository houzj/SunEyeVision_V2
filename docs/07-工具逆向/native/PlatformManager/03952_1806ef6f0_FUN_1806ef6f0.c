
undefined8 FUN_1806ef6f0(longlong *param_1,longlong *param_2,uint param_3,undefined8 param_4)

{
  char cVar1;
  int iVar2;
  longlong *plVar3;
  ulonglong uVar4;
  
  if ((int)param_3 < 0) {
    return 0;
  }
  if ((int)param_1[1] - (int)*param_1 < (int)param_3) {
    uVar4 = (ulonglong)(int)param_3;
    if (param_2[2] != 0) {
      param_2[2] = 0;
      plVar3 = param_2;
      if (0xf < (ulonglong)param_2[3]) {
        plVar3 = (longlong *)*param_2;
      }
      *(undefined1 *)plVar3 = 0;
    }
    plVar3 = param_1 + 5;
    if ((int)param_1[6] < (int)param_1[5]) {
      plVar3 = param_1 + 6;
    }
    if (((((int)*plVar3 != 0x7fffffff) &&
         (iVar2 = (((*(int *)((longlong)param_1 + 0x2c) - (int)param_1[3]) + (int)param_1[1]) -
                  (int)*param_1) + (int)*plVar3, 0 < iVar2)) && (0 < (int)param_3)) &&
       ((int)param_3 <= iVar2)) {
      FUN_180583a30(param_2,uVar4);
    }
    iVar2 = (int)param_1[1] - (int)*param_1;
    if (iVar2 < (int)param_3) {
      do {
        if (iVar2 != 0) {
          FUN_180581e20(param_2,*param_1,(longlong)iVar2);
        }
        param_3 = (int)uVar4 - iVar2;
        uVar4 = (ulonglong)param_3;
        *param_1 = *param_1 + (longlong)iVar2;
        cVar1 = FUN_1806f8580(param_1);
        if (cVar1 == '\0') {
          return 0;
        }
        iVar2 = (int)param_1[1] - (int)*param_1;
      } while (iVar2 < (int)param_3);
    }
    FUN_180581e20(param_2,*param_1,(longlong)(int)param_3);
    *param_1 = *param_1 + (longlong)(int)param_3;
    return 1;
  }
  uVar4 = (ulonglong)(int)param_3;
  if ((ulonglong)param_2[2] < uVar4) {
    FUN_180581f70(param_2,uVar4 - param_2[2],0,param_4,0);
  }
  else {
    param_2[2] = uVar4;
    if ((ulonglong)param_2[3] < 0x10) {
      *(undefined1 *)((longlong)param_2 + uVar4) = 0;
    }
    else {
      *(undefined1 *)(*param_2 + uVar4) = 0;
    }
  }
  plVar3 = (longlong *)0x0;
  if ((param_2[2] != 0) && (plVar3 = param_2, 0xf < (ulonglong)param_2[3])) {
    plVar3 = (longlong *)*param_2;
  }
  if (plVar3 != (longlong *)0x0) {
    func_0x000180746604(plVar3,*param_1,uVar4);
    *param_1 = *param_1 + uVar4;
  }
  return 1;
}

