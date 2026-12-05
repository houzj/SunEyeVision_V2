
void FUN_18002e220(undefined8 *param_1)

{
  longlong lVar1;
  longlong lVar2;
  
  param_1[0x3a] = YExcel::Record::vftable;
  if ((void *)param_1[0x41] != (void *)0x0) {
    operator_delete((void *)param_1[0x41]);
    param_1[0x41] = 0;
    param_1[0x42] = 0;
    param_1[0x43] = 0;
  }
  if ((void *)param_1[0x3c] != (void *)0x0) {
    operator_delete((void *)param_1[0x3c]);
    param_1[0x3c] = 0;
    param_1[0x3d] = 0;
    param_1[0x3e] = 0;
  }
  param_1[0x2d] = YExcel::Record::vftable;
  if ((void *)param_1[0x34] != (void *)0x0) {
    operator_delete((void *)param_1[0x34]);
    param_1[0x34] = 0;
    param_1[0x35] = 0;
    param_1[0x36] = 0;
  }
  if ((void *)param_1[0x2f] != (void *)0x0) {
    operator_delete((void *)param_1[0x2f]);
    param_1[0x2f] = 0;
    param_1[0x30] = 0;
    param_1[0x31] = 0;
  }
  lVar2 = param_1[0x2a];
  if (lVar2 != 0) {
    lVar1 = param_1[0x2b];
    for (; lVar2 != lVar1; lVar2 = lVar2 + 0xa0) {
      FUN_18002d010(lVar2);
    }
    operator_delete((void *)param_1[0x2a]);
    param_1[0x2a] = 0;
    param_1[0x2b] = 0;
    param_1[0x2c] = 0;
  }
  param_1[0x1d] = YExcel::Record::vftable;
  if ((void *)param_1[0x24] != (void *)0x0) {
    operator_delete((void *)param_1[0x24]);
    param_1[0x24] = 0;
    param_1[0x25] = 0;
    param_1[0x26] = 0;
  }
  if ((void *)param_1[0x1f] != (void *)0x0) {
    operator_delete((void *)param_1[0x1f]);
    param_1[0x1f] = 0;
    param_1[0x20] = 0;
    param_1[0x21] = 0;
  }
  FUN_180029880(param_1 + 0xc);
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

