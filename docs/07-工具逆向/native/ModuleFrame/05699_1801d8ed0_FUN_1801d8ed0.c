
undefined8 FUN_1801d8ed0(undefined4 *param_1)

{
  if ((param_1[0x2e] == 0) && (*(char *)(param_1 + 0x20) == '/')) {
    FUN_1801d85a0();
    if (*(char *)(param_1 + 0x20) != '/') {
      if (*(char *)(param_1 + 0x20) != '*') {
        *param_1 = 6;
        FUN_180006300(param_1 + 2,&DAT_1802387a4,1);
        param_1[10] = param_1[0x27];
        param_1[0xc] = param_1[0x28];
        param_1[0xb] = param_1[0x28] + -1;
        return 2;
      }
      FUN_1801d85a0(param_1);
      return 1;
    }
  }
  else if ((param_1[0x2e] != 1) || (*(char *)(param_1 + 0x20) != '#')) {
    return 3;
  }
  FUN_1801d85a0(param_1);
  return 0;
}

