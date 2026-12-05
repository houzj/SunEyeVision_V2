
void FUN_18014f284(undefined8 param_1,longlong param_2)

{
  **(undefined8 **)(param_2 + 0x18) = *(undefined8 *)(param_2 + 0x10);
  *(undefined8 *)(*(longlong *)(param_2 + 0x10) + 8) = *(undefined8 *)(param_2 + 0x18);
  if (*(code **)(param_2 + 0x60) != (code *)0x0) {
    (**(code **)(param_2 + 0x60))(param_2,0);
  }
  return;
}

