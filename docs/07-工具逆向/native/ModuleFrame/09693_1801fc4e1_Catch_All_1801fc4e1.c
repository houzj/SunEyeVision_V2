
undefined8 Catch_All_1801fc4e1(undefined8 param_1,longlong param_2)

{
  *(undefined8 *)(param_2 + 0x50) = 0xf;
  *(undefined8 *)(param_2 + 0x48) = 0;
  *(undefined1 *)(param_2 + 0x38) = 0;
  FUN_180006300(param_2 + 0x38,"Unknown exception in logger",0x1b);
  FUN_18001d750(*(undefined8 *)(param_2 + 0x20),param_2 + 0x38);
  if (0xf < *(ulonglong *)(param_2 + 0x50)) {
    operator_delete(*(void **)(param_2 + 0x38));
  }
  return 0x180152664;
}

