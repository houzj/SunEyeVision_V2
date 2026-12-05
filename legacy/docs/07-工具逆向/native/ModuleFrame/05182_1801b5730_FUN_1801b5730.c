
void FUN_1801b5730(undefined8 *param_1)

{
  longlong *plVar1;
  
  *param_1 = google::protobuf::SourceCodeInfo_Location::vftable;
  FUN_1801c6bc0();
  FUN_18000ecd0(param_1 + 0xb);
  plVar1 = (longlong *)param_1[7];
  if ((plVar1 != (longlong *)0x0) && (*plVar1 == 0)) {
    operator_delete__(plVar1);
  }
  plVar1 = (longlong *)param_1[4];
  if ((plVar1 != (longlong *)0x0) && (*plVar1 == 0)) {
    operator_delete__(plVar1);
  }
  FUN_180001b70(param_1 + 1);
  *param_1 = google::protobuf::MessageLite::vftable;
  return;
}

