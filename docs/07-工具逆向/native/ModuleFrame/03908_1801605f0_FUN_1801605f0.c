
undefined8 FUN_1801605f0(longlong param_1)

{
  undefined8 uVar1;
  
  if (param_1 == 0) {
    return 0xffffff9a;
  }
  *(undefined8 *)(param_1 + 0x88) = *(undefined8 *)(param_1 + 0xa8);
  *(undefined8 *)(param_1 + 0x80) = 0;
  uVar1 = FUN_18015f9d0(param_1,param_1 + 0xb0,param_1 + 0x108,0,0,0,0,0,0);
  *(ulonglong *)(param_1 + 0x90) = (ulonglong)((int)uVar1 == 0);
  return uVar1;
}

