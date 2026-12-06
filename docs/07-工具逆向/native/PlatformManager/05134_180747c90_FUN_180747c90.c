
void FUN_180747c90(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x30) & 1) != 0) {
    *(uint *)(param_2 + 0x30) = *(uint *)(param_2 + 0x30) & 0xfffffffe;
    FUN_1805817e0(*(undefined8 *)(param_2 + 0x48));
  }
  return;
}

