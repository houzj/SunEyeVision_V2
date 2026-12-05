
void FUN_180639a10(undefined8 param_1,longlong param_2)

{
  if (0xf < *(ulonglong *)(param_2 + 0x38)) {
    __3_YAXPEAX_Z(*(undefined8 *)(param_2 + 0x20));
  }
  *(undefined8 *)(param_2 + 0x38) = 0xf;
  *(undefined8 *)(param_2 + 0x30) = 0;
  *(undefined1 *)(param_2 + 0x20) = 0;
                    /* WARNING: Could not recover jumptable at 0x000180639a46. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(param_2);
  return;
}

