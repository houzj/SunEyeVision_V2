
void FUN_180641570(longlong *param_1,longlong param_2)

{
  longlong *plVar1;
  longlong *plVar2;
  
  plVar1 = (longlong *)param_1[6];
  for (plVar2 = (longlong *)param_1[5]; plVar2 != plVar1; plVar2 = plVar2 + 2) {
    if (*(int *)(*plVar2 + 8) <= *(int *)(param_2 + 0x10)) {
      (**(code **)(*(longlong *)*plVar2 + 8))((longlong *)*plVar2,param_2);
    }
  }
  if ((*(int *)((longlong)param_1 + 0x44) <= *(int *)(param_2 + 0x10)) &&
     (*(int *)(param_2 + 0x10) != 6)) {
    (**(code **)(*param_1 + 0x18))(param_1);
  }
  return;
}

