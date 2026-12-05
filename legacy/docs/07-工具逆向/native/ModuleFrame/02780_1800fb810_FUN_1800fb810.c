
void FUN_1800fb810(longlong param_1)

{
  undefined8 *puVar1;
  undefined1 local_res8 [32];
  
  puVar1 = *(undefined8 **)(param_1 + 0x10);
  if (puVar1 != (undefined8 *)0x0) {
    FUN_18006ec20(puVar1,local_res8,*(undefined8 *)*puVar1,(undefined8 *)*puVar1);
    operator_delete((void *)*puVar1);
                    /* WARNING: Could not recover jumptable at 0x0001800fb846. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    operator_delete(puVar1);
    return;
  }
  return;
}

