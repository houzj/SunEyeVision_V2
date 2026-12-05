
undefined8 FUN_180745450(longlong param_1,longlong param_2)

{
  longlong lVar1;
  longlong *plVar2;
  
  plVar2 = (longlong *)calloc(1);
  if (plVar2 == (longlong *)0x0) {
    return 0xc;
  }
  *plVar2 = param_1;
  plVar2[1] = param_2;
  plVar2[5] = 0;
  lVar1 = *(longlong *)(param_2 + 0x18);
  plVar2[3] = lVar1;
  if (lVar1 != 0) {
    *(longlong **)(lVar1 + 0x28) = plVar2;
  }
  *(longlong **)(param_2 + 0x18) = plVar2;
  plVar2[4] = 0;
  lVar1 = *(longlong *)(param_1 + 0x58);
  plVar2[2] = lVar1;
  if (lVar1 != 0) {
    *(longlong **)(lVar1 + 0x20) = plVar2;
  }
  *(longlong **)(param_1 + 0x58) = plVar2;
  return 0;
}

