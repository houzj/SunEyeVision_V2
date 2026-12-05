
undefined8 * FUN_1801b5a40(undefined8 *param_1,uint param_2)

{
  *param_1 = google::protobuf::FieldDescriptorProto::vftable;
  FUN_1801c6570();
  FUN_180001b70(param_1 + 1);
  *param_1 = google::protobuf::MessageLite::vftable;
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

