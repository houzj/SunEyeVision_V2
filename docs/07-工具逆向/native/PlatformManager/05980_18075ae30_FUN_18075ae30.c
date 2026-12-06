
void FUN_18075ae30(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x20) & 1) != 0) {
    *(uint *)(param_2 + 0x20) = *(uint *)(param_2 + 0x20) & 0xfffffffe;
    func_0x00018059f040(*(undefined8 *)(param_2 + 0x40));
  }
  return;
}

