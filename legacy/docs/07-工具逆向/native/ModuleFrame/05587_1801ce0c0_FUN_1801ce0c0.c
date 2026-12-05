
void FUN_1801ce0c0(longlong param_1)

{
  undefined8 *puVar1;
  longlong local_res8;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  local_res8 = param_1;
  FUN_1801cab00(param_1 + 0x20);
  FUN_180191960(param_1 + 0x20,&local_res8,**(undefined8 **)(param_1 + 0x20),
                *(undefined8 **)(param_1 + 0x20),uVar2);
  operator_delete(*(void **)(param_1 + 0x20));
  puVar1 = *(undefined8 **)(param_1 + 0x18);
  if (puVar1 != (undefined8 *)0x0) {
    (**(code **)*puVar1)(puVar1,1);
  }
  return;
}

