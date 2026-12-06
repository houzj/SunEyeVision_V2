
undefined8 * FUN_180697600(undefined8 *param_1)

{
  undefined8 uVar1;
  
  *param_1 = &UNK_1807e9900;
  InitializeCriticalSection(param_1 + 1);
  param_1[6] = 0;
  param_1[7] = 0;
  uVar1 = FUN_1805a1d40();
  param_1[6] = uVar1;
  param_1[8] = 0x100;
  param_1[9] = 0;
  param_1[10] = 0;
  param_1[0xb] = 0;
  param_1[0xc] = 0;
  param_1[0xd] = 0;
  *(undefined4 *)(param_1 + 0xe) = 0;
  return param_1;
}

