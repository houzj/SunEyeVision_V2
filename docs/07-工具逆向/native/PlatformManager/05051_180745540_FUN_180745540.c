
undefined8 FUN_180745540(undefined8 *param_1)

{
  int iVar1;
  int *piVar2;
  
  if ((param_1 != (undefined8 *)0x0) && (piVar2 = (int *)*param_1, piVar2 != (int *)0x0)) {
    iVar1 = FUN_180742200(piVar2 + 2);
    if (iVar1 != 0) goto code_r0x0001807455a4;
    if (*piVar2 < 0) {
      FUN_1807427e0(piVar2 + 2);
      iVar1 = 0x10;
      goto code_r0x0001807455a4;
    }
    iVar1 = CloseHandle(*(undefined8 *)(piVar2 + 4));
    if (iVar1 != 0) {
      *param_1 = 0;
      *piVar2 = 0x7fffffff;
      FUN_1807427e0(piVar2 + 2);
      do {
        Sleep(0);
        iVar1 = FUN_180741f20();
      } while (iVar1 == 0x10);
      free(piVar2);
      return 0;
    }
    FUN_1807427e0();
  }
  iVar1 = 0x16;
code_r0x0001807455a4:
  piVar2 = (int *)_errno();
  *piVar2 = iVar1;
  return 0xffffffff;
}

