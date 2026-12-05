
void FUN_180195de0(longlong param_1,longlong param_2,undefined1 param_3)

{
  if (8 < (longlong)(param_2 - param_1 & 0xfffffffffffffff8U)) {
    do {
      FUN_180195be0(param_1,param_2,param_3,0);
      param_2 = param_2 + -8;
    } while (8 < (longlong)(param_2 - param_1 & 0xfffffffffffffff8U));
  }
  return;
}

