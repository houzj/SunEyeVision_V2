
undefined8 FUN_18072ab00(undefined4 *param_1)

{
  if ((param_1[0x2e] == 0) && (*(char *)(param_1 + 0x20) == '/')) {
    func_0x00018072a1d0();
    if (*(char *)(param_1 + 0x20) != '/') {
      if (*(char *)(param_1 + 0x20) != '*') {
        *param_1 = 6;
        FUN_180577de0(param_1 + 2,&UNK_1807cfb78,1);
        param_1[10] = param_1[0x27];
        param_1[0xc] = param_1[0x28];
        param_1[0xb] = param_1[0x28] + -1;
        return 2;
      }
      func_0x00018072a1d0(param_1);
      return 1;
    }
  }
  else if ((param_1[0x2e] != 1) || (*(char *)(param_1 + 0x20) != '#')) {
    return 3;
  }
  func_0x00018072a1d0(param_1);
  return 0;
}

