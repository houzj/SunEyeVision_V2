
void FUN_1801e70e0(undefined8 *param_1)

{
  int *piVar1;
  int iVar2;
  int iVar3;
  int *piVar4;
  
  piVar4 = (int *)param_1[1];
  piVar1 = (int *)param_1[2];
  iVar2 = FUN_1801e4bd0(piVar4 + 8);
  if (iVar2 != 0) {
    *piVar1 = iVar2;
    return;
  }
  iVar2 = piVar4[2];
  if (iVar2 == 0) {
    piVar4[1] = piVar4[1] + 1;
    if (piVar4[1] != 0x3fffffff) goto LAB_1801e715c;
    iVar3 = FUN_1801e7b40(piVar4 + 6);
    if (iVar3 == 0) {
      *piVar4 = *piVar4 - piVar4[1];
      iVar3 = FUN_1801e8790(piVar4 + 6);
      if (iVar3 == 0) {
        piVar4[1] = 0;
        goto LAB_1801e715c;
      }
    }
LAB_1801e717b:
    piVar4 = _errno();
    *piVar1 = *piVar4;
  }
  else {
    piVar4[2] = iVar2 + -1;
LAB_1801e715c:
    iVar3 = FUN_1801e51b0(piVar4 + 8);
    if (iVar3 == 0) {
      if ((iVar2 == 1) && (iVar2 = FUN_1801e8790(piVar4 + 6), iVar2 != 0)) goto LAB_1801e717b;
      iVar3 = FUN_1801e4bd0(*param_1);
      if (iVar3 == 0) {
        return;
      }
    }
    *piVar1 = iVar3;
  }
  return;
}

