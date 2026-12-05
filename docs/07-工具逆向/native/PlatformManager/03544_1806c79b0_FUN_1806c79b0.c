
void FUN_1806c79b0(longlong param_1)

{
  undefined1 auStackX_8 [8];
  
  if (0xf < *(ulonglong *)(param_1 + 200)) {
    func_0x000180745cac(*(undefined8 *)(param_1 + 0xb0));
  }
  *(undefined8 *)(param_1 + 200) = 0xf;
  *(undefined8 *)(param_1 + 0xc0) = 0;
  *(undefined1 *)(param_1 + 0xb0) = 0;
  if (0xf < *(ulonglong *)(param_1 + 0xa8)) {
    func_0x000180745cac(*(undefined8 *)(param_1 + 0x90));
  }
  *(undefined8 *)(param_1 + 0xa8) = 0xf;
  *(undefined8 *)(param_1 + 0xa0) = 0;
  *(undefined1 *)(param_1 + 0x90) = 0;
  FUN_180727b40(param_1 + 0x78,auStackX_8,**(undefined8 **)(param_1 + 0x78),
                *(undefined8 **)(param_1 + 0x78));
  func_0x000180745cac(*(undefined8 *)(param_1 + 0x78));
  FUN_180727b40(param_1 + 0x68,auStackX_8,**(undefined8 **)(param_1 + 0x68),
                *(undefined8 **)(param_1 + 0x68));
  func_0x000180745cac(*(undefined8 *)(param_1 + 0x68));
  if (0xf < *(ulonglong *)(param_1 + 0x50)) {
    func_0x000180745cac(*(undefined8 *)(param_1 + 0x38));
  }
  *(undefined8 *)(param_1 + 0x50) = 0xf;
  *(undefined8 *)(param_1 + 0x48) = 0;
  *(undefined1 *)(param_1 + 0x38) = 0;
  if (*(longlong *)(param_1 + 0x18) != 0) {
    FUN_1806df4a0(param_1 + 0x18,*(longlong *)(param_1 + 0x18),*(undefined8 *)(param_1 + 0x20));
    func_0x000180745cac(*(undefined8 *)(param_1 + 0x18));
    *(undefined8 *)(param_1 + 0x18) = 0;
    *(undefined8 *)(param_1 + 0x20) = 0;
    *(undefined8 *)(param_1 + 0x28) = 0;
  }
  return;
}

