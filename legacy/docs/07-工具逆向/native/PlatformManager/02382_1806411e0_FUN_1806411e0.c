
void FUN_1806411e0(longlong param_1)

{
  longlong *plVar1;
  
  plVar1 = *(longlong **)(param_1 + 0x60);
  if (plVar1 != (longlong *)0x0) {
    (**(code **)(*plVar1 + 0x20))(plVar1,plVar1 != (longlong *)(param_1 + 0x48));
    *(undefined8 *)(param_1 + 0x60) = 0;
  }
  plVar1 = *(longlong **)(param_1 + 0x60);
  if (plVar1 != (longlong *)0x0) {
    (**(code **)(*plVar1 + 0x20))(plVar1,plVar1 != (longlong *)(param_1 + 0x48));
    *(undefined8 *)(param_1 + 0x60) = 0;
  }
  FUN_1806462e0(param_1 + 0x28);
  if (0xf < *(ulonglong *)(param_1 + 0x20)) {
    __3_YAXPEAX_Z(*(undefined8 *)(param_1 + 8));
  }
  *(undefined8 *)(param_1 + 0x20) = 0xf;
  *(undefined8 *)(param_1 + 0x18) = 0;
  *(undefined1 *)(param_1 + 8) = 0;
  return;
}

