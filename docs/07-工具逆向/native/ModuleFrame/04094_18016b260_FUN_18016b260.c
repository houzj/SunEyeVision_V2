
void FUN_18016b260(undefined8 param_1,longlong param_2)

{
  undefined8 *puVar1;
  
  *(int *)(param_2 + 8) = *(int *)(param_2 + 8) + -1;
  puVar1 = *(undefined8 **)(*(longlong *)(param_2 + 0x10) + 8 + (longlong)*(int *)(param_2 + 8) * 8)
  ;
  puVar1[2] = 0;
  if (0xf < (ulonglong)puVar1[3]) {
    *(undefined1 *)*puVar1 = 0;
    return;
  }
  *(undefined1 *)puVar1 = 0;
  return;
}

