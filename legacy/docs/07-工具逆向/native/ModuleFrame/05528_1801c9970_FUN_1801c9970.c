
undefined8 * FUN_1801c9970(longlong param_1,undefined8 *param_2)

{
  longlong lVar1;
  
  lVar1 = *(longlong *)(param_1 + 8);
  *param_2 = *(undefined8 *)(lVar1 + 0x28);
  param_2[1] = *(undefined8 *)(lVar1 + 0x38);
  return param_2;
}

