
void FUN_18009fad0(longlong param_1)

{
  undefined8 *puVar1;
  
  puVar1 = *(undefined8 **)(param_1 + 0x10);
  if (puVar1 != (undefined8 *)0x0) {
    FUN_18001ee90(puVar1);
    operator_delete((void *)*puVar1);
                    /* WARNING: Could not recover jumptable at 0x00018009faf8. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    operator_delete(puVar1);
    return;
  }
  return;
}

