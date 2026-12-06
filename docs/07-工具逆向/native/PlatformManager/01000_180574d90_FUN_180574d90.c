
undefined8 FUN_180574d90(longlong param_1)

{
  char cVar1;
  
  if (((byte)*(uint *)(param_1 + 0x10) & 0x7f) != 0x7f) {
    return 0;
  }
  if (((*(uint *)(param_1 + 0x10) >> 6 & 1) != 0) &&
     (cVar1 = (**(code **)(**(longlong **)(param_1 + 0x38) + 0x38))(), cVar1 == '\0')) {
    return 0;
  }
  return 1;
}

