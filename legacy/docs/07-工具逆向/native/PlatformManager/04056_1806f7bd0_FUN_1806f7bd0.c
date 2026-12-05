
undefined8 FUN_1806f7bd0(longlong *param_1,undefined8 *param_2,uint param_3)

{
  char cVar1;
  int iVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  ulonglong uVar5;
  
  uVar5 = (ulonglong)(int)param_3;
  if (param_2[2] != 0) {
    param_2[2] = 0;
    puVar3 = param_2;
    if (0xf < (ulonglong)param_2[3]) {
      puVar3 = (undefined8 *)*param_2;
    }
    *(undefined1 *)puVar3 = 0;
  }
  plVar4 = param_1 + 5;
  if ((int)param_1[6] < (int)param_1[5]) {
    plVar4 = param_1 + 6;
  }
  if (((((int)*plVar4 != 0x7fffffff) &&
       (iVar2 = (((*(int *)((longlong)param_1 + 0x2c) - (int)param_1[3]) + (int)param_1[1]) -
                (int)*param_1) + (int)*plVar4, 0 < iVar2)) && (0 < (int)param_3)) &&
     ((int)param_3 <= iVar2)) {
    FUN_180583a30(param_2,uVar5);
  }
  iVar2 = (int)param_1[1] - (int)*param_1;
  if (iVar2 < (int)param_3) {
    do {
      if (iVar2 != 0) {
        FUN_180581e20(param_2,*param_1,(longlong)iVar2);
      }
      param_3 = (int)uVar5 - iVar2;
      uVar5 = (ulonglong)param_3;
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

