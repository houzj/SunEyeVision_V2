
undefined8 FUN_1801e7b40(longlong *param_1)

{
  int *piVar1;
  int iVar2;
  
  piVar1 = (int *)*param_1;
  if (piVar1 == (int *)0x0) {
    iVar2 = 0x16;
  }
  else {
    iVar2 = FUN_1801e4bd0(piVar1 + 2);
    if (iVar2 == 0) {
      if (*param_1 != 0) {
        *piVar1 = *piVar1 + -1;
        iVar2 = *piVar1;
        FUN_1801e51b0(piVar1 + 2);
        if (iVar2 < 0) {
          WaitForSingleObject(*(HANDLE *)(piVar1 + 4),0xffffffff);
        }
        return 0;
      }
      FUN_1801e51b0(piVar1 + 2);
      piVar1 = _errno();
      iVar2 = 0x16;
      goto LAB_1801e7b68;
    }
  }
  piVar1 = _errno();
LAB_1801e7b68:
  *piVar1 = iVar2;
  return 0xffffffff;
}

