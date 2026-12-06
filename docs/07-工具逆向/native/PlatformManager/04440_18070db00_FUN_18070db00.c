
undefined8 FUN_18070db00(longlong param_1)

{
  char cVar1;
  
  cVar1 = FUN_1807050e0(param_1 + 0x60);
  if ((((cVar1 != '\0') && (cVar1 = FUN_1807050e0(param_1 + 0x78), cVar1 != '\0')) &&
      (cVar1 = FUN_1807050e0(param_1 + 0x90), cVar1 != '\0')) &&
     (cVar1 = FUN_1807050e0(param_1 + 0xa8), cVar1 != '\0')) {
    if (((*(uint *)(param_1 + 0x10) >> 9 & 1) != 0) &&
       (cVar1 = (**(code **)(**(longlong **)(param_1 + 0xc0) + 0x38))(), cVar1 == '\0')) {
      return 0;
    }
    return 1;
  }
  return 0;
}

