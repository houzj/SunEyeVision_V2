
void FUN_1801acdc0(longlong param_1,undefined8 *param_2,undefined8 *param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  
  if (*(longlong *)(param_1 + 0x10) == 0) {
    puVar1 = malloc(0x28);
  }
  else {
    puVar1 = (undefined8 *)
             FUN_1801a7550(*(longlong *)(param_1 + 0x10),0x28,param_3,param_4,0xfffffffffffffffe);
  }
  if (param_2 == (undefined8 *)0x0) {
    param_2 = puVar1;
    param_3 = puVar1;
  }
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = param_2;
  }
  if (puVar1 + 1 != (undefined8 *)0x0) {
    puVar1[1] = param_3;
  }
  return;
}

