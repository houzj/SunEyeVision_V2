
undefined8 *
FUN_1801960d0(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
             undefined4 param_5,undefined4 param_6,undefined4 param_7,undefined8 param_8,
             undefined4 param_9,longlong param_10,undefined8 param_11,undefined4 param_12,
             undefined4 param_13,undefined4 param_14)

{
  *param_1 = google::protobuf::internal::GeneratedMessageReflection::vftable;
  param_1[1] = param_2;
  param_1[2] = param_3;
  param_1[3] = param_8;
  param_1[4] = param_4;
  *(undefined4 *)(param_1 + 5) = param_5;
  *(undefined4 *)((longlong)param_1 + 0x2c) = param_9;
  *(undefined4 *)(param_1 + 6) = param_6;
  *(undefined4 *)((longlong)param_1 + 0x34) = param_7;
  *(undefined4 *)(param_1 + 7) = param_13;
  *(undefined4 *)((longlong)param_1 + 0x3c) = param_14;
  *(undefined4 *)(param_1 + 8) = param_12;
  if (param_10 == 0) {
    param_10 = FUN_180191c90();
  }
  param_1[9] = param_10;
  param_1[10] = param_11;
  return param_1;
}

