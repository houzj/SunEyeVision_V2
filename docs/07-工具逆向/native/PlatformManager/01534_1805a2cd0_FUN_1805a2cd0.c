
void FUN_1805a2cd0(undefined8 param_1,longlong param_2,undefined8 param_3)

{
  FUN_1805966b0(param_2 + 0x30);
  __3_YAXPEAX_Z(*(undefined8 *)(param_2 + 0x30));
  if (0xf < *(ulonglong *)(param_2 + 0x28)) {
    __3_YAXPEAX_Z(*(undefined8 *)(param_2 + 0x10));
  }
  *(undefined8 *)(param_2 + 0x28) = 0xf;
  *(undefined8 *)(param_2 + 0x20) = 0;
  *(undefined1 *)(param_2 + 0x10) = 0;
  if (param_2 + 0x10 != 0) {
    FUN_1805973c0(param_2 + 0x10,param_3);
  }
  return;
}

