
undefined8 FUN_1801e84b0(uint param_1)

{
  int *piVar1;
  
  if (param_1 < 3) {
    return 0xf;
  }
  piVar1 = _errno();
  *piVar1 = 0x16;
  return 0xffffffff;
}

