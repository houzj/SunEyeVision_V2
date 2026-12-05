
undefined4 FUN_1801856a0(longlong param_1,int *param_2)

{
  longlong *plVar1;
  longlong lVar2;
  undefined4 uStack_4;
  
  plVar1 = (longlong *)func_0x000180746094(0x18);
  lVar2 = func_0x000180746094((longlong)*param_2 + 8);
  if ((plVar1 == (longlong *)0x0) || (lVar2 == 0)) {
    func_0x00018074608e(plVar1);
    func_0x00018074608e(lVar2);
    uStack_4 = 0xffffffff;
  }
  else {
    func_0x000180746604(lVar2,param_2,(longlong)*param_2 + 8);
    plVar1[2] = lVar2;
    *plVar1 = param_1;
    plVar1[1] = *(longlong *)(param_1 + 8);
    *(longlong **)plVar1[1] = plVar1;
    *(longlong **)(param_1 + 8) = plVar1;
    uStack_4 = 0;
  }
  return uStack_4;
}

