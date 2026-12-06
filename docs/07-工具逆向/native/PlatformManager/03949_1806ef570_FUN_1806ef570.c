
/* WARNING: Possible PIC construction at 0x0001806ef58c: Changing call to branch */

void FUN_1806ef570(void)

{
  undefined8 *puVar1;
  
  puVar1 = puRam000000018085ce30;
  if (puRam000000018085ce30 != (undefined8 *)0x0) {
    if ((ulonglong)puRam000000018085ce30[3] < 0x10) {
      puRam000000018085ce30[3] = 0xf;
      puVar1[2] = 0;
      *(undefined1 *)puVar1 = 0;
    }
    else {
      puVar1 = (undefined8 *)*puRam000000018085ce30;
    }
                    /* WARNING: Could not recover jumptable at 0x000180745cac. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    __3_YAXPEAX_Z(puVar1);
    return;
  }
  return;
}

