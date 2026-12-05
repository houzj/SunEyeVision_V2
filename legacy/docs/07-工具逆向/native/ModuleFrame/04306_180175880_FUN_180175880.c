
void FUN_180175880(longlong param_1)

{
  FUN_180193c80(param_1 + 0x1c8);
  if (*(void **)(param_1 + 0x198) != (void *)0x0) {
    operator_delete(*(void **)(param_1 + 0x198));
    *(undefined8 *)(param_1 + 0x198) = 0;
    *(undefined8 *)(param_1 + 0x1a0) = 0;
    *(undefined8 *)(param_1 + 0x1a8) = 0;
  }
  FUN_1801901b0((undefined8 *)(param_1 + 0x188));
  operator_delete(*(void **)(param_1 + 0x188));
  FUN_1801c8ed0(param_1 + 0x140);
  FUN_1801c8ed0(param_1 + 0x100);
  FUN_1801c8ed0(param_1 + 0xc0);
  FUN_1801c8ed0(param_1 + 0x80);
  FUN_1801c8ed0(param_1 + 0x40);
  FUN_1801c8ed0(param_1);
  return;
}

