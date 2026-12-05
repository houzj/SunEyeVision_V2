
void FUN_1806f8990(undefined8 *param_1,longlong param_2,int param_3)

{
  char cVar1;
  int iVar2;
  undefined8 unaff_RBX;
  
  if (*(int *)(param_1 + 2) <= param_3) {
    if (0 < *(int *)(param_1 + 2)) {
      (**(code **)(*(longlong *)*param_1 + 0x10))();
      *(int *)((longlong)param_1 + 0x14) =
           *(int *)((longlong)param_1 + 0x14) - *(int *)(param_1 + 2);
      *(undefined4 *)(param_1 + 2) = 0;
      param_1[1] = 0;
    }
    *(int *)((longlong)param_1 + 0x14) = *(int *)((longlong)param_1 + 0x14) + param_3;
    cVar1 = (**(code **)(*(longlong *)*param_1 + 0x20))((longlong *)*param_1,param_2,param_3);
    *(byte *)(param_1 + 3) = *(byte *)(param_1 + 3) | cVar1 == '\0';
    return;
  }
  iVar2 = *(int *)(param_1 + 2);
  if (iVar2 < param_3) {
    do {
      func_0x000180746604(param_1[1],param_2,(longlong)iVar2);
      param_3 = param_3 - *(int *)(param_1 + 2);
      param_2 = param_2 + *(int *)(param_1 + 2);
      cVar1 = (**(code **)(*(longlong *)*param_1 + 8))
                        ((longlong *)*param_1,&stack0x00000008,param_1 + 2);
      if (cVar1 == '\0') {
        *(undefined1 *)(param_1 + 3) = 1;
        param_1[1] = 0;
        *(undefined4 *)(param_1 + 2) = 0;
        return;
      }
      param_1[1] = unaff_RBX;
      iVar2 = *(int *)(param_1 + 2);
      *(int *)((longlong)param_1 + 0x14) = *(int *)((longlong)param_1 + 0x14) + iVar2;
    } while (iVar2 < param_3);
  }
  func_0x000180746604(param_1[1],param_2,(longlong)param_3);
  param_1[1] = param_1[1] + (longlong)param_3;
  *(int *)(param_1 + 2) = *(int *)(param_1 + 2) - param_3;
  return;
}

