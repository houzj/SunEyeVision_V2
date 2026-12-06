
longlong FUN_18003aab0(longlong param_1,longlong param_2,longlong param_3)

{
  for (; param_1 != param_2; param_1 = param_1 + 0x38) {
    if (param_3 != 0) {
      FUN_180032590(param_3,param_1);
      FUN_180030e60(param_3 + 0x18,param_1 + 0x18);
      *(undefined1 *)(param_3 + 0x30) = *(undefined1 *)(param_1 + 0x30);
      *(undefined2 *)(param_3 + 0x32) = *(undefined2 *)(param_1 + 0x32);
      *(undefined4 *)(param_3 + 0x34) = *(undefined4 *)(param_1 + 0x34);
    }
    param_3 = param_3 + 0x38;
  }
  return param_3;
}

