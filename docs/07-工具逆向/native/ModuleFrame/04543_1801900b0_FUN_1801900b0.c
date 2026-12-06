
void FUN_1801900b0(longlong *param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong local_res8;
  undefined1 local_res10 [8];
  
  plVar1 = (longlong *)*param_1;
  plVar2 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(longlong *)(*param_1 + 8) = *param_1;
  param_1[1] = 0;
  if (plVar2 != (longlong *)*param_1) {
    do {
      plVar1 = (longlong *)*plVar2;
      operator_delete(plVar2);
      plVar2 = plVar1;
    } while (plVar1 != (longlong *)*param_1);
  }
  local_res8 = *param_1;
  param_1[3] = param_1[2];
  FUN_18018ed60(param_1 + 2,local_res10,param_1[2],0x10,&local_res8);
  param_1[5] = 7;
  param_1[6] = 8;
  return;
}

