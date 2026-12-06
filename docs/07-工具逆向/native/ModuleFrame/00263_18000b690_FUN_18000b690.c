
void FUN_18000b690(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  
  *param_1 = vm::ModuleResult::vftable;
  if (param_1 != DAT_1802b2080) {
    puVar1 = (undefined8 *)param_1[4];
    if (puVar1 != (undefined8 *)0x0) {
      (**(code **)*puVar1)(puVar1,1,param_3,param_4,0xfffffffffffffffe);
    }
    puVar1 = (undefined8 *)param_1[5];
    if (puVar1 != (undefined8 *)0x0) {
      (**(code **)*puVar1)(puVar1,1);
    }
    puVar1 = (undefined8 *)param_1[6];
    if (puVar1 != (undefined8 *)0x0) {
      (**(code **)*puVar1)(puVar1,1);
    }
    puVar1 = (undefined8 *)param_1[10];
    if (puVar1 != (undefined8 *)0x0) {
      (**(code **)*puVar1)(puVar1,1);
    }
  }
  FUN_180006b00(param_1 + 7);
  FUN_180001b70(param_1 + 1);
  *param_1 = google::protobuf::MessageLite::vftable;
  return;
}

