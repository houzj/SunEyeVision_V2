
void FUN_1806b9030(longlong param_1)

{
  longlong lVar1;
  
  lVar1 = *(longlong *)(param_1 + 0x10);
  if (lVar1 != 0) {
    FUN_1806aa780(lVar1);
    if (0xf < *(ulonglong *)(lVar1 + 0x28)) {
      __3_YAXPEAX_Z(*(undefined8 *)(lVar1 + 0x10));
    }
    *(undefined8 *)(lVar1 + 0x28) = 0xf;
    *(undefined8 *)(lVar1 + 0x20) = 0;
    *(undefined1 *)(lVar1 + 0x10) = 0;
                    /* WARNING: Could not recover jumptable at 0x0001806b9083. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    __3_YAXPEAX_Z(lVar1);
    return;
  }
  return;
}

