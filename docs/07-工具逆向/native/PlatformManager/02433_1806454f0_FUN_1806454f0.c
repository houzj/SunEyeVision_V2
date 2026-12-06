
void FUN_1806454f0(longlong *param_1)

{
  longlong lVar1;
  
  lVar1 = *param_1;
  if (lVar1 != 0) {
    *(undefined **)(lVar1 + 0x20) = &UNK_1807e4858;
    if (*(longlong *)(lVar1 + 0x28) != lVar1 + 0x40) {
      __3_YAXPEAX_Z();
    }
    *(undefined **)(lVar1 + 0x20) = &UNK_1807c9078;
                    /* WARNING: Could not recover jumptable at 0x00018064552f. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    __3_YAXPEAX_Z(lVar1);
    return;
  }
  return;
}

