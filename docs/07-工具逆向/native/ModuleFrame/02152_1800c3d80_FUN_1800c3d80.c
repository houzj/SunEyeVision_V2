
void FUN_1800c3d80(longlong param_1)

{
  undefined8 local_res8;
  undefined1 local_res10 [8];
  
  FUN_1800c5e00(param_1 + 0x10);
  local_res8 = *(undefined8 *)(param_1 + 0x10);
  *(undefined8 *)(param_1 + 0x28) = *(undefined8 *)(param_1 + 0x20);
  FUN_1800705b0(param_1 + 0x20,local_res10,*(undefined8 *)(param_1 + 0x20),0x10,&local_res8);
  *(undefined8 *)(param_1 + 0x38) = 7;
  *(undefined8 *)(param_1 + 0x40) = 8;
  FUN_1800c5ea0(param_1 + 0x50,*(undefined8 *)(*(longlong *)(param_1 + 0x50) + 8));
  *(longlong *)(*(longlong *)(param_1 + 0x50) + 8) = *(longlong *)(param_1 + 0x50);
  *(undefined8 *)*(undefined8 *)(param_1 + 0x50) = *(undefined8 *)(param_1 + 0x50);
  *(longlong *)(*(longlong *)(param_1 + 0x50) + 0x10) = *(longlong *)(param_1 + 0x50);
  *(undefined8 *)(param_1 + 0x58) = 0;
  FUN_1800c5f50(param_1 + 0x60,*(undefined8 *)(*(longlong *)(param_1 + 0x60) + 8));
  *(longlong *)(*(longlong *)(param_1 + 0x60) + 8) = *(longlong *)(param_1 + 0x60);
  *(undefined8 *)*(undefined8 *)(param_1 + 0x60) = *(undefined8 *)(param_1 + 0x60);
  *(longlong *)(*(longlong *)(param_1 + 0x60) + 0x10) = *(longlong *)(param_1 + 0x60);
  *(undefined8 *)(param_1 + 0x68) = 0;
  return;
}

