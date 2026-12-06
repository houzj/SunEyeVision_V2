
void FUN_1806b7120(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  if (param_1 != 0) {
    *(undefined1 *)(param_1 + 0x48) = 1;
    EnterCriticalSection(param_1 + 0x20);
  }
  FUN_1806b8a70(param_1 + 0x10,*(undefined8 *)(*(longlong *)(param_1 + 0x10) + 8),param_3,param_4,
                uVar2);
  *(longlong *)(*(longlong *)(param_1 + 0x10) + 8) = *(longlong *)(param_1 + 0x10);
  *(undefined8 *)*(undefined8 *)(param_1 + 0x10) = *(undefined8 *)(param_1 + 0x10);
  *(longlong *)(*(longlong *)(param_1 + 0x10) + 0x10) = *(longlong *)(param_1 + 0x10);
  *(undefined8 *)(param_1 + 0x18) = 0;
  puVar1 = *(undefined8 **)(param_1 + 8);
  if (puVar1 != (undefined8 *)0x0) {
    (**(code **)*puVar1)(puVar1,1);
  }
  *(undefined8 *)(param_1 + 8) = param_2;
  LeaveCriticalSection(param_1 + 0x20);
  *(undefined1 *)(param_1 + 0x48) = 0;
  return;
}

