
void FUN_180158db0(longlong param_1)

{
  longlong lVar1;
  
  if ((*(longlong *)(param_1 + 0x10) != 0) && (lVar1 = *(longlong *)(param_1 + 0x18), lVar1 != 0)) {
    FUN_180159fb0(*(undefined8 *)(param_1 + 8),lVar1,*(longlong *)(param_1 + 0x10) + lVar1);
    return;
  }
  return;
}

