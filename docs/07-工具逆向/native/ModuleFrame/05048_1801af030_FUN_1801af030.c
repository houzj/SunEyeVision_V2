
undefined8 * FUN_1801af030(undefined8 *param_1,ulonglong *param_2)

{
  char *pcVar1;
  uint uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  
  uVar4 = *param_2;
  uVar3 = 1L << (((char)param_2[1] - 1U & 0xf) << 2) | uVar4;
  pcVar1 = (char *)(param_1 + 6);
  do {
    pcVar1 = pcVar1 + -1;
    uVar3 = uVar3 >> 4;
    uVar2 = (uint)uVar4;
    uVar4 = uVar4 >> 4;
    *pcVar1 = "0123456789abcdef"[uVar2 & 0xf];
  } while (uVar3 != 0);
  *param_1 = pcVar1;
  param_1[1] = (longlong)(param_1 + 6) - (longlong)pcVar1;
  return param_1;
}

