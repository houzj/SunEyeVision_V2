
/* WARNING: Possible PIC construction at 0x0001806df594: Changing call to branch */

void FUN_1806df580(undefined8 param_1,longlong param_2)

{
  if (*(ulonglong *)(param_2 + 0x38) < 0x10) {
    *(undefined8 *)(param_2 + 0x38) = 0xf;
    *(undefined8 *)(param_2 + 0x30) = 0;
    *(undefined1 *)(param_2 + 0x20) = 0;
  }
  else {
    param_2 = *(longlong *)(param_2 + 0x20);
  }
                    /* WARNING: Could not recover jumptable at 0x000180745cac. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(param_2);
  return;
}

