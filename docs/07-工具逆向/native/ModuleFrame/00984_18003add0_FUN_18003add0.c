
longlong FUN_18003add0(longlong param_1,longlong param_2,longlong param_3)

{
  for (; param_1 != param_2; param_1 = param_1 + 0x578) {
    if (param_3 != 0) {
      FUN_180039010(param_3,param_1);
    }
    param_3 = param_3 + 0x578;
  }
  return param_3;
}

