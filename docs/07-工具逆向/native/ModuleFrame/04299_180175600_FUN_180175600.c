
void FUN_180175600(undefined8 *param_1)

{
  longlong *plVar1;
  
  plVar1 = (longlong *)*param_1;
  if (plVar1 != (longlong *)0x0) {
    if (*plVar1 != 0) {
      FUN_1801a50f0(plVar1);
    }
    operator_delete(plVar1);
    return;
  }
  return;
}

