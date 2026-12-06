
void FUN_1801a71c0(undefined8 *param_1,void *param_2,int param_3)

{
  char cVar1;
  int iVar2;
  undefined8 local_res8;
  
  iVar2 = *(int *)(param_1 + 2);
  if (iVar2 < param_3) {
    do {
      memcpy((void *)param_1[1],param_2,(longlong)iVar2);
      param_3 = param_3 - *(int *)(param_1 + 2);
      param_2 = (void *)((longlong)param_2 + (longlong)*(int *)(param_1 + 2));
      cVar1 = (**(code **)(*(longlong *)*param_1 + 8))((longlong *)*param_1,&local_res8,param_1 + 2)
      ;
      if (cVar1 == '\0') {
        *(undefined1 *)(param_1 + 3) = 1;
        param_1[1] = 0;
        *(undefined4 *)(param_1 + 2) = 0;
        return;
      }
      param_1[1] = local_res8;
      iVar2 = *(int *)(param_1 + 2);
      *(int *)((longlong)param_1 + 0x14) = *(int *)((longlong)param_1 + 0x14) + iVar2;
    } while (iVar2 < param_3);
  }
  memcpy((void *)param_1[1],param_2,(longlong)param_3);
  param_1[1] = param_1[1] + (longlong)param_3;
  *(int *)(param_1 + 2) = *(int *)(param_1 + 2) - param_3;
  return;
}

