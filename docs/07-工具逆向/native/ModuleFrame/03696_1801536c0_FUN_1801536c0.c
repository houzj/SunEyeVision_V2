
void FUN_1801536c0(longlong param_1)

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
  FUN_180153630(param_1 + 0x28);
  if (0xf < *(ulonglong *)(param_1 + 0x20)) {
    operator_delete(*(void **)(param_1 + 8));
  }
  *(undefined8 *)(param_1 + 0x20) = 0xf;
  *(undefined8 *)(param_1 + 0x18) = 0;
  *(undefined1 *)(param_1 + 8) = 0;
  return;
}

