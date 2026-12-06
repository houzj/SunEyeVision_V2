
void FUN_180104570(undefined8 *param_1)

{
  *param_1 = tinyxml2::XMLDocument::vftable;
  FUN_180104680();
  FUN_180106020(param_1 + 0x51);
  FUN_180105ee0(param_1 + 0x41);
  FUN_180105da0(param_1 + 0x31);
  FUN_180105c30(param_1 + 0x21);
  if ((undefined8 *)param_1[0x15] != param_1 + 0x16) {
    operator_delete__((undefined8 *)param_1[0x15]);
  }
  if ((*(uint *)(param_1 + 0xf) & 0x200) != 0) {
    operator_delete__((void *)param_1[0x10]);
  }
  *(undefined4 *)(param_1 + 0xf) = 0;
  param_1[0x10] = 0;
  param_1[0x11] = 0;
  FUN_180102990(param_1);
  return;
}

