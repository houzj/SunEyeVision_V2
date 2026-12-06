
void FUN_1805a6910(undefined8 param_1,longlong param_2)

{
  if (0xf < *(ulonglong *)(param_2 + 0x68)) {
    __3_YAXPEAX_Z(*(undefined8 *)(param_2 + 0x50));
  }
  *(undefined8 *)(param_2 + 0x68) = 0xf;
  *(undefined8 *)(param_2 + 0x60) = 0;
  *(undefined1 *)(param_2 + 0x50) = 0;
  if (0xf < *(ulonglong *)(param_2 + 0x48)) {
    __3_YAXPEAX_Z(*(undefined8 *)(param_2 + 0x30));
  }
  *(undefined8 *)(param_2 + 0x48) = 0xf;
  *(undefined8 *)(param_2 + 0x40) = 0;
  *(undefined1 *)(param_2 + 0x30) = 0;
                    /* WARNING: Could not recover jumptable at 0x0001805a696b. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(param_2);
  return;
}

