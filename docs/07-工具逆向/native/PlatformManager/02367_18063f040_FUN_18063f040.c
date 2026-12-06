
longlong FUN_18063f040(longlong param_1,uint param_2)

{
  *(undefined **)(param_1 + 0x20) = &UNK_1807e4858;
  if (*(longlong *)(param_1 + 0x28) != param_1 + 0x40) {
    __3_YAXPEAX_Z();
  }
  *(undefined **)(param_1 + 0x20) = &UNK_1807c9078;
  if ((param_2 & 1) != 0) {
    __3_YAXPEAX_Z(param_1);
  }
  return param_1;
}

