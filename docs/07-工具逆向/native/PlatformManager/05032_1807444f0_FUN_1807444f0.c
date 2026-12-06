
void FUN_1807444f0(undefined8 *param_1)

{
  int *piVar1;
  int iVar2;
  int iVar3;
  int *piVar4;
  
  piVar4 = (int *)param_1[1];
  piVar1 = (int *)param_1[2];
  iVar2 = FUN_180742200(piVar4 + 8);
  if (iVar2 != 0) {
    *piVar1 = iVar2;
    return;
  }
  iVar2 = piVar4[2];
  if (iVar2 == 0) {
    piVar4[1] = piVar4[1] + 1;
    if (piVar4[1] != 0x3fffffff) goto code_r0x00018074456c;
    iVar3 = FUN_180744f50(piVar4 + 6);
    if (iVar3 == 0) {
      *piVar4 = *piVar4 - piVar4[1];
      iVar3 = FUN_180745730(piVar4 + 6);
      if (iVar3 == 0) {
        piVar4[1] = 0;
        goto code_r0x00018074456c;
      }
    }
code_r0x00018074458b:
    piVar4 = (int *)_errno();
    *piVar1 = *piVar4;
  }
  else {
    piVar4[2] = iVar2 + -1;
code_r0x00018074456c:
    iVar3 = FUN_1807427e0(piVar4 + 8);
    if (iVar3 == 0) {
      if ((iVar2 == 1) && (iVar2 = FUN_180745730(piVar4 + 6), iVar2 != 0))
      goto code_r0x00018074458b;
      iVar3 = FUN_180742200(*param_1);
      if (iVar3 == 0) {
        return;
      }
    }
    *piVar1 = iVar3;
  }
  return;
}

