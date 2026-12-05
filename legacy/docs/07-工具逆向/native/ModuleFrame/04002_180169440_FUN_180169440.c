
void FUN_180169440(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  
  (**(code **)(**(longlong **)(param_1 + 8) + 0x60))
            (*(longlong **)(param_1 + 8),param_1,param_3,param_4,0xfffffffffffffffe);
  if ((*(int *)(param_1 + 0x18) == 9) &&
     (puVar1 = *(undefined8 **)(param_1 + 0x10), puVar1 != (undefined8 *)0x0)) {
    if (0xf < (ulonglong)puVar1[3]) {
      operator_delete((void *)*puVar1);
    }
    puVar1[3] = 0xf;
    puVar1[2] = 0;
    *(undefined1 *)puVar1 = 0;
    operator_delete(puVar1);
    return;
  }
  return;
}

