
undefined8 FUN_180602170(undefined8 *param_1)

{
  int iVar1;
  undefined8 uVar2;
  
  iVar1 = SetThreadPriority(*param_1,0xf);
  uVar2 = 0;
  if (iVar1 == 0) {
    uVar2 = 0xe0000007;
  }
  return uVar2;
}

