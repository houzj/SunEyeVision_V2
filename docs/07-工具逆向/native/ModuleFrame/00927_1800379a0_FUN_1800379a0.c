
longlong FUN_1800379a0(longlong param_1,longlong param_2,longlong param_3)

{
  if (param_1 != param_2) {
    param_1 = param_1 - param_3;
    do {
      *(undefined1 *)(param_3 + 0x30) = *(undefined1 *)(param_1 + 0x30 + param_3);
      *(undefined2 *)(param_3 + 0x32) = *(undefined2 *)(param_1 + 0x32 + param_3);
      *(undefined4 *)(param_3 + 0x34) = *(undefined4 *)(param_1 + 0x34 + param_3);
      FUN_180030f00(param_3 + 0x18,param_1 + 0x18 + param_3);
      FUN_180032600(param_3,param_1 + param_3);
      param_3 = param_3 + 0x38;
    } while (param_1 + param_3 != param_2);
  }
  return param_3;
}

