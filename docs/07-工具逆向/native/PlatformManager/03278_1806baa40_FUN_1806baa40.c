
void FUN_1806baa40(undefined8 *param_1)

{
  if (param_1 != (undefined8 *)0x0) {
    if (0xf < (ulonglong)param_1[3]) {
      func_0x000180745cac(*param_1);
    }
    param_1[3] = 0xf;
    param_1[2] = 0;
    *(undefined1 *)param_1 = 0;
    func_0x000180745cac(param_1);
  }
  return;
}

