
undefined8 FUN_1806a07f0(void)

{
  undefined8 in_R9;
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  puRam00000001809767d0 = &UNK_1807eab00;
  uRam00000001809767d8 = 0;
  uRam00000001809767e0 = 0;
  uRam00000001809767d8 = FUN_1805a1d90();
  uRam00000001809767e8 = 0;
  uRam00000001809767f0 = 0;
  uRam00000001809767e8 = FUN_1806a2660();
  InitializeCriticalSection(0x1809767f8);
  uRam0000000180976820 = 0;
  uRam0000000180976828 = 0;
  uRam0000000180976820 = FUN_1805a18b0();
  func_0x000180746610(0x180976830,0,0xc0,in_R9,uVar1);
  return 0x1809767d0;
}

