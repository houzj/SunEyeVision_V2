
void FUN_1805b3d70(undefined8 param_1,longlong param_2)

{
  FUN_1805966b0(param_2 + 0x40);
  __3_YAXPEAX_Z(*(undefined8 *)(param_2 + 0x40));
  if (0xf < *(ulonglong *)(param_2 + 0x38)) {
    __3_YAXPEAX_Z(*(undefined8 *)(param_2 + 0x20));
  }
  *(undefined8 *)(param_2 + 0x38) = 0xf;
  *(undefined8 *)(param_2 + 0x30) = 0;
  *(undefined1 *)(param_2 + 0x20) = 0;
                    /* WARNING: Could not recover jumptable at 0x0001805b3dc2. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(param_2);
  return;
}

