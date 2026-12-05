
void FUN_1806ad010(longlong param_1,undefined8 param_2,undefined4 param_3)

{
  longlong *plVar1;
  
  for (plVar1 = *(longlong **)(param_1 + 0x28); plVar1 != (longlong *)0x0;
      plVar1 = (longlong *)plVar1[9]) {
    (**(code **)(*plVar1 + 8))(plVar1,param_2,param_3);
    fprintf(param_2,&UNK_1807d1954);
  }
  return;
}

