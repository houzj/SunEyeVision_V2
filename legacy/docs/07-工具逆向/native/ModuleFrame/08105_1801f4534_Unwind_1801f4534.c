
void Unwind_1801f4534(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x38) & 2) != 0) {
    *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) & 0xfffffffd;
    FUN_18003eec0(param_2 + 0x50);
  }
  return;
}

