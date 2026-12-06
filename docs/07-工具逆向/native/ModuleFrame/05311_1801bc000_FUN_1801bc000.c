
undefined1 FUN_1801bc000(longlong param_1)

{
  char cVar1;
  
  if ((*(uint *)(param_1 + 0x10) >> 9 & 1) != 0) {
    cVar1 = (**(code **)(**(longlong **)(param_1 + 0x50) + 0x38))();
    if (cVar1 == '\0') {
      return 0;
    }
  }
  return 1;
}

