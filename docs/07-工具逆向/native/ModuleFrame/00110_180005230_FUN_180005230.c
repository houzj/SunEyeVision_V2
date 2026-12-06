
undefined8 * FUN_180005230(undefined8 *param_1,uint param_2,undefined8 param_3,undefined8 param_4)

{
  *param_1 = framework::SingleRunParamBinding::vftable;
  FUN_180001a50(param_1 + 3,DAT_1802b15e8,param_3,param_4,0xfffffffffffffffe);
  FUN_180001a50(param_1 + 5,DAT_1802b15e8);
  FUN_180001b70(param_1 + 1);
  *param_1 = google::protobuf::MessageLite::vftable;
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

