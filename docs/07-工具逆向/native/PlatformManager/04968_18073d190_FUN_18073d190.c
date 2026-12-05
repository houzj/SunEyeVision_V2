
undefined8 FUN_18073d190(longlong param_1)

{
  int iVar1;
  undefined8 uVar2;
  
  iVar1 = func_0x00018073d5a0();
  if (iVar1 != 0) {
    return 0xfffffffe;
  }
  iVar1 = *(int *)(*(longlong *)(param_1 + 0x28) + 8);
  if (*(longlong *)(*(longlong *)(param_1 + 0x28) + 0x10) != 0) {
    (**(code **)(param_1 + 0x38))(*(undefined8 *)(param_1 + 0x40));
  }
  if (*(longlong *)(*(longlong *)(param_1 + 0x28) + 0x68) != 0) {
    (**(code **)(param_1 + 0x38))(*(undefined8 *)(param_1 + 0x40));
  }
  if (*(longlong *)(*(longlong *)(param_1 + 0x28) + 0x60) != 0) {
    (**(code **)(param_1 + 0x38))(*(undefined8 *)(param_1 + 0x40));
  }
  if (*(longlong *)(*(longlong *)(param_1 + 0x28) + 0x50) != 0) {
    (**(code **)(param_1 + 0x38))(*(undefined8 *)(param_1 + 0x40));
  }
  (**(code **)(param_1 + 0x38))(*(undefined8 *)(param_1 + 0x40),*(undefined8 *)(param_1 + 0x28));
  uVar2 = 0;
  *(undefined8 *)(param_1 + 0x28) = 0;
  if (iVar1 == 0x71) {
    uVar2 = 0xfffffffd;
  }
  return uVar2;
}

