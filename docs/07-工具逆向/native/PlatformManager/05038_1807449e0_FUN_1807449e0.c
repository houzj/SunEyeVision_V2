
undefined4 FUN_1807449e0(void)

{
  int iVar1;
  int *piVar2;
  int *piVar3;
  int *piVar4;
  
  if (iRam0000000180878b40 != 0) {
    return 1;
  }
  piVar4 = (int *)0x0;
  iRam0000000180878b40 = 1;
  piVar2 = (int *)calloc(1,0x20);
  if (piVar2 == (int *)0x0) {
    piRam0000000180878b48 = (int *)0x0;
    piVar2 = piRam0000000180878b50;
  }
  else {
    iVar1 = TlsAlloc();
    *piVar2 = iVar1;
    if (iVar1 == -1) {
      piVar4 = (int *)0xb;
      free(piVar2);
      piVar2 = (int *)0x0;
    }
    piRam0000000180878b48 = piVar2;
    piVar2 = piRam0000000180878b50;
    if (((int)piVar4 == 0) &&
       (piVar3 = (int *)calloc(1,0x20), piVar2 = piVar4, piVar3 != (int *)0x0)) {
      iVar1 = TlsAlloc();
      *piVar3 = iVar1;
      if (iVar1 == -1) {
        piVar4 = (int *)0xb;
        free(piVar3);
        piVar3 = (int *)0x0;
      }
      piVar2 = piVar3;
      if ((int)piVar4 == 0) {
        piRam0000000180878b50 = piVar3;
        return iRam0000000180878b40;
      }
    }
  }
  piRam0000000180878b50 = piVar2;
  FUN_180744ac0();
  return iRam0000000180878b40;
}

