
undefined8 FUN_1801e8840(longlong *param_1,int param_2)

{
  int iVar1;
  BOOL BVar2;
  int *piVar3;
  int iVar4;
  int iVar5;
  
  piVar3 = (int *)*param_1;
  if ((piVar3 == (int *)0x0) || (param_2 < 1)) {
    iVar1 = 0x16;
  }
  else {
    iVar1 = FUN_1801e4bd0(piVar3 + 2);
    if (iVar1 == 0) {
      if (*param_1 == 0) {
        FUN_1801e51b0(piVar3 + 2);
        return 0xffffffff;
      }
      iVar5 = *piVar3;
      if (0x7fffffff - param_2 < iVar5) {
        iVar1 = 0x22;
      }
      else {
        iVar4 = -iVar5;
        *piVar3 = iVar5 + param_2;
        if (0 < iVar4) {
          iVar5 = param_2;
          if (iVar4 <= param_2) {
            iVar5 = iVar4;
          }
          BVar2 = ReleaseSemaphore(*(HANDLE *)(piVar3 + 4),iVar5,(LPLONG)0x0);
          if (BVar2 == 0) {
            *piVar3 = *piVar3 - param_2;
            iVar1 = 0x16;
          }
        }
      }
      FUN_1801e51b0(piVar3 + 2);
      if (iVar1 == 0) {
        return 0;
      }
    }
  }
  piVar3 = _errno();
  *piVar3 = iVar1;
  return 0xffffffff;
}

