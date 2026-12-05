
double FUN_180075600(double *param_1)

{
  ushort uVar1;
  double dVar2;
  
  uVar1 = *(ushort *)((longlong)param_1 + 0xe);
  if ((uVar1 & 0x200) != 0) {
    return *param_1;
  }
  if ((uVar1 & 0x20) != 0) {
    return (double)(int)*(uint *)param_1;
  }
  if ((uVar1 & 0x40) != 0) {
    return (double)*(uint *)param_1;
  }
  if ((char)uVar1 < '\0') {
    return (double)(longlong)*param_1;
  }
  dVar2 = (double)(longlong)*param_1;
  if ((longlong)*param_1 < 0) {
    dVar2 = dVar2 + DAT_18023a758;
  }
  return dVar2;
}

