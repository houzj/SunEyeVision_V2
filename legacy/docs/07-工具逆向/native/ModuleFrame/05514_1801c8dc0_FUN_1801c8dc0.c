
undefined8 * FUN_1801c8dc0(undefined8 *param_1)

{
  void *pvVar1;
  undefined8 uVar2;
  
  *param_1 = google::protobuf::DynamicMessageFactory::vftable;
  uVar2 = 0;
  param_1[1] = 0;
  *(undefined1 *)(param_1 + 2) = 0;
  pvVar1 = operator_new(0x40);
  if (pvVar1 != (void *)0x0) {
    uVar2 = FUN_1801c8e30(pvVar1);
  }
  param_1[3] = uVar2;
  FUN_180193bb0(param_1 + 4);
  return param_1;
}

