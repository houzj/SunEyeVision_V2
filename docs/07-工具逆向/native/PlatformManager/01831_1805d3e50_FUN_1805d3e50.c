
undefined8 FUN_1805d3e50(longlong param_1)

{
  char cVar1;
  undefined8 uVar2;
  
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,2,&UNK_1807d5470,&UNK_1807d54a0,0xfa);
  }
  *(undefined1 *)(param_1 + 0x30) = 1;
  *(undefined1 *)(param_1 + 0x70) = 1;
  FUN_18063c000(param_1 + 0x7d510);
  FUN_180699bd0(param_1 + 0x7d490);
  FUN_1805dd3a0(param_1);
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,2,&UNK_1807d5578,&UNK_1807d54a0,0x122);
  }
  return 0;
}

