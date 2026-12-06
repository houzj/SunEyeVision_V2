
undefined8 FUN_180145da8(longlong param_1,undefined8 param_2)

{
  longlong *plVar1;
  longlong *plVar2;
  
  plVar2 = (longlong *)func_0x000180746094(0x40);
  func_0x00018014f1e0(param_1 + 0x10);
  func_0x000180746604(plVar2 + 2,param_2,0x30);
  *plVar2 = param_1;
  plVar1 = *(longlong **)(param_1 + 8);
  plVar2[1] = (longlong)plVar1;
  *plVar1 = (longlong)plVar2;
  *(longlong **)(param_1 + 8) = plVar2;
  func_0x00018014f1f0(param_1 + 0x10);
  return 0;
}

