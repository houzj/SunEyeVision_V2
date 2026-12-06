
undefined8 FUN_180145ea0(longlong *param_1)

{
  longlong lVar1;
  longlong *plVar2;
  
  func_0x00018014f1e0(param_1 + 2);
  while (plVar2 = (longlong *)*param_1, plVar2 != param_1) {
    lVar1 = *plVar2;
    plVar2 = (longlong *)plVar2[1];
    *(longlong **)(lVar1 + 8) = plVar2;
    *plVar2 = lVar1;
  }
  func_0x00018014f1f0(param_1 + 2);
  func_0x00018014f1d0(param_1 + 2);
  return 0;
}

