
undefined8 * FUN_1801695a0(undefined8 *param_1,uint param_2)

{
  *param_1 = google::protobuf::_anon_34B4E910::GeneratedMessageFactory::vftable;
  FUN_1801c8ed0(param_1 + 10);
  FUN_180193c80(param_1 + 9);
  FUN_1801c8ed0(param_1 + 1);
  *param_1 = google::protobuf::MessageFactory::vftable;
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

