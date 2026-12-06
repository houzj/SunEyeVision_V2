
void FUN_1800e4ff0(undefined8 param_1,longlong *param_2)

{
  char cVar1;
  longlong *plVar2;
  undefined1 local_res10 [8];
  undefined1 local_res18 [8];
  
  cVar1 = *(char *)((longlong)param_2 + 0x19);
  while (cVar1 == '\0') {
    FUN_1800e4ff0(param_1,param_2[2]);
    plVar2 = (longlong *)*param_2;
    FUN_18006f0c0(param_2 + 7,local_res10,*(undefined8 *)param_2[7],(undefined8 *)param_2[7]);
    operator_delete((void *)param_2[7]);
    FUN_18006f0c0(param_2 + 5,local_res18,*(undefined8 *)param_2[5],(undefined8 *)param_2[5]);
    operator_delete((void *)param_2[5]);
    operator_delete(param_2);
    param_2 = plVar2;
    cVar1 = *(char *)((longlong)plVar2 + 0x19);
  }
  return;
}

