
void FUN_18002b140(undefined8 *param_1)

{
  FUN_18002b0c0(param_1 + 0x48);
  param_1[0x3c] = YExcel::Record::vftable;
  if ((void *)param_1[0x43] != (void *)0x0) {
    operator_delete((void *)param_1[0x43]);
    param_1[0x43] = 0;
    param_1[0x44] = 0;
    param_1[0x45] = 0;
  }
  if ((void *)param_1[0x3e] != (void *)0x0) {
    operator_delete((void *)param_1[0x3e]);
    param_1[0x3e] = 0;
    param_1[0x3f] = 0;
    param_1[0x40] = 0;
  }
  FUN_18002a440(param_1 + 0x2e);
  FUN_18002a440(param_1 + 0x20);
  FUN_18002b040(param_1 + 0x11);
  if ((void *)param_1[0xd] != (void *)0x0) {
    operator_delete((void *)param_1[0xd]);
    param_1[0xd] = 0;
    param_1[0xe] = 0;
    param_1[0xf] = 0;
  }
  *param_1 = YExcel::Record::vftable;
  if ((void *)param_1[7] != (void *)0x0) {
    operator_delete((void *)param_1[7]);
    param_1[7] = 0;
    param_1[8] = 0;
    param_1[9] = 0;
  }
  if ((void *)param_1[2] != (void *)0x0) {
    operator_delete((void *)param_1[2]);
    param_1[2] = 0;
    param_1[3] = 0;
    param_1[4] = 0;
  }
  return;
}

