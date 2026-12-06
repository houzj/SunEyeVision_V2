
int FUN_1801a0180(longlong *param_1)

{
  uint uVar1;
  int iVar2;
  
  uVar1 = (**(code **)(*param_1 + 0x58))();
  if (uVar1 < 0x80) {
    return uVar1 + 1;
  }
  iVar2 = FUN_1801a6f90(uVar1);
  return iVar2 + uVar1;
}

