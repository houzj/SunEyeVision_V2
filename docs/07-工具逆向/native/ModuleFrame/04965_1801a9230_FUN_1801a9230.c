
void FUN_1801a9230(longlong *param_1)

{
  undefined8 *puVar1;
  
  switch((int)param_1[1]) {
  case 1:
  case 2:
  case 3:
  case 4:
  case 5:
  case 6:
  case 7:
  case 8:
    operator_delete((void *)*param_1);
    return;
  case 9:
    puVar1 = (undefined8 *)*param_1;
    if (puVar1 != (undefined8 *)0x0) {
      if (0xf < (ulonglong)puVar1[3]) {
        operator_delete((void *)*puVar1);
      }
      puVar1[3] = 0xf;
      puVar1[2] = 0;
      *(undefined1 *)puVar1 = 0;
      operator_delete(puVar1);
      return;
    }
    break;
  case 10:
    puVar1 = (undefined8 *)*param_1;
    if (puVar1 != (undefined8 *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x0001801a92be. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (**(code **)*puVar1)(puVar1,1);
      return;
    }
  }
  return;
}

