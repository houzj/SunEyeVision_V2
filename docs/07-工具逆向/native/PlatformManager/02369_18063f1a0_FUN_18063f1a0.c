
longlong FUN_18063f1a0(longlong param_1,uint param_2)

{
  FUN_180645480(param_1 + 0x78);
  if (0xf < *(ulonglong *)(param_1 + 0x40)) {
    __3_YAXPEAX_Z(*(undefined8 *)(param_1 + 0x28));
  }
  *(undefined8 *)(param_1 + 0x40) = 0xf;
  *(undefined8 *)(param_1 + 0x38) = 0;
  *(undefined1 *)(param_1 + 0x28) = 0;
  if (0xf < *(ulonglong *)(param_1 + 0x20)) {
    __3_YAXPEAX_Z(*(undefined8 *)(param_1 + 8));
  }
  *(undefined8 *)(param_1 + 0x20) = 0xf;
  *(undefined8 *)(param_1 + 0x18) = 0;
  *(undefined1 *)(param_1 + 8) = 0;
  if ((param_2 & 1) != 0) {
    __3_YAXPEAX_Z(param_1);
  }
  return param_1;
}

