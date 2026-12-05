
undefined8 FUN_1801e85a0(undefined8 *param_1)

{
  int iVar1;
  BOOL BVar2;
  int *piVar3;
  
  if ((param_1 != (undefined8 *)0x0) && (piVar3 = (int *)*param_1, piVar3 != (int *)0x0)) {
    iVar1 = FUN_1801e4bd0(piVar3 + 2);
    if (iVar1 != 0) goto LAB_1801e8604;
    if (*piVar3 < 0) {
      FUN_1801e51b0(piVar3 + 2);
      iVar1 = 0x10;
      goto LAB_1801e8604;
    }
    BVar2 = CloseHandle(*(HANDLE *)(piVar3 + 4));
    if (BVar2 != 0) {
      *param_1 = 0;
      *piVar3 = 0x7fffffff;
      FUN_1801e51b0(piVar3 + 2);
      do {
        Sleep(0);
        iVar1 = FUN_1801e48f0();
      } while (iVar1 == 0x10);
      free(piVar3);
      return 0;
    }
    FUN_1801e51b0();
  }
  iVar1 = 0x16;
LAB_1801e8604:
  piVar3 = _errno();
  *piVar3 = iVar1;
  return 0xffffffff;
}

