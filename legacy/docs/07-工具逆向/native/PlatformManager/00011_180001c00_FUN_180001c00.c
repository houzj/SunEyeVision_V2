
void FUN_180001c00(longlong param_1,longlong param_2)

{
  longlong *plVar1;
  
  plVar1 = *(longlong **)(param_1 + 0x10);
  if (param_2 != 0) {
    if (plVar1 == (longlong *)0x0) {
      *(longlong *)(param_1 + 0x10) = param_2;
      return;
    }
    do {
      plVar1 = (longlong *)*plVar1;
    } while (plVar1 != (longlong *)0x0);
    func_0x000180001bf8();
  }
  return;
}

