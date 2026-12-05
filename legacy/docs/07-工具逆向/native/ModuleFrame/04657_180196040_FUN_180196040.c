
undefined8 *
FUN_180196040(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
             undefined4 param_5,undefined4 param_6,undefined4 param_7,longlong param_8,
             undefined8 param_9,undefined4 param_10,undefined4 param_11,undefined4 param_12)

{
  *param_1 = google::protobuf::internal::GeneratedMessageReflection::vftable;
  param_1[1] = param_2;
  param_1[2] = param_3;
  param_1[4] = param_4;
  *(undefined4 *)(param_1 + 5) = param_5;
  *(undefined4 *)(param_1 + 6) = param_6;
  *(undefined4 *)((longlong)param_1 + 0x34) = param_7;
  *(undefined4 *)(param_1 + 7) = param_11;
  *(undefined4 *)((longlong)param_1 + 0x3c) = param_12;
  *(undefined4 *)(param_1 + 8) = param_10;
  if (param_8 == 0) {
    param_8 = FUN_180191c90();
  }
  param_1[9] = param_8;
  param_1[10] = param_9;
  return param_1;
}

