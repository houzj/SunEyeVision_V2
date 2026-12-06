
undefined8 * FUN_1801b5c70(undefined8 *param_1,uint param_2)

{
  longlong *plVar1;
  
  *param_1 = google::protobuf::GeneratedCodeInfo_Annotation::vftable;
  FUN_1801c6950();
  plVar1 = (longlong *)param_1[4];
  if ((plVar1 != (longlong *)0x0) && (*plVar1 == 0)) {
    operator_delete__(plVar1);
  }
  FUN_180001b70(param_1 + 1);
  *param_1 = google::protobuf::MessageLite::vftable;
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

