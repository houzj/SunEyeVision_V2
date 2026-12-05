
void FUN_180147d90(longlong param_1)

{
  longlong lVar1;
  longlong *plVar2;
  
  lVar1 = *(longlong *)(param_1 + 8);
  if (*(int *)(lVar1 + 0x1c0) != 0) {
    plVar2 = (longlong *)func_0x000180746094(0x60);
    *plVar2 = lVar1;
    FUN_18014aa9c(plVar2,lVar1 + 8,lVar1 + 0x270,FUN_180147f70);
  }
  return;
}

