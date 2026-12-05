
longlong FUN_1806c8550(longlong param_1,uint param_2)

{
  if (0xf < *(ulonglong *)(param_1 + 0x20)) {
    func_0x000180745cac(*(undefined8 *)(param_1 + 8));
  }
  *(undefined8 *)(param_1 + 0x20) = 0xf;
  *(undefined8 *)(param_1 + 0x18) = 0;
  *(undefined1 *)(param_1 + 8) = 0;
  func_0x000180728d20(param_1);
  if ((param_2 & 1) != 0) {
    func_0x000180745cac(param_1);
  }
  return param_1;
}

