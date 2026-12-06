
undefined1 FUN_18070dba0(longlong param_1)

{
  char cVar1;
  
  if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
    cVar1 = (**(code **)(**(longlong **)(param_1 + 0x30) + 0x38))();
    if (cVar1 == '\0') {
      return 0;
    }
  }
  return 1;
}

