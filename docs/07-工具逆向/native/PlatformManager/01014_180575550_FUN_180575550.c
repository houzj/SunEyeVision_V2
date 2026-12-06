
undefined8 FUN_180575550(longlong param_1)

{
  char cVar1;
  
  if (((byte)*(undefined4 *)(param_1 + 0x10) & 3) != 3) {
    return 0;
  }
  if (((*(byte *)(param_1 + 0x10) & 1) != 0) &&
     (cVar1 = (**(code **)(**(longlong **)(param_1 + 0x18) + 0x38))(), cVar1 == '\0')) {
    return 0;
  }
  return 1;
}

