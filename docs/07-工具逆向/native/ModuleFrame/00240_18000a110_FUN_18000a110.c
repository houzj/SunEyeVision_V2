
void FUN_18000a110(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  
  *param_1 = vm::FieldResult::vftable;
  FUN_180001a50(param_1 + 3,DAT_1802b15e8,param_3,param_4,0xfffffffffffffffe);
  FUN_180001a50(param_1 + 4,DAT_1802b15e8);
  plVar1 = (longlong *)param_1[0x10];
  if ((plVar1 != (longlong *)0x0) && (*plVar1 == 0)) {
    operator_delete__(plVar1);
  }
  plVar1 = (longlong *)param_1[0xe];
  if ((plVar1 != (longlong *)0x0) && (*plVar1 == 0)) {
    operator_delete__(plVar1);
  }
  FUN_180006b00(param_1 + 10);
  plVar1 = (longlong *)param_1[9];
  if ((plVar1 != (longlong *)0x0) && (*plVar1 == 0)) {
    operator_delete__(plVar1);
  }
  FUN_18000ecd0(param_1 + 5);
  FUN_180001b70(param_1 + 1);
  *param_1 = google::protobuf::MessageLite::vftable;
  return;
}

