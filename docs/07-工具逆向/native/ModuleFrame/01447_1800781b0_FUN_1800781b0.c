
void FUN_1800781b0(longlong param_1)

{
  int *piVar1;
  undefined8 uVar2;
  undefined8 local_38;
  undefined8 uStack_30;
  undefined8 local_28;
  undefined8 uStack_20;
  undefined8 local_18;
  undefined8 uStack_10;
  
  uVar2 = *(undefined8 *)(param_1 + 8);
  local_38 = 0;
  uStack_30 = 0;
  if (*(longlong *)(param_1 + 0x10) != 0) {
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_1 + 0x10) + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(&local_38,uVar2);
  uVar2 = *(undefined8 *)(param_1 + 0x18);
  local_28 = 0;
  uStack_20 = 0;
  if (*(longlong *)(param_1 + 0x20) != 0) {
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_1 + 0x20) + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(&local_28,uVar2);
  uVar2 = *(undefined8 *)(param_1 + 0x28);
  local_18 = 0;
  uStack_10 = 0;
  if (*(longlong *)(param_1 + 0x30) != 0) {
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_1 + 0x30) + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(&local_18,uVar2);
  FUN_180078400(param_1,*(undefined8 *)(param_1 + 0x38),&local_18,&local_28,&local_38);
  return;
}

