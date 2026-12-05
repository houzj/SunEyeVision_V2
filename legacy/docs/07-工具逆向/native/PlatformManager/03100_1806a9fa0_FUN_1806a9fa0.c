
void FUN_1806a9fa0(undefined8 param_1,longlong param_2)

{
  if (0xf < *(ulonglong *)(param_2 + 0x50)) {
    __3_YAXPEAX_Z(*(undefined8 *)(param_2 + 0x38));
  }
  *(undefined8 *)(param_2 + 0x50) = 0xf;
  *(undefined8 *)(param_2 + 0x48) = 0;
  *(undefined1 *)(param_2 + 0x38) = 0;
                    /* WARNING: Could not recover jumptable at 0x0001806a9fd6. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(param_2);
  return;
}

