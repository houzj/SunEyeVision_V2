
undefined8 FUN_180185ec0(longlong *param_1)

{
  longlong *plVar1;
  longlong lVar2;
  longlong *plVar3;
  longlong *plStack_10;
  
  if ((longlong *)*param_1 != param_1) {
    plStack_10 = (longlong *)*param_1;
    do {
      plVar1 = (longlong *)*plStack_10;
      lVar2 = *plStack_10;
      plVar3 = (longlong *)plStack_10[1];
      *(longlong **)(lVar2 + 8) = plVar3;
      *plVar3 = lVar2;
      func_0x00018074608e(plStack_10[2]);
      func_0x00018074608e(plStack_10);
      plStack_10 = plVar1;
    } while (plVar1 != param_1);
  }
  return 0;
}

