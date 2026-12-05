
void FUN_1801a7070(undefined8 *param_1,undefined8 param_2,int param_3)

{
  char cVar1;
  
  if (param_3 < *(int *)(param_1 + 2)) {
    FUN_1801a71c0(param_1,param_2);
    return;
  }
  if (0 < *(int *)(param_1 + 2)) {
    (**(code **)(*(longlong *)*param_1 + 0x10))();
    *(int *)((longlong)param_1 + 0x14) = *(int *)((longlong)param_1 + 0x14) - *(int *)(param_1 + 2);
    *(undefined4 *)(param_1 + 2) = 0;
    param_1[1] = 0;
  }
  *(int *)((longlong)param_1 + 0x14) = *(int *)((longlong)param_1 + 0x14) + param_3;
  cVar1 = (**(code **)(*(longlong *)*param_1 + 0x20))((longlong *)*param_1,param_2,param_3);
  *(byte *)(param_1 + 3) = *(byte *)(param_1 + 3) | cVar1 == '\0';
  return;
}

