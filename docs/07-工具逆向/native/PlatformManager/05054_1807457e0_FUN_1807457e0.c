
undefined8 FUN_1807457e0(longlong *param_1,int param_2)

{
  int iVar1;
  int iVar2;
  int *piVar3;
  int iVar4;
  
  piVar3 = (int *)*param_1;
  if ((piVar3 == (int *)0x0) || (param_2 < 1)) {
    iVar1 = 0x16;
  }
  else {
    iVar1 = FUN_180742200(piVar3 + 2);
    if (iVar1 == 0) {
      if (*param_1 == 0) {
        FUN_1807427e0(piVar3 + 2);
        return 0xffffffff;
      }
      iVar2 = *piVar3;
      if (0x7fffffff - param_2 < iVar2) {
        iVar1 = 0x22;
      }
      else {
        iVar4 = -iVar2;
        *piVar3 = iVar2 + param_2;
        if (0 < iVar4) {
          iVar2 = param_2;
          if (iVar4 <= param_2) {
            iVar2 = iVar4;
          }
          iVar2 = ReleaseSemaphore(*(undefined8 *)(piVar3 + 4),iVar2,0);
          if (iVar2 == 0) {
            *piVar3 = *piVar3 - param_2;
            iVar1 = 0x16;
          }
        }
      }
      FUN_1807427e0(piVar3 + 2);
      if (iVar1 == 0) {
        return 0;
      }
    }
  }
  piVar3 = (int *)_errno();
  *piVar3 = iVar1;
  return 0xffffffff;
}

