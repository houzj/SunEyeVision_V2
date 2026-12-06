
undefined8 * FUN_1801a5b50(undefined8 *param_1,longlong *param_2)

{
  char cVar1;
  undefined8 local_res8;
  
  *param_1 = param_2;
  param_1[1] = 0;
  param_1[2] = 0;
  *(undefined2 *)(param_1 + 3) = 0;
  *(undefined1 *)((longlong)param_1 + 0x1a) = 0;
  cVar1 = (**(code **)(*param_2 + 8))(param_2,&local_res8,param_1 + 2);
  if (cVar1 == '\0') {
    param_1[1] = 0;
    *(undefined4 *)(param_1 + 2) = 0;
    *(undefined1 *)(param_1 + 3) = 1;
  }
  else {
    param_1[1] = local_res8;
    *(int *)((longlong)param_1 + 0x14) = *(int *)((longlong)param_1 + 0x14) + *(int *)(param_1 + 2);
  }
  *(undefined1 *)(param_1 + 3) = 0;
  return param_1;
}

