
void FUN_1800a2cc0(longlong param_1,undefined8 *param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  
  if (param_2 != (undefined8 *)(param_1 + 0x170)) {
    puVar1 = *(undefined8 **)(param_1 + 0x170);
    FUN_1800a8dc0(param_2,*puVar1,puVar1);
  }
  if (param_3 != (undefined8 *)(param_1 + 0x180)) {
    puVar1 = *(undefined8 **)(param_1 + 0x180);
    FUN_1800a8dc0(param_3,*puVar1,puVar1);
  }
  return;
}

