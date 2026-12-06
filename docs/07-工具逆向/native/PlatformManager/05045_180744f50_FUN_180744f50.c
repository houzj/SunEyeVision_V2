
undefined8 FUN_180744f50(longlong *param_1)

{
  int *piVar1;
  int iVar2;
  
  piVar1 = (int *)*param_1;
  if (piVar1 == (int *)0x0) {
    iVar2 = 0x16;
  }
  else {
    iVar2 = FUN_180742200(piVar1 + 2);
    if (iVar2 == 0) {
      if (*param_1 != 0) {
        *piVar1 = *piVar1 + -1;
        iVar2 = *piVar1;
        FUN_1807427e0(piVar1 + 2);
        if (iVar2 < 0) {
          WaitForSingleObject(*(undefined8 *)(piVar1 + 4),0xffffffff);
        }
        return 0;
      }
      FUN_1807427e0(piVar1 + 2);
      piVar1 = (int *)_errno();
      iVar2 = 0x16;
      goto code_r0x000180744f78;
    }
  }
  piVar1 = (int *)_errno();
code_r0x000180744f78:
  *piVar1 = iVar2;
  return 0xffffffff;
}

