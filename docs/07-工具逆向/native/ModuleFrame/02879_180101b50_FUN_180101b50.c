
void FUN_180101b50(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int *piVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  undefined1 *puVar4;
  undefined8 local_40;
  undefined8 uStack_38;
  undefined1 local_30 [24];
  undefined8 local_18;
  
  local_18 = 0;
  puVar2 = *(undefined8 **)(param_1 + 0x20);
  if (puVar2 == (undefined8 *)0x0) {
    local_18 = 0;
  }
  else {
    if (puVar2 == (undefined8 *)(param_1 + 8)) {
      puVar4 = local_30;
    }
    else {
      puVar4 = (undefined1 *)0x0;
    }
    local_18 = (**(code **)*puVar2)(puVar2,puVar4,param_3,param_4,0xfffffffffffffffe);
  }
  local_40 = 0;
  uStack_38 = 0;
  uVar3 = *(undefined8 *)(param_1 + 0x28);
  if (*(longlong *)(param_1 + 0x30) != 0) {
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_1 + 0x30) + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(&local_40,uVar3);
  FUN_180101c90(param_1,*(undefined8 *)(param_1 + 0x38),&local_40,local_30);
  return;
}

