
longlong FUN_18003b060(longlong param_1,longlong param_2,longlong param_3)

{
  for (; param_1 != param_2; param_1 = param_1 + 0x220) {
    if (param_3 != 0) {
      FUN_18003a420(param_3,param_1);
    }
    param_3 = param_3 + 0x220;
  }
  return param_3;
}

