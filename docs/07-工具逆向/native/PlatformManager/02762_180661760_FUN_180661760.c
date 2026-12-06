
undefined8 * FUN_180661760(undefined8 *param_1)

{
  undefined8 uVar1;
  
  FUN_180652860();
  *param_1 = &UNK_1807e6de8;
  param_1[0x43] = 0;
  param_1[0x44] = 0;
  uVar1 = FUN_1805a1d90(param_1 + 0x43);
  param_1[0x43] = uVar1;
  InitializeCriticalSection(param_1 + 0x45);
  InitializeCriticalSection(param_1 + 0x4a);
  param_1[0x4f] = 0;
  param_1[0x50] = 0;
  return param_1;
}

