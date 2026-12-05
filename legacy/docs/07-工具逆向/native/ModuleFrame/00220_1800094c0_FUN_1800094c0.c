
void FUN_1800094c0(longlong param_1)

{
  longlong *plVar1;
  
  *(undefined8 *)(param_1 + 0x18) = 0;
  *(undefined4 *)(param_1 + 0x20) = 0;
  *(undefined4 *)(param_1 + 0x10) = 0;
  if (((*(byte *)(param_1 + 8) & 1) != 0) &&
     (plVar1 = (longlong *)(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe), *plVar1 != 0)) {
    FUN_1801a50f0(plVar1);
    return;
  }
  return;
}

