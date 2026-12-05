
undefined8 FUN_18070da00(longlong param_1)

{
  char cVar1;
  
  cVar1 = FUN_1807050e0(param_1 + 0x20);
  if (cVar1 == '\0') {
    return 0;
  }
  if (((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) &&
     (cVar1 = (**(code **)(**(longlong **)(param_1 + 0x38) + 0x38))(), cVar1 == '\0')) {
    return 0;
  }
  return 1;
}

