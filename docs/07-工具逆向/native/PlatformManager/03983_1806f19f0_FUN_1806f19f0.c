
int FUN_1806f19f0(longlong *param_1)

{
  uint uVar1;
  int iVar2;
  
  uVar1 = (**(code **)(*param_1 + 0x58))();
  if (uVar1 < 0x80) {
    return uVar1 + 1;
  }
  iVar2 = func_0x0001806f88b0(uVar1);
  return iVar2 + uVar1;
}

