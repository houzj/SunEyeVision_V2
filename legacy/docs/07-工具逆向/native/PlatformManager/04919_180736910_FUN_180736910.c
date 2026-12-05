
undefined4 FUN_180736910(longlong param_1)

{
  if (param_1 == 0) {
    return 0xffffff9a;
  }
  if (*(longlong *)(param_1 + 0x110) != 0) {
    FUN_180736960();
  }
  (**(code **)(param_1 + 0x28))(*(undefined8 *)(param_1 + 0x38),*(undefined8 *)(param_1 + 0x60));
  free(param_1);
  return 0;
}

