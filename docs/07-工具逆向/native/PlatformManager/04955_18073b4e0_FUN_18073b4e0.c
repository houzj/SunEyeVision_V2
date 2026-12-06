
undefined8 FUN_18073b4e0(longlong param_1)

{
  int iVar1;
  longlong lVar2;
  
  lVar2 = param_1;
  iVar1 = func_0x00018073b790();
  if (iVar1 != 0) {
    return 0xfffffffe;
  }
  if (*(longlong *)(*(longlong *)(lVar2 + 0x28) + 0x40) != 0) {
    (**(code **)(param_1 + 0x38))(*(undefined8 *)(lVar2 + 0x40));
  }
  (**(code **)(param_1 + 0x38))(*(undefined8 *)(param_1 + 0x40),*(undefined8 *)(param_1 + 0x28));
  *(undefined8 *)(param_1 + 0x28) = 0;
  return 0;
}

