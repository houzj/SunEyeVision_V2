
undefined8 * FUN_1801a8df0(undefined8 *param_1,uint param_2)

{
  void *pvVar1;
  
  *param_1 = google::protobuf::internal::MapFieldBase::vftable;
  pvVar1 = (void *)param_1[2];
  if ((pvVar1 != (void *)0x0) && (param_1[1] == 0)) {
    FUN_1801b3dc0(pvVar1);
    operator_delete(pvVar1);
  }
  FUN_180193c80(param_1 + 5);
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

