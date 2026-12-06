
undefined8 * FUN_1801b59d0(undefined8 *param_1,uint param_2)

{
  *param_1 = google::protobuf::EnumValueOptions::vftable;
  FUN_1801b3dc0(param_1 + 6);
  FUN_180001b70(param_1 + 4);
  FUN_1801dc8a0(param_1 + 1);
  *param_1 = google::protobuf::MessageLite::vftable;
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

