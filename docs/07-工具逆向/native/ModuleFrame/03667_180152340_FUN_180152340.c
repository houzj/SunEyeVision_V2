
undefined8 FUN_180152340(_Pad *param_1)

{
  code *pcVar1;
  undefined8 uVar2;
  
  pcVar1 = *(code **)(param_1 + 0x20);
  uVar2 = *(undefined8 *)(param_1 + 0x28);
  std::_Pad::_Release(param_1);
  (*pcVar1)(uVar2);
  return 0;
}

