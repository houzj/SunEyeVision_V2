
void FUN_1801d3bd0(undefined8 param_1,undefined8 param_2,undefined4 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined1 local_40 [8];
  undefined8 local_38;
  undefined2 local_30;
  undefined8 local_28;
  undefined8 *puStack_20;
  undefined8 *local_18;
  undefined8 local_10;
  
  local_38 = 0;
  local_30 = 0;
  local_28 = 0;
  puStack_20 = (undefined8 *)0x0;
  local_18 = (undefined8 *)0x0;
  local_10 = 0;
  local_18 = (undefined8 *)FUN_1801d58f0(&local_18);
  puVar2 = operator_new(8);
  if (puVar2 == (undefined8 *)0x0) {
    puVar2 = (undefined8 *)0x0;
  }
  else {
    *puVar2 = google::protobuf::TextFormat::FieldValuePrinter::vftable;
  }
  puVar1 = puStack_20;
  if ((puVar2 != puStack_20) && (puVar1 = puVar2, puStack_20 != (undefined8 *)0x0)) {
    (**(code **)*puStack_20)(puStack_20,1);
  }
  puStack_20 = puVar1;
  FUN_1801d3a60(&local_38,param_1,param_2,param_3,param_4);
  FUN_1801cab00(&local_18);
  FUN_180191960(&local_18,local_40,*local_18,local_18);
  operator_delete(local_18);
  if (puStack_20 != (undefined8 *)0x0) {
    (**(code **)*puStack_20)(puStack_20,1);
  }
  return;
}

