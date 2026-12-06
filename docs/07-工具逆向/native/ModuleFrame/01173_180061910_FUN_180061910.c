
void FUN_180061910(longlong param_1)

{
  undefined1 local_res8 [8];
  
  FUN_18006f0c0(param_1 + 0x28,local_res8,**(undefined8 **)(param_1 + 0x28),
                *(undefined8 **)(param_1 + 0x28));
  operator_delete(*(void **)(param_1 + 0x28));
  if (7 < *(ulonglong *)(param_1 + 0x20)) {
    operator_delete(*(void **)(param_1 + 8));
  }
  *(undefined8 *)(param_1 + 0x20) = 7;
  *(undefined8 *)(param_1 + 0x18) = 0;
  *(undefined2 *)(param_1 + 8) = 0;
  return;
}

