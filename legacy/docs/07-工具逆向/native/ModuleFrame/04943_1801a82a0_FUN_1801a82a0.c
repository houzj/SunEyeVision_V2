
void FUN_1801a82a0(undefined8 *param_1)

{
  void *pvVar1;
  
  *param_1 = google::protobuf::internal::MapFieldBase::vftable;
  pvVar1 = (void *)param_1[2];
  if ((pvVar1 != (void *)0x0) && (param_1[1] == 0)) {
    FUN_1801b3dc0(pvVar1);
    operator_delete(pvVar1);
  }
  FUN_180193c80(param_1 + 5);
  return;
}

