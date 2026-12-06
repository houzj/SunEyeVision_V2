
undefined8 FUN_1806a7ae0(longlong *param_1)

{
  short sVar1;
  int iVar2;
  
  if (param_1[0x12] != 0) {
    sVar1 = (**(code **)(*param_1 + 0x18))(param_1,0xffff);
    if (sVar1 != -1) {
      iVar2 = fflush(param_1[0x12]);
      if (iVar2 < 0) {
        return 0xffffffff;
      }
    }
  }
  return 0;
}

