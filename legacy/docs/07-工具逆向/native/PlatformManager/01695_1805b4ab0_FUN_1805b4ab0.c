
undefined8 * FUN_1805b4ab0(undefined8 *param_1)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  
  puVar2 = param_1;
  func_0x000180593e30();
  *puVar2 = &UNK_1807d1478;
  puVar2[0x2d] = 0xf;
  puVar2[0x2c] = 0;
  *(undefined1 *)(puVar2 + 0x2a) = 0;
  *(undefined1 *)(puVar2 + 0x2e) = 0;
  *(undefined8 *)((longlong)puVar2 + 0x174) = 0;
  puVar2[0x33] = 0xf;
  puVar2[0x32] = 0;
  *(undefined1 *)(puVar2 + 0x30) = 0;
  puVar2[0x37] = 0xf;
  puVar2[0x36] = 0;
  *(undefined1 *)(puVar2 + 0x34) = 0;
  *(undefined4 *)(puVar2 + 0x38) = 30000;
  *(undefined1 *)((longlong)puVar2 + 0x1c4) = 1;
  puVar2[0x3c] = 7;
  puVar2[0x3b] = 0;
  *(undefined2 *)(puVar2 + 0x39) = 0;
  puVar2[0x40] = 0xf;
  puVar2[0x3f] = 0;
  *(undefined1 *)(puVar2 + 0x3d) = 0;
  puVar2[0x44] = 0xf;
  puVar2[0x43] = 0;
  *(undefined1 *)(puVar2 + 0x41) = 0;
  puVar2[0x48] = 0xf;
  puVar2[0x47] = 0;
  *(undefined1 *)(puVar2 + 0x45) = 0;
  *(undefined1 *)(puVar2 + 0x49) = 0;
  InitializeCriticalSection(puVar2 + 0x4a);
  param_1[0x4f] = 0;
  param_1[0x50] = 0;
  uVar1 = FUN_1805bf030();
  param_1[0x4f] = uVar1;
  *(undefined2 *)(param_1 + 0x51) = 0x100;
  param_1[0x55] = 0xf;
  param_1[0x54] = 0;
  *(undefined1 *)(param_1 + 0x52) = 0;
  *(undefined1 *)(param_1 + 0x56) = 0;
  return param_1;
}

