
void FUN_1801d5810(undefined8 *param_1,void *param_2,size_t param_3)

{
  char cVar1;
  longlong *plVar2;
  undefined8 local_res8;
  
  if ((*(char *)((longlong)param_1 + 0x15) == '\0') && (param_3 != 0)) {
    if (*(char *)((longlong)param_1 + 0x14) != '\0') {
      plVar2 = param_1 + 3;
      *(undefined1 *)((longlong)param_1 + 0x14) = 0;
      if (0xf < (ulonglong)param_1[6]) {
        plVar2 = (longlong *)*plVar2;
      }
      FUN_1801d5810(param_1,plVar2,param_1[5]);
      if (*(char *)((longlong)param_1 + 0x15) != '\0') {
        return;
      }
    }
    if ((ulonglong)(longlong)*(int *)(param_1 + 2) < param_3) {
      do {
        memcpy((void *)param_1[1],param_2,(longlong)*(int *)(param_1 + 2));
        param_2 = (void *)((longlong)param_2 + (longlong)*(int *)(param_1 + 2));
        param_3 = param_3 - (longlong)*(int *)(param_1 + 2);
        cVar1 = (**(code **)(*(longlong *)*param_1 + 8))
                          ((longlong *)*param_1,&local_res8,param_1 + 2);
        *(bool *)((longlong)param_1 + 0x15) = cVar1 == '\0';
        if (cVar1 == '\0') {
          return;
        }
        param_1[1] = local_res8;
      } while ((ulonglong)(longlong)*(int *)(param_1 + 2) < param_3);
    }
    memcpy((void *)param_1[1],param_2,param_3);
    param_1[1] = param_1[1] + param_3;
    *(int *)(param_1 + 2) = *(int *)(param_1 + 2) - (int)param_3;
  }
  return;
}

