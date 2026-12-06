
void FUN_1801756f0(longlong param_1)

{
  undefined1 local_res8 [8];
  
  if (0xf < *(ulonglong *)(param_1 + 200)) {
    operator_delete(*(void **)(param_1 + 0xb0));
  }
  *(undefined8 *)(param_1 + 200) = 0xf;
  *(undefined8 *)(param_1 + 0xc0) = 0;
  *(undefined1 *)(param_1 + 0xb0) = 0;
  if (0xf < *(ulonglong *)(param_1 + 0xa8)) {
    operator_delete(*(void **)(param_1 + 0x90));
  }
  *(undefined8 *)(param_1 + 0xa8) = 0xf;
  *(undefined8 *)(param_1 + 0xa0) = 0;
  *(undefined1 *)(param_1 + 0x90) = 0;
  FUN_180191960(param_1 + 0x78,local_res8,**(undefined8 **)(param_1 + 0x78),
                *(undefined8 **)(param_1 + 0x78));
  operator_delete(*(void **)(param_1 + 0x78));
  FUN_180191960(param_1 + 0x68,local_res8,**(undefined8 **)(param_1 + 0x68),
                *(undefined8 **)(param_1 + 0x68));
  operator_delete(*(void **)(param_1 + 0x68));
  if (0xf < *(ulonglong *)(param_1 + 0x50)) {
    operator_delete(*(void **)(param_1 + 0x38));
  }
  *(undefined8 *)(param_1 + 0x50) = 0xf;
  *(undefined8 *)(param_1 + 0x48) = 0;
  *(undefined1 *)(param_1 + 0x38) = 0;
  if (*(longlong *)(param_1 + 0x18) != 0) {
    FUN_18018d1e0(param_1 + 0x18,*(longlong *)(param_1 + 0x18),*(undefined8 *)(param_1 + 0x20));
    operator_delete(*(void **)(param_1 + 0x18));
    *(undefined8 *)(param_1 + 0x18) = 0;
    *(undefined8 *)(param_1 + 0x20) = 0;
    *(undefined8 *)(param_1 + 0x28) = 0;
  }
  return;
}

