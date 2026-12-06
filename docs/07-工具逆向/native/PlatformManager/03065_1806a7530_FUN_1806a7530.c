
short FUN_1806a7530(longlong *param_1)

{
  short *psVar1;
  short sVar2;
  short sVar3;
  
  psVar1 = *(short **)param_1[7];
  if (psVar1 != (short *)0x0) {
    if (psVar1 < psVar1 + *(int *)param_1[10]) {
      return *psVar1;
    }
  }
  sVar2 = (**(code **)(*param_1 + 0x38))(param_1);
  sVar3 = -1;
  if (sVar2 != -1) {
    (**(code **)(*param_1 + 0x20))(param_1,sVar2);
    sVar3 = sVar2;
  }
  return sVar3;
}

