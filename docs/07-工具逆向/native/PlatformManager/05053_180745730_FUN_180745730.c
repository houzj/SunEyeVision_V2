
undefined8 FUN_180745730(longlong *param_1)

{
  int iVar1;
  int *piVar2;
  int iVar3;
  
  piVar2 = (int *)*param_1;
  if (piVar2 == (int *)0x0) {
    iVar3 = 0x16;
  }
  else {
    iVar3 = FUN_180742200(piVar2 + 2);
    if (iVar3 == 0) {
      if (*param_1 == 0) {
        FUN_1807427e0(piVar2 + 2);
        return 0xffffffff;
      }
      if (*piVar2 < 0x7fffffff) {
        iVar1 = *piVar2 + 1;
        *piVar2 = iVar1;
        if ((iVar1 < 1) && (iVar1 = ReleaseSemaphore(*(undefined8 *)(piVar2 + 4),1), iVar1 == 0)) {
          *piVar2 = *piVar2 + -1;
          iVar3 = 0x16;
        }
      }
      else {
        iVar3 = 0x22;
      }
      FUN_1807427e0(piVar2 + 2);
      if (iVar3 == 0) {
        return 0;
      }
    }
  }
  piVar2 = (int *)_errno();
  *piVar2 = iVar3;
  return 0xffffffff;
}

