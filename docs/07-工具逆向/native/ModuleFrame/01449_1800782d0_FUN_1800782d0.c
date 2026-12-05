
void FUN_1800782d0(longlong param_1)

{
  int *piVar1;
  undefined8 uVar2;
  undefined8 local_18;
  undefined8 uStack_10;
  
  uVar2 = *(undefined8 *)(param_1 + 0x50);
  local_18 = 0;
  uStack_10 = 0;
  if (*(longlong *)(param_1 + 0x58) != 0) {
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_1 + 0x58) + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(&local_18,uVar2);
  FUN_180078650(param_1,*(undefined8 *)(param_1 + 0x60),&local_18,param_1 + 0x30,
                *(undefined8 *)(param_1 + 0x28),*(undefined8 *)(param_1 + 0x20),
                *(undefined8 *)(param_1 + 0x18),*(undefined4 *)(param_1 + 0x14),param_1 + 0x10,
                *(undefined1 *)(param_1 + 0xc),*(undefined4 *)(param_1 + 8));
  return;
}

