
undefined8 FUN_18014d270(longlong param_1)

{
  int *piVar1;
  uint uVar2;
  
  if (*(int *)(param_1 + 0x48) != 0) {
    EnterCriticalSection(0x18085ddc0);
    FUN_18014d254(*(undefined4 *)(param_1 + 0x48));
    FUN_18014cf50(0x18085dde8,param_1);
    LeaveCriticalSection(0x18085ddc0);
    uVar2 = *(uint *)(param_1 + 0x38);
    *(undefined4 *)(param_1 + 0x48) = 0;
    if (((uVar2 & 0x40) != 0) &&
       (*(uint *)(param_1 + 0x38) = uVar2 & 0xffffffbf, (uVar2 & 0x20) != 0)) {
      piVar1 = (int *)(*(longlong *)(param_1 + 0x10) + 0x10);
      *piVar1 = *piVar1 + -1;
    }
  }
  return 0;
}

