
void FUN_180748eac(undefined8 param_1,longlong param_2)

{
  longlong *plVar1;
  code *pcVar2;
  
  plVar1 = *(longlong **)(param_2 + 0x58);
  *(longlong *)plVar1[1] = *plVar1;
  *(longlong *)(*plVar1 + 8) = plVar1[1];
  plVar1 = (longlong *)(*(longlong *)(param_2 + 0x50) + 8);
  *plVar1 = *plVar1 + -1;
  __3_YAXPEAX_Z(*(undefined8 *)(param_2 + 0x58));
  func_0x0001807464e2(0,0);
  pcVar2 = (code *)swi(3);
  (*pcVar2)();
  return;
}

