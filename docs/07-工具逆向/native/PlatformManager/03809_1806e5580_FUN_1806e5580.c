
void FUN_1806e5580(undefined8 *param_1)

{
  *param_1 = &UNK_180767b50;
  if (0xf < (ulonglong)param_1[8]) {
    func_0x000180745cac(param_1[5]);
  }
  param_1[8] = 0xf;
  param_1[7] = 0;
  *(undefined1 *)(param_1 + 5) = 0;
                    /* WARNING: Could not recover jumptable at 0x0001806e55bf. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __1exception_std__UEAA_XZ(param_1);
  return;
}

