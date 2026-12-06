
undefined8 * FUN_1806e5750(undefined8 *param_1,uint param_2)

{
  *param_1 = &UNK_180767b50;
  if (0xf < (ulonglong)param_1[8]) {
    func_0x000180745cac(param_1[5]);
  }
  param_1[8] = 0xf;
  param_1[7] = 0;
  *(undefined1 *)(param_1 + 5) = 0;
  __1exception_std__UEAA_XZ(param_1);
  if ((param_2 & 1) != 0) {
    func_0x000180745cac(param_1);
  }
  return param_1;
}

