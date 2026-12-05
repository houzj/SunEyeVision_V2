
longlong * FUN_1801947f0(longlong param_1)

{
  longlong *plVar1;
  
  plVar1 = (longlong *)(param_1 + 0x28);
  if (0xf < *(ulonglong *)(param_1 + 0x40)) {
    plVar1 = (longlong *)*plVar1;
  }
  return plVar1;
}

