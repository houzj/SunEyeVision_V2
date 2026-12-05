
/* WARNING: Possible PIC construction at 0x0001806f9a51: Changing call to branch */

void FUN_1806f9a30(undefined8 *param_1)

{
  if ((*(int *)(param_1 + 1) == 9) &&
     (param_1 = (undefined8 *)*param_1, param_1 != (undefined8 *)0x0)) {
    if ((ulonglong)param_1[3] < 0x10) {
      param_1[3] = 0xf;
      param_1[2] = 0;
      *(undefined1 *)param_1 = 0;
    }
    else {
      param_1 = (undefined8 *)*param_1;
    }
                    /* WARNING: Could not recover jumptable at 0x000180745cac. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    __3_YAXPEAX_Z(param_1);
    return;
  }
  return;
}

