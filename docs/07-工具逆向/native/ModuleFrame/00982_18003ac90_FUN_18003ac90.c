
longlong FUN_18003ac90(longlong param_1,longlong param_2,longlong param_3)

{
  for (; param_1 != param_2; param_1 = param_1 + 0x90) {
    if (param_3 != 0) {
      FUN_18003a380(param_3,param_1);
    }
    param_3 = param_3 + 0x90;
  }
  return param_3;
}

