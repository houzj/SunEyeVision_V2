
undefined8 * FUN_1801a80f0(undefined8 *param_1,undefined8 param_2)

{
  *param_1 = google::protobuf::internal::MapFieldBase::vftable;
  param_1[1] = 0;
  param_1[2] = 0;
  param_1[3] = 0;
  param_1[4] = 0;
  FUN_180193bb0(param_1 + 5);
  *(undefined4 *)(param_1 + 6) = 0;
  *param_1 = google::protobuf::internal::DynamicMapField::vftable;
  param_1[7] = 0;
  *(undefined4 *)(param_1 + 8) = 0;
  *(undefined1 *)((longlong)param_1 + 0x44) = 1;
  FUN_1801aaaf0();
  param_1[10] = param_2;
  return param_1;
}

