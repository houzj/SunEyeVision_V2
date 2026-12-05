
void FUN_1800b13b0(undefined8 param_1,longlong *param_2)

{
  char cVar1;
  longlong *plVar2;
  undefined1 local_res10 [8];
  
  cVar1 = *(char *)((longlong)param_2 + 0x19);
  while (cVar1 == '\0') {
    FUN_1800b13b0(param_1,param_2[2]);
    plVar2 = (longlong *)*param_2;
    FUN_1800b34c0(param_2 + 5,local_res10,*(undefined8 *)param_2[5],(undefined8 *)param_2[5]);
    operator_delete((void *)param_2[5]);
    operator_delete(param_2);
    param_2 = plVar2;
    cVar1 = *(char *)((longlong)plVar2 + 0x19);
  }
  return;
}

