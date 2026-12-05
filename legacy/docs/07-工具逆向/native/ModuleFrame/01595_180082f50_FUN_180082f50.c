
void FUN_180082f50(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined1 *puVar2;
  undefined8 local_40;
  undefined8 local_38;
  undefined1 local_30 [24];
  undefined8 local_18;
  
  local_40 = *(undefined8 *)(param_1 + 8);
  local_38 = *(undefined8 *)(param_1 + 0x10);
  local_18 = 0;
  puVar1 = *(undefined8 **)(param_1 + 0x30);
  if (puVar1 == (undefined8 *)0x0) {
    local_18 = 0;
  }
  else {
    if (puVar1 == (undefined8 *)(param_1 + 0x18)) {
      puVar2 = local_30;
    }
    else {
      puVar2 = (undefined1 *)0x0;
    }
    local_18 = (**(code **)*puVar1)(puVar1,puVar2,param_3,param_4,0xfffffffffffffffe);
  }
  FUN_180082fd0(param_1,*(undefined8 *)(param_1 + 0x38),&local_40);
  return;
}

