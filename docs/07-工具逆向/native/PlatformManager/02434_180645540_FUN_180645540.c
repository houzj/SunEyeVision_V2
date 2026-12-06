
void FUN_180645540(longlong *param_1)

{
  longlong lVar1;
  
  lVar1 = *param_1;
  if (lVar1 != 0) {
    FUN_180645480(lVar1 + 0x78);
    if (0xf < *(ulonglong *)(lVar1 + 0x40)) {
      __3_YAXPEAX_Z(*(undefined8 *)(lVar1 + 0x28));
    }
    *(undefined8 *)(lVar1 + 0x40) = 0xf;
    *(undefined8 *)(lVar1 + 0x38) = 0;
    *(undefined1 *)(lVar1 + 0x28) = 0;
    if (0xf < *(ulonglong *)(lVar1 + 0x20)) {
      __3_YAXPEAX_Z(*(undefined8 *)(lVar1 + 8));
    }
    *(undefined8 *)(lVar1 + 0x20) = 0xf;
    *(undefined8 *)(lVar1 + 0x18) = 0;
    *(undefined1 *)(lVar1 + 8) = 0;
                    /* WARNING: Could not recover jumptable at 0x0001806455a9. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    __3_YAXPEAX_Z(lVar1);
    return;
  }
  return;
}

