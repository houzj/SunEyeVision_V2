
undefined4 FUN_180185520(longlong *param_1,longlong *param_2)

{
  longlong lVar1;
  longlong *plVar2;
  undefined4 uStack_14;
  
  uStack_14 = 0;
  if ((longlong *)*param_1 == param_1) {
    uStack_14 = 0xffffffff;
  }
  else {
    param_1 = (longlong *)*param_1;
    lVar1 = *param_1;
    plVar2 = (longlong *)param_1[1];
    *(longlong **)(lVar1 + 8) = plVar2;
    *plVar2 = lVar1;
    *param_2 = param_1[2];
    func_0x00018074608e(param_1);
  }
  return uStack_14;
}

