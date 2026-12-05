
undefined8 FUN_1801e8790(longlong *param_1)

{
  int iVar1;
  BOOL BVar2;
  int *piVar3;
  int iVar4;
  
  piVar3 = (int *)*param_1;
  if (piVar3 == (int *)0x0) {
    iVar4 = 0x16;
  }
  else {
    iVar4 = FUN_1801e4bd0(piVar3 + 2);
    if (iVar4 == 0) {
      if (*param_1 == 0) {
        FUN_1801e51b0(piVar3 + 2);
        return 0xffffffff;
      }
      if (*piVar3 < 0x7fffffff) {
        iVar1 = *piVar3 + 1;
        *piVar3 = iVar1;
        if ((iVar1 < 1) &&
           (BVar2 = ReleaseSemaphore(*(HANDLE *)(piVar3 + 4),1,(LPLONG)0x0), BVar2 == 0)) {
          *piVar3 = *piVar3 + -1;
          iVar4 = 0x16;
        }
      }
      else {
        iVar4 = 0x22;
      }
      FUN_1801e51b0(piVar3 + 2);
      if (iVar4 == 0) {
        return 0;
      }
    }
  }
  piVar3 = _errno();
  *piVar3 = iVar4;
  return 0xffffffff;
}

