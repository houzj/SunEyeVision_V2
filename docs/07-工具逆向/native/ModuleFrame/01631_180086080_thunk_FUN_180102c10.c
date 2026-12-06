
longlong thunk_FUN_180102c10(longlong param_1,longlong param_2)

{
  if (*(longlong *)(param_2 + 8) != *(longlong *)(param_1 + 8)) {
    return 0;
  }
  FUN_180103050();
  if (*(longlong *)(param_1 + 0x40) == 0) {
    *(longlong *)(param_1 + 0x40) = param_2;
    *(longlong *)(param_1 + 0x38) = param_2;
    *(undefined8 *)(param_2 + 0x48) = 0;
  }
  else {
    *(longlong *)(*(longlong *)(param_1 + 0x40) + 0x50) = param_2;
    *(undefined8 *)(param_2 + 0x48) = *(undefined8 *)(param_1 + 0x40);
    *(longlong *)(param_1 + 0x40) = param_2;
  }
  *(undefined8 *)(param_2 + 0x50) = 0;
  *(longlong *)(param_2 + 0x10) = param_1;
  return param_2;
}

