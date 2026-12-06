
undefined8 * FUN_180650ff0(undefined8 *param_1)

{
  undefined8 uVar1;
  
  FUN_180652860();
  *param_1 = &UNK_1807e4b38;
  InitializeCriticalSection(param_1 + 0x43);
  param_1[0x48] = 0;
  param_1[0x49] = 0;
  uVar1 = FUN_1805a50c0();
  param_1[0x48] = uVar1;
  param_1[0x4a] = 0;
  param_1[0x4b] = 0;
  uVar1 = FUN_1805a50c0();
  param_1[0x4a] = uVar1;
  param_1[0x4c] = 0;
  param_1[0x4d] = 0;
  uVar1 = FUN_1805a50c0();
  param_1[0x4c] = uVar1;
  InitializeCriticalSection(param_1 + 0x4e);
  FUN_1805da580(param_1 + 0x53);
  return param_1;
}

