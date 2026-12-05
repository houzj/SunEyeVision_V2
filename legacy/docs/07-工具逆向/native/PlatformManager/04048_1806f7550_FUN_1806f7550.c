
void FUN_1806f7550(undefined8 *param_1)

{
  if (0 < *(int *)(param_1 + 2)) {
    (**(code **)(*(longlong *)*param_1 + 0x10))();
    *(int *)((longlong)param_1 + 0x14) = *(int *)((longlong)param_1 + 0x14) - *(int *)(param_1 + 2);
    *(undefined4 *)(param_1 + 2) = 0;
    param_1[1] = 0;
  }
  return;
}

