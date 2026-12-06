
undefined * Catch_All_1801fc3d4(undefined8 param_1,longlong param_2)

{
  *(undefined8 *)(param_2 + 0x68) = 0xf;
  *(undefined8 *)(param_2 + 0x60) = 0;
  *(undefined1 *)(param_2 + 0x50) = 0;
  FUN_180006300(param_2 + 0x50,"Unknown exception in logger",0x1b);
  FUN_18001d750(*(undefined8 *)(param_2 + 0x20),param_2 + 0x50);
  if (0xf < *(ulonglong *)(param_2 + 0x68)) {
    operator_delete(*(void **)(param_2 + 0x50));
  }
  return &DAT_1801525cd;
}

