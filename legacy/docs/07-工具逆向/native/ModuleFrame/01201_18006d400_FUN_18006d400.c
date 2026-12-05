
undefined1 FUN_18006d400(longlong param_1)

{
  longlong *plVar1;
  undefined1 uVar2;
  
  if (*(void **)(param_1 + 0x1d0) != (void *)0x0) {
    operator_delete__(*(void **)(param_1 + 0x1d0));
    *(undefined8 *)(param_1 + 0x1d0) = 0;
  }
  memset((void *)(param_1 + 0x1c0),0,0x108);
  plVar1 = (longlong *)(param_1 + 0x4b0);
  FUN_18006e690(plVar1,*(undefined8 *)(*plVar1 + 8));
  *(longlong *)(*plVar1 + 8) = *plVar1;
  *(longlong *)*plVar1 = *plVar1;
  *(longlong *)(*plVar1 + 0x10) = *plVar1;
  *(undefined8 *)(param_1 + 0x4b8) = 0;
  uVar2 = FUN_1800587e0();
  return uVar2;
}

