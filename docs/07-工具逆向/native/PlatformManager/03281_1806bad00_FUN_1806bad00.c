
/* WARNING: Possible PIC construction at 0x0001806bad3d: Changing call to branch */

void FUN_1806bad00(longlong param_1)

{
  undefined8 *puVar1;
  
  (**(code **)(**(longlong **)(param_1 + 8) + 0x60))(*(longlong **)(param_1 + 8),param_1);
  if ((*(int *)(param_1 + 0x18) == 9) &&
     (puVar1 = *(undefined8 **)(param_1 + 0x10), puVar1 != (undefined8 *)0x0)) {
    if ((ulonglong)puVar1[3] < 0x10) {
      puVar1[3] = 0xf;
      puVar1[2] = 0;
      *(undefined1 *)puVar1 = 0;
    }
    else {
      puVar1 = (undefined8 *)*puVar1;
    }
                    /* WARNING: Could not recover jumptable at 0x000180745cac. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    __3_YAXPEAX_Z(puVar1);
    return;
  }
  return;
}

