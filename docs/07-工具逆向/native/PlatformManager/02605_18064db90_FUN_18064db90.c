
undefined8 FUN_18064db90(longlong param_1)

{
  code *pcVar1;
  undefined8 uVar2;
  
  pcVar1 = *(code **)(param_1 + 0x20);
  uVar2 = *(undefined8 *)(param_1 + 0x28);
  __Release__Pad_std__QEAAXXZ();
  (*pcVar1)(uVar2);
  return 0;
}

