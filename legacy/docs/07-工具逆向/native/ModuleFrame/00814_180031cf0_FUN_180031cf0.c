
undefined8 FUN_180031cf0(longlong *param_1)

{
  int iVar1;
  
  if (param_1[0x12] != 0) {
    iVar1 = (**(code **)(*param_1 + 0x18))(param_1,0xffffffff);
    if (iVar1 != -1) {
      iVar1 = fflush((FILE *)param_1[0x12]);
      if (iVar1 < 0) {
        return 0xffffffff;
      }
    }
  }
  return 0;
}

