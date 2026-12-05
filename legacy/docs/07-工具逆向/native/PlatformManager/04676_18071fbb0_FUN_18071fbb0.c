
void FUN_18071fbb0(longlong param_1)

{
  undefined8 *puVar1;
  longlong lStackX_8;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  lStackX_8 = param_1;
  FUN_18071c5c0(param_1 + 0x20);
  FUN_180727b40(param_1 + 0x20,&lStackX_8,**(undefined8 **)(param_1 + 0x20),
                *(undefined8 **)(param_1 + 0x20),uVar2);
  func_0x000180745cac(*(undefined8 *)(param_1 + 0x20));
  puVar1 = *(undefined8 **)(param_1 + 0x18);
  if (puVar1 != (undefined8 *)0x0) {
    (**(code **)*puVar1)(puVar1,1);
  }
  return;
}

