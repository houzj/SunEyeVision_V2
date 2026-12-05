
void FUN_18074c8d0(undefined8 param_1,longlong param_2)

{
  longlong *plVar1;
  longlong *plVar2;
  code *pcVar3;
  longlong *plVar4;
  
  plVar1 = *(longlong **)(param_2 + 0x50);
  plVar2 = (longlong *)*plVar1;
  plVar4 = (longlong *)*plVar2;
  *plVar2 = (longlong)plVar2;
  *(longlong *)(*plVar1 + 8) = *plVar1;
  plVar1[1] = 0;
  if (plVar4 != (longlong *)*plVar1) {
    do {
      plVar4 = (longlong *)*plVar4;
      __3_YAXPEAX_Z();
    } while (plVar4 != (longlong *)*plVar1);
  }
  func_0x0001807464e2(0,0);
  pcVar3 = (code *)swi(3);
  (*pcVar3)();
  return;
}

