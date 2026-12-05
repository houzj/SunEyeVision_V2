
void FUN_1801b5680(undefined8 *param_1)

{
  longlong *plVar1;
  
  *param_1 = google::protobuf::FileDescriptorProto::vftable;
  FUN_1801c66e0();
  FUN_1801b3dc0(param_1 + 0x15);
  FUN_1801b3dc0(param_1 + 0x12);
  FUN_1801b3dc0(param_1 + 0xf);
  FUN_1801b3dc0(param_1 + 0xc);
  plVar1 = (longlong *)param_1[0xb];
  if ((plVar1 != (longlong *)0x0) && (*plVar1 == 0)) {
    operator_delete__(plVar1);
  }
  plVar1 = (longlong *)param_1[9];
  if ((plVar1 != (longlong *)0x0) && (*plVar1 == 0)) {
    operator_delete__(plVar1);
  }
  FUN_18000ecd0(param_1 + 5);
  FUN_180001b70(param_1 + 1);
  *param_1 = google::protobuf::MessageLite::vftable;
  return;
}

