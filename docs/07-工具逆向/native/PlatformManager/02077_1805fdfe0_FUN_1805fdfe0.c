
undefined4 *
FUN_1805fdfe0(undefined4 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  *param_1 = 2;
  *(undefined8 *)(param_1 + 8) = 7;
  *(undefined8 *)(param_1 + 6) = 0;
  *(undefined2 *)(param_1 + 2) = 0;
  param_1[10] = 0xffffffff;
  *(undefined8 *)(param_1 + 0x12) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *(undefined1 *)(param_1 + 0xc) = 0;
  *(undefined8 *)(param_1 + 0x14) = 0;
  InitializeCriticalSection(param_1 + 0x16);
  *(undefined8 *)(param_1 + 0x1f430) = 0;
  InitializeCriticalSection(param_1 + 0x1f432);
  *(undefined1 *)(param_1 + 0x1fe4c) = 1;
  *(undefined8 *)(param_1 + 0x1fe4e) = 0;
  *(undefined1 *)(param_1 + 0x1fe50) = 1;
  *(undefined1 *)(param_1 + 0x1fe54) = 0;
  param_1[0x1fe55] = 1;
  *(undefined8 *)(param_1 + 0x1fe56) = 0;
  param_1[0x1fe58] = 0;
  param_1[0x1fe59] = 10000;
  *(undefined8 *)(param_1 + 0x1fe5a) = 0;
  *(undefined8 *)(param_1 + 0x1fe5c) = 0;
  InitializeCriticalSection(param_1 + 0x1fe5e);
  FUN_180582c10(param_1 + 2,&UNK_1807dd330,0x10,param_4,uVar1);
  FUN_180577de0(param_1 + 0xc,&UNK_1807c90ad,0);
  *(undefined8 *)(param_1 + 0x20) = 0;
  *(undefined8 *)(param_1 + 0x22) = 0;
  *(undefined8 *)(param_1 + 0x24) = 0;
  *(undefined8 *)(param_1 + 0x26) = 0;
  *(undefined8 *)(param_1 + 0x28) = 0;
  *(undefined8 *)(param_1 + 0x2a) = 0;
  *(undefined8 *)(param_1 + 0x2c) = 0;
  *(undefined8 *)(param_1 + 0x2e) = 0;
  func_0x000180746610(param_1 + 0x30,0,0x7d000);
  *(undefined8 *)(param_1 + 0x1f43c) = 0;
  *(undefined8 *)(param_1 + 0x1f43e) = 0;
  *(undefined8 *)(param_1 + 0x1f440) = 0;
  *(undefined8 *)(param_1 + 0x1f442) = 0;
  *(undefined8 *)(param_1 + 0x1f444) = 0;
  *(undefined8 *)(param_1 + 0x1f446) = 0;
  *(undefined8 *)(param_1 + 0x1f448) = 0;
  *(undefined8 *)(param_1 + 0x1f44a) = 0;
  func_0x000180746610(param_1 + 0x1f44c,0,0x2800);
  uVar1 = GetTickCount64();
  *(undefined8 *)(param_1 + 0x1fe52) = uVar1;
  return param_1;
}

