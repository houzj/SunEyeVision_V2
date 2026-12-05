
undefined8 FUN_180600da0(longlong param_1)

{
  undefined1 *puVar1;
  
  if (*(longlong *)(param_1 + 0x20) - *(longlong *)(param_1 + 0x18) < 1) {
    FUN_1805fbdb0(param_1,1);
  }
  puVar1 = *(undefined1 **)(param_1 + 0x18);
  *(undefined1 **)(param_1 + 0x18) = puVar1 + 1;
  *puVar1 = 0;
  *(longlong *)(param_1 + 0x18) = *(longlong *)(param_1 + 0x18) + -1;
  return *(undefined8 *)(param_1 + 0x10);
}

