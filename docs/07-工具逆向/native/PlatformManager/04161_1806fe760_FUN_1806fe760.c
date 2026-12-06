
void FUN_1806fe760(longlong param_1,longlong *param_2,longlong *param_3,undefined8 param_4)

{
  longlong *plVar1;
  
  if (*(longlong *)(param_1 + 0x10) == 0) {
    plVar1 = (longlong *)malloc(0x28);
  }
  else {
    plVar1 = (longlong *)
             FUN_1806f8e70(*(longlong *)(param_1 + 0x10),0x28,param_3,param_4,0xfffffffffffffffe);
  }
  if (param_2 == (longlong *)0x0) {
    param_2 = plVar1;
    param_3 = plVar1;
  }
  if (plVar1 != (longlong *)0x0) {
    *plVar1 = (longlong)param_2;
  }
  if (plVar1 + 1 != (longlong *)0x0) {
    plVar1[1] = (longlong)param_3;
  }
  return;
}

