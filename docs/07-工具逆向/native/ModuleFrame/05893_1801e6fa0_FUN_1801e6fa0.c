
ulonglong FUN_1801e6fa0(undefined8 *param_1,int param_2)

{
  int *piVar1;
  int iVar2;
  int *piVar3;
  uint uVar4;
  int iVar5;
  ulonglong uVar6;
  uint *puVar7;
  int iVar8;
  
  if ((param_1 == (undefined8 *)0x0) || (piVar3 = (int *)*param_1, piVar3 == (int *)0x0)) {
    return 0x16;
  }
  if (piVar3 == (int *)0xffffffffffffffff) {
    return 0;
  }
  piVar1 = piVar3 + 8;
  uVar6 = FUN_1801e4bd0(piVar1);
  if ((int)uVar6 != 0) {
    return uVar6;
  }
  iVar5 = piVar3[2];
  if (iVar5 == 0) {
    if (*piVar3 <= piVar3[1]) goto LAB_1801e70af;
    iVar5 = FUN_1801e7b40(piVar3 + 6);
    if (iVar5 != 0) {
      puVar7 = (uint *)_errno();
      uVar4 = *puVar7;
      FUN_1801e51b0(piVar1);
      return (ulonglong)uVar4;
    }
    if (piVar3[1] != 0) {
      *piVar3 = *piVar3 - piVar3[1];
      piVar3[1] = 0;
    }
    if (param_2 == 0) {
      *piVar3 = *piVar3 + -1;
      iVar8 = 1;
    }
    else {
      iVar8 = *piVar3;
      *piVar3 = 0;
    }
    piVar3[2] = iVar8;
  }
  else {
    iVar2 = *piVar3;
    if (iVar2 == 0) {
LAB_1801e70af:
      uVar6 = FUN_1801e51b0(piVar1);
      return uVar6;
    }
    if (param_2 == 0) {
      iVar8 = 1;
      piVar3[2] = iVar5 + 1;
      *piVar3 = iVar2 + -1;
    }
    else {
      piVar3[2] = iVar5 + iVar2;
      *piVar3 = 0;
      iVar8 = iVar2;
    }
  }
  uVar4 = FUN_1801e51b0(piVar1);
  uVar6 = (ulonglong)uVar4;
  if ((uVar4 == 0) && (iVar5 = FUN_1801e8840(piVar3 + 4,iVar8), iVar5 != 0)) {
    puVar7 = (uint *)_errno();
    uVar6 = (ulonglong)*puVar7;
  }
  return uVar6;
}

