
undefined8 FUN_180573b10(longlong param_1)

{
  char cVar1;
  
  if (((byte)*(uint *)(param_1 + 0x10) & 7) != 7) {
    return 0;
  }
  if (((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) &&
     (cVar1 = (**(code **)(**(longlong **)(param_1 + 0x20) + 0x38))(), cVar1 == '\0')) {
    return 0;
  }
  return 1;
}

