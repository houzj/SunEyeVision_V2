
undefined * FUN_180753291(undefined8 param_1,longlong param_2)

{
  *(undefined8 *)(param_2 + 0x50) = 0xf;
  *(undefined8 *)(param_2 + 0x48) = 0;
  *(undefined1 *)(param_2 + 0x38) = 0;
  FUN_180577de0(param_2 + 0x38,&UNK_1807c9260,0x1b);
  FUN_18057a160(*(undefined8 *)(param_2 + 0x20),param_2 + 0x38);
  if (0xf < *(ulonglong *)(param_2 + 0x50)) {
    __3_YAXPEAX_Z(*(undefined8 *)(param_2 + 0x38));
  }
  return &UNK_180642b94;
}

