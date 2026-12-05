
longlong FUN_18003ae40(longlong param_1,longlong param_2,longlong param_3)

{
  for (; param_1 != param_2; param_1 = param_1 + 0xa0) {
    if (param_3 != 0) {
      FUN_180039290(param_3,param_1);
    }
    param_3 = param_3 + 0xa0;
  }
  return param_3;
}

