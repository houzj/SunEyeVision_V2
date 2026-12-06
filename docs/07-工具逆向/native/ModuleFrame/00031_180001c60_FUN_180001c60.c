
undefined8 * FUN_180001c60(undefined8 *param_1,byte param_2)

{
  *param_1 = google::protobuf::MessageLite::vftable;
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

