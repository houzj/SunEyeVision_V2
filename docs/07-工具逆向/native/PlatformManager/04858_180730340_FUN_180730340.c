
/* WARNING: Possible PIC construction at 0x000180730413: Changing call to branch */

void FUN_180730340(longlong *param_1)

{
  undefined8 *puVar1;
  
  if (*(char *)((longlong)param_1 + 9) == '\0') {
    if (*(int *)(&UNK_180769320 + (ulonglong)*(byte *)(param_1 + 1) * 4) == 9) {
      puVar1 = (undefined8 *)*param_1;
      if (puVar1 != (undefined8 *)0x0) {
        if ((ulonglong)puVar1[3] < 0x10) {
          puVar1[3] = 0xf;
          puVar1[2] = 0;
          *(undefined1 *)puVar1 = 0;
        }
        else {
          puVar1 = (undefined8 *)*puVar1;
        }
        goto code_r0x000180745cac;
      }
    }
    else if ((*(int *)(&UNK_180769320 + (ulonglong)*(byte *)(param_1 + 1) * 4) == 10) &&
            (puVar1 = (undefined8 *)*param_1, puVar1 != (undefined8 *)0x0)) {
      (**(code **)*puVar1)(puVar1,1);
    }
  }
  else {
    switch(*(undefined4 *)(&UNK_180769320 + (ulonglong)*(byte *)(param_1 + 1) * 4)) {
    case 1:
    case 2:
    case 3:
    case 4:
    case 5:
    case 6:
    case 7:
    case 8:
      puVar1 = (undefined8 *)*param_1;
      if (puVar1 != (undefined8 *)0x0) {
        if (((longlong *)puVar1[1] != (longlong *)0x0) && (*(longlong *)puVar1[1] == 0)) {
          func_0x000180745ca0();
        }
code_r0x000180745cac:
                    /* WARNING: Could not recover jumptable at 0x000180745cac. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        __3_YAXPEAX_Z(puVar1);
        return;
      }
      break;
    case 9:
      puVar1 = (undefined8 *)*param_1;
      if (puVar1 != (undefined8 *)0x0) {
        FUN_180578ae0(puVar1);
        goto code_r0x000180745cac;
      }
      break;
    case 10:
      puVar1 = (undefined8 *)*param_1;
      if (puVar1 != (undefined8 *)0x0) {
        FUN_1807055d0(puVar1);
        goto code_r0x000180745cac;
      }
    }
  }
  return;
}

