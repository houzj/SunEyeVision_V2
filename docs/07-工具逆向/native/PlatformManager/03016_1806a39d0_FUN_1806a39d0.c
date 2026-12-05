
undefined8 FUN_1806a39d0(longlong param_1)

{
  longlong lVar1;
  longlong *plVar2;
  longlong *plVar3;
  
  lVar1 = param_1 + 0x238;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  plVar2 = *(longlong **)(param_1 + 0x228);
  plVar3 = (longlong *)*plVar2;
  *plVar2 = (longlong)plVar2;
  *(longlong *)(*(longlong *)(param_1 + 0x228) + 8) = *(longlong *)(param_1 + 0x228);
  *(undefined8 *)(param_1 + 0x230) = 0;
  if (plVar3 != *(longlong **)(param_1 + 0x228)) {
    do {
      plVar3 = (longlong *)*plVar3;
      __3_YAXPEAX_Z();
    } while (plVar3 != (longlong *)*(longlong *)(param_1 + 0x228));
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return 0;
}

