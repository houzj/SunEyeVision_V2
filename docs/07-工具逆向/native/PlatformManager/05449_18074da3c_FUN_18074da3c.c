
void FUN_18074da3c(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x40) & 1) != 0) {
    *(uint *)(param_2 + 0x40) = *(uint *)(param_2 + 0x40) & 0xfffffffe;
    FUN_180577d70(*(undefined8 *)(param_2 + 0x48));
  }
  return;
}

