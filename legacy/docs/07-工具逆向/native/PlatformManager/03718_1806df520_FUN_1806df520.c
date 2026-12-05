
void FUN_1806df520(longlong param_1,longlong *param_2)

{
  *(longlong *)param_2[1] = *param_2;
  *(longlong *)(*param_2 + 8) = param_2[1];
  *(longlong *)(param_1 + 8) = *(longlong *)(param_1 + 8) + -1;
  if (0xf < (ulonglong)param_2[5]) {
    func_0x000180745cac(param_2[2]);
  }
  param_2[5] = 0xf;
  param_2[4] = 0;
  *(undefined1 *)(param_2 + 2) = 0;
  func_0x000180745cac(param_2);
  return;
}

