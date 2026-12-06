
void FUN_1806c6700(undefined8 *param_1,longlong param_2)

{
  for (; param_2 != 0; param_2 = param_2 + -1) {
    if (param_1 != (undefined8 *)0x0) {
      *param_1 = 0;
      *(undefined4 *)(param_1 + 1) = 0;
    }
    param_1 = param_1 + 2;
  }
  return;
}

