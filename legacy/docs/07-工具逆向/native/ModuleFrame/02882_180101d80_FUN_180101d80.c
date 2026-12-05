
void FUN_180101d80(uint *param_1,undefined8 param_2,undefined8 param_3,uint param_4)

{
  if ((*param_1 & 0x200) != 0) {
    operator_delete__(*(void **)(param_1 + 2));
  }
  *(undefined8 *)(param_1 + 2) = param_2;
  *(undefined8 *)(param_1 + 4) = param_3;
  *param_1 = param_4 | 0x100;
  return;
}

