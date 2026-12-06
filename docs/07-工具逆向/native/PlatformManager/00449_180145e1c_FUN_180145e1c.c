
undefined4 FUN_180145e1c(longlong *param_1,undefined8 param_2)

{
  longlong *plVar1;
  longlong lVar2;
  longlong *plVar3;
  undefined4 uVar4;
  
  uVar4 = 0;
  func_0x00018014f1e0(param_1 + 2);
  plVar1 = (longlong *)*param_1;
  if (plVar1 == param_1) {
    uVar4 = 0xffffffff;
  }
  else {
    lVar2 = *plVar1;
    plVar3 = (longlong *)plVar1[1];
    *(longlong **)(lVar2 + 8) = plVar3;
    *plVar3 = lVar2;
    func_0x000180746604(param_2,plVar1 + 2,0x30);
    func_0x00018074608e(plVar1);
  }
  func_0x00018014f1f0(param_1 + 2);
  return uVar4;
}

