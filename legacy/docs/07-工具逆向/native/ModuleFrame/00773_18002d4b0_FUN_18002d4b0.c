
void FUN_18002d4b0(undefined8 *param_1)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  
  param_1[0x47] = YExcel::Record::vftable;
  if ((void *)param_1[0x4e] != (void *)0x0) {
    operator_delete((void *)param_1[0x4e]);
    param_1[0x4e] = 0;
    param_1[0x4f] = 0;
    param_1[0x50] = 0;
  }
  if ((void *)param_1[0x49] != (void *)0x0) {
    operator_delete((void *)param_1[0x49]);
    param_1[0x49] = 0;
    param_1[0x4a] = 0;
    param_1[0x4b] = 0;
  }
  FUN_1800273b0(param_1 + 0x33);
  FUN_180027320(param_1 + 0x25);
  puVar2 = (undefined8 *)param_1[0x22];
  if (puVar2 != (undefined8 *)0x0) {
    puVar1 = (undefined8 *)param_1[0x23];
    for (; puVar2 != puVar1; puVar2 = puVar2 + 0xe) {
      (**(code **)*puVar2)(puVar2,0);
    }
    operator_delete((void *)param_1[0x22]);
    param_1[0x22] = 0;
    param_1[0x23] = 0;
    param_1[0x24] = 0;
  }
  FUN_180035b60(param_1 + 0x1f);
  puVar2 = (undefined8 *)param_1[0x1c];
  if (puVar2 != (undefined8 *)0x0) {
    puVar1 = (undefined8 *)param_1[0x1d];
    for (; puVar2 != puVar1; puVar2 = puVar2 + 0xd) {
      (**(code **)*puVar2)(puVar2,0);
    }
    operator_delete((void *)param_1[0x1c]);
    param_1[0x1c] = 0;
    param_1[0x1d] = 0;
    param_1[0x1e] = 0;
  }
  puVar2 = (undefined8 *)param_1[0x19];
  if (puVar2 != (undefined8 *)0x0) {
    puVar1 = (undefined8 *)param_1[0x1a];
    for (; puVar2 != puVar1; puVar2 = puVar2 + 0xf) {
      (**(code **)*puVar2)(puVar2,0);
    }
    operator_delete((void *)param_1[0x19]);
    param_1[0x19] = 0;
    param_1[0x1a] = 0;
    param_1[0x1b] = 0;
  }
  param_1[0xc] = YExcel::Record::vftable;
  if ((void *)param_1[0x13] != (void *)0x0) {
    operator_delete((void *)param_1[0x13]);
    param_1[0x13] = 0;
    param_1[0x14] = 0;
    param_1[0x15] = 0;
  }
  if ((void *)param_1[0xe] != (void *)0x0) {
    operator_delete((void *)param_1[0xe]);
    param_1[0xe] = 0;
    param_1[0xf] = 0;
    param_1[0x10] = 0;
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

