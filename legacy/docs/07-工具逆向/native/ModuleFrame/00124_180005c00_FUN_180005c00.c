
undefined8 * FUN_180005c00(undefined8 *param_1,uint param_2)

{
  *param_1 = framework::RunParamBindingConfig::vftable;
  FUN_180006b00(param_1 + 3);
  FUN_180001b70(param_1 + 1);
  *param_1 = google::protobuf::MessageLite::vftable;
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

