
undefined8 * FUN_180652860(undefined8 *param_1)

{
  undefined8 uVar1;
  
  *param_1 = &UNK_1807edd80;
  param_1[1] = 0;
  param_1[2] = 0;
  param_1[3] = 0;
  uVar1 = FUN_1805b3340();
  param_1[2] = uVar1;
  InitializeCriticalSection(param_1 + 4);
  *(undefined1 *)(param_1 + 9) = 0;
  *param_1 = &UNK_1807e56a8;
  *(undefined4 *)(param_1 + 10) = 0xffffffff;
  FUN_180745ff0(param_1 + 0xb,0x20,5,&UNK_180577d10,FUN_180577d70);
  param_1[0x1f] = 0;
  param_1[0x20] = 0;
  uVar1 = FUN_1805a18b0();
  param_1[0x1f] = uVar1;
  InitializeCriticalSection(param_1 + 0x21);
  param_1[0x26] = 0;
  param_1[0x27] = 0;
  uVar1 = FUN_1805a18b0();
  param_1[0x26] = uVar1;
  InitializeCriticalSection(param_1 + 0x28);
  param_1[0x2d] = 0;
  param_1[0x2e] = 0;
  uVar1 = FUN_1805a1950(param_1 + 0x2d,0,0);
  param_1[0x2d] = uVar1;
  InitializeCriticalSection(param_1 + 0x2f);
  *(undefined4 *)(param_1 + 0x34) = 0;
  *(undefined4 *)((longlong)param_1 + 0x1a4) = 1;
  *(undefined4 *)(param_1 + 0x35) = 1;
  *(undefined4 *)((longlong)param_1 + 0x1ac) = 0xffffffff;
  param_1[0x39] = 0xf;
  param_1[0x38] = 0;
  *(undefined1 *)(param_1 + 0x36) = 0;
  *(undefined1 *)(param_1 + 0x3a) = 0;
  InitializeCriticalSection(param_1 + 0x3b);
  param_1[0x40] = 0;
  param_1[0x41] = 0;
  uVar1 = FUN_1805a1900();
  param_1[0x40] = uVar1;
  *(undefined1 *)(param_1 + 0x42) = 1;
  FUN_180577de0(param_1 + 0x36,&UNK_1807c90ad,0);
  return param_1;
}

