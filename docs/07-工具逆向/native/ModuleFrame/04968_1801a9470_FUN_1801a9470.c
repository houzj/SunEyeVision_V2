
void FUN_1801a9470(longlong param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  
  if ((*(int *)(param_2 + 1) == 9) && (puVar1 = (undefined8 *)*param_2, puVar1 != (undefined8 *)0x0)
     ) {
    if (0xf < (ulonglong)puVar1[3]) {
      operator_delete((void *)*puVar1);
    }
    puVar1[3] = 0xf;
    puVar1[2] = 0;
    *(undefined1 *)puVar1 = 0;
    operator_delete(puVar1);
  }
  if (*(longlong *)(param_1 + 0x28) != 0) {
    return;
  }
                    /* WARNING: Could not recover jumptable at 0x0001801a94d7. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  free(param_2);
  return;
}

