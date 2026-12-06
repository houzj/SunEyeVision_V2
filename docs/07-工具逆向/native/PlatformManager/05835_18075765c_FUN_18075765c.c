
undefined * FUN_18075765c(undefined8 param_1,longlong param_2)

{
  undefined1 *puVar1;
  char cVar2;
  undefined8 uVar3;
  
  cVar2 = FUN_18057a5b0(4);
  if (cVar2 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,4,&UNK_1807e5a38,&UNK_1807eb860,0x170);
  }
  puVar1 = *(undefined1 **)(param_2 + 0x50);
  *(undefined8 *)(puVar1 + 0x18) = 0xf;
  *(undefined8 *)(puVar1 + 0x10) = 0;
  *puVar1 = 0;
  FUN_180577de0(puVar1,&UNK_1807e5958,9);
  return &UNK_1806a438c;
}

