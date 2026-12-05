
undefined8 *
FUN_1801ace30(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  
  if (param_1[2] == 0) {
    puVar1 = malloc(0x28);
  }
  else {
    puVar1 = (undefined8 *)FUN_1801a7550(param_1[2],0x28,param_3,param_4,0xfffffffffffffffe);
  }
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = *param_1;
  }
  if (puVar1 + 1 != (undefined8 *)0x0) {
    puVar1[1] = *param_1;
  }
  if (puVar1 + 2 != (undefined8 *)0x0) {
    puVar1[2] = *param_1;
  }
  return puVar1;
}

