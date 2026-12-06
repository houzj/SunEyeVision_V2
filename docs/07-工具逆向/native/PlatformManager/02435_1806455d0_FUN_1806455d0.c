
void FUN_1806455d0(longlong *param_1)

{
  longlong lVar1;
  
  lVar1 = *param_1;
  if (lVar1 != 0) {
    if (0xf < *(ulonglong *)(lVar1 + 0x30)) {
      __3_YAXPEAX_Z(*(undefined8 *)(lVar1 + 0x18));
    }
    *(undefined8 *)(lVar1 + 0x30) = 0xf;
    *(undefined8 *)(lVar1 + 0x28) = 0;
    *(undefined1 *)(lVar1 + 0x18) = 0;
                    /* WARNING: Could not recover jumptable at 0x00018064560b. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    __3_YAXPEAX_Z(lVar1);
    return;
  }
  return;
}

