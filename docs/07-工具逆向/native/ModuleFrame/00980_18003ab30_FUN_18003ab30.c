
longlong FUN_18003ab30(longlong param_1,longlong param_2,longlong param_3)

{
  for (; param_1 != param_2; param_1 = param_1 + 0x78) {
    if (param_3 != 0) {
      FUN_18003a2f0(param_3,param_1);
    }
    param_3 = param_3 + 0x78;
  }
  return param_3;
}

