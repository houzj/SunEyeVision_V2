
undefined8 FUN_1801bbf10(longlong param_1)

{
  char cVar1;
  
  cVar1 = FUN_1801b38d0(param_1 + 0x20);
  if ((((cVar1 != '\0') && (cVar1 = FUN_1801b38d0(param_1 + 0x38), cVar1 != '\0')) &&
      (cVar1 = FUN_1801b38d0(param_1 + 0x50), cVar1 != '\0')) &&
     ((cVar1 = FUN_1801b38d0(param_1 + 0x68), cVar1 != '\0' &&
      (cVar1 = FUN_1801b38d0(param_1 + 0x98), cVar1 != '\0')))) {
    if (((*(uint *)(param_1 + 0x10) >> 7 & 1) != 0) &&
       (cVar1 = (**(code **)(**(longlong **)(param_1 + 0xb0) + 0x38))(), cVar1 == '\0')) {
      return 0;
    }
    return 1;
  }
  return 0;
}

