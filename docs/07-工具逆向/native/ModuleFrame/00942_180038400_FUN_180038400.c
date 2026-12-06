
void FUN_180038400(longlong param_1,longlong param_2)

{
  for (; param_2 != 0; param_2 = param_2 + -1) {
    if (param_1 != 0) {
      FUN_180029680(param_1);
    }
    param_1 = param_1 + 0x220;
  }
  return;
}

