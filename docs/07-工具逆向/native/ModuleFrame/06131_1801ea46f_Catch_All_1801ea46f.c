
undefined8 Catch_All_1801ea46f(undefined8 param_1,longlong param_2)

{
  *(undefined8 *)(param_2 + 0x118) = 0xf;
  *(undefined8 *)(param_2 + 0x110) = 0;
  *(undefined1 *)(param_2 + 0x100) = 0;
  FUN_180006300(param_2 + 0x100,"Unknown exception in logger",0x1b);
  FUN_18001d750(*(undefined8 *)(param_2 + 0x20),param_2 + 0x100);
  if (0xf < *(ulonglong *)(param_2 + 0x118)) {
    operator_delete(*(void **)(param_2 + 0x100));
  }
  return 0x180015b19;
}

