
void FUN_180660de0(undefined8 param_1,longlong param_2)

{
  if (0xf < *(ulonglong *)(param_2 + 0x40)) {
    __3_YAXPEAX_Z(*(undefined8 *)(param_2 + 0x28));
  }
  *(undefined8 *)(param_2 + 0x40) = 0xf;
  *(undefined8 *)(param_2 + 0x38) = 0;
  *(undefined1 *)(param_2 + 0x28) = 0;
                    /* WARNING: Could not recover jumptable at 0x000180660e16. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(param_2);
  return;
}

