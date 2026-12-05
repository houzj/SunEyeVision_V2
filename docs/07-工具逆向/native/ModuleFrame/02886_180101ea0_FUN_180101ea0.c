
void FUN_180101ea0(undefined8 *param_1)

{
  *param_1 = tinyxml2::XMLAttribute::vftable;
  if ((*(uint *)(param_1 + 4) & 0x200) != 0) {
    operator_delete__((void *)param_1[5]);
  }
  *(undefined4 *)(param_1 + 4) = 0;
  param_1[5] = 0;
  param_1[6] = 0;
  if ((*(uint *)(param_1 + 1) & 0x200) != 0) {
    operator_delete__((void *)param_1[2]);
  }
  *(undefined4 *)(param_1 + 1) = 0;
  param_1[2] = 0;
  param_1[3] = 0;
  return;
}

